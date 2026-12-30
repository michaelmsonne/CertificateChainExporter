using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CertificateChainExporter
{
    internal class Program
    {
        private const int UsageError = 2;

        private static int Main(string[] args)
        {
            // Validate arguments and print usage if necessary.
            // The first argument is the path to the signed binary, and the second optional argument is the output PEM file path.
            if (args.Length < 1 || args.Length > 2)
            {
                PrintUsage();
                return UsageError;
            }

            try
            {
                // Get the full path of the input binary and check if it exists.
                var binaryPath = Path.GetFullPath(args[0]);
                if (!File.Exists(binaryPath))
                {
                    WriteError("Input file not found: " + binaryPath);
                    return 1;
                }

                // Determine the output path for the PEM file. If not specified, create it in the current directory with the same name as the binary.
                var outputPath = args.Length == 2
                    ? Path.GetFullPath(args[1])
                    : Path.Combine(Environment.CurrentDirectory, Path.GetFileNameWithoutExtension(binaryPath) + ".pem");

                // Check if the output path is the same as the input binary path to avoid overwriting.
                if (String.Equals(binaryPath, outputPath, StringComparison.OrdinalIgnoreCase))
                {
                    WriteError("The output file must not be the input binary.");
                    return 1;
                }

                // Create the output directory if it does not exist.
                var outputDirectory = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(outputDirectory))
                {
                    if (outputDirectory != null) Directory.CreateDirectory(outputDirectory);
                }
                using (var signingCertificate = X509Certificate.CreateFromSignedFile(binaryPath))
                using (var signer = new X509Certificate2(signingCertificate))
                using (var chain = new X509Chain())
                {
                    // This builds a chain at the current time; it does not verify the file signature or timestamp.
                    chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                    var chainBuilt = chain.Build(signer);
                    if (chain.ChainElements.Count == 0)
                    {
                        WriteError("No certificate chain could be built for the signed file.");
                        return 1;
                    }

                    // Export available elements even if chain validation failed, then report the failure below.
                    var pem = new StringBuilder();
                    foreach (X509ChainElement element in chain.ChainElements)
                    {
                        AppendPemCertificate(pem, element.Certificate);
                    }

                    // Write the PEM output to the specified file with UTF-8 encoding without BOM.
                    File.WriteAllText(outputPath, pem.ToString(), new UTF8Encoding(false));
                    WriteColoredLine(Console.Out, Console.IsOutputRedirected, ConsoleColor.Green, "\nCertificate chain exported");
                    Console.WriteLine("  Input:        {0}", binaryPath);
                    Console.WriteLine("  Output:       {0}", outputPath);
                    Console.WriteLine("  Certificates: {0}", chain.ChainElements.Count);
                    WriteColoredLine(Console.Out, Console.IsOutputRedirected,
                        chainBuilt ? ConsoleColor.Green : ConsoleColor.Yellow,
                        "  Chain checks: " + (chainBuilt ? "Passed at current system time" : "Warning (see below)"));
                    Console.Out.Flush();

                    // If the chain did not build successfully, print warnings and details about the issues.
                    if (!chainBuilt)
                    {
                        Console.Error.WriteLine();
                        WriteColoredLine(Console.Error, Console.IsErrorRedirected, ConsoleColor.Yellow,
                            "WARNING: Certificate chain checks did not pass at the current system time.");
                        Console.Error.WriteLine("  Chain status:");
                        foreach (X509ChainStatus status in chain.ChainStatus)
                        {
                            Console.Error.WriteLine("    {0}: {1}", status.Status, status.StatusInformation.Trim());
                        }

                        foreach (X509ChainElement element in chain.ChainElements)
                        {
                            foreach (X509ChainStatus status in element.ChainElementStatus)
                            {
                                if ((status.Status & X509ChainStatusFlags.NotTimeValid) != 0)
                                {
                                    Console.Error.WriteLine();
                                    Console.Error.WriteLine("  Certificate with a validity date issue:");
                                    Console.Error.WriteLine("    Subject:    {0}", element.Certificate.Subject);
                                    Console.Error.WriteLine("    Valid from: {0:u}", element.Certificate.NotBefore.ToUniversalTime());
                                    Console.Error.WriteLine("    Valid to:   {0:u}", element.Certificate.NotAfter.ToUniversalTime());
                                }
                            }
                        }

                        Console.Error.WriteLine();
                        Console.Error.WriteLine("  The file signature and timestamp are not verified by this tool.");
                        Console.Error.WriteLine("  A trusted timestamp can allow Windows to validate a signature after a certificate expires.\n");
                    }
                }

                return 0;
            }
            catch (CryptographicException exception)
            {
                WriteError("Could not read the Authenticode signer certificate: " + exception.Message);
                return 1;
            }
            catch (IOException exception)
            {
                WriteError("File operation failed: " + exception.Message);
                return 1;
            }
            catch (UnauthorizedAccessException exception)
            {
                WriteError("Access denied: " + exception.Message);
                return 1;
            }
            catch (ArgumentException exception)
            {
                WriteError("Invalid path or argument: " + exception.Message);
                return 1;
            }
        }

        private static void WriteError(string message)
        {
            // Write the error message to the standard error stream in red color, unless the stream is redirected.
            WriteColoredLine(Console.Error, Console.IsErrorRedirected, ConsoleColor.Red, message);
        }

        private static void WriteColoredLine(TextWriter writer, bool isRedirected, ConsoleColor color, string message)
        {
            // Avoid changing console colors when the corresponding stream is redirected.
            if (isRedirected)
            {
                writer.WriteLine(message);
                return;
            }

            var originalColor = Console.ForegroundColor;
            try
            {
                Console.ForegroundColor = color;
                writer.WriteLine(message);
            }
            finally
            {
                Console.ForegroundColor = originalColor;
            }
        }

        private static void AppendPemCertificate(StringBuilder output, X509Certificate2 certificate)
        {
            // Convert the certificate's raw data to a Base64 string and format it in PEM format with line breaks.
            const int lineLength = 64;
            var base64 = Convert.ToBase64String(certificate.RawData);

            // Append the PEM header, the Base64-encoded certificate data with line breaks, and the PEM footer to the output StringBuilder.
            output.AppendLine("-----BEGIN CERTIFICATE-----");
            for (var offset = 0; offset < base64.Length; offset += lineLength)
            {
                output.AppendLine(base64.Substring(offset, Math.Min(lineLength, base64.Length - offset)));
            }
            output.AppendLine("-----END CERTIFICATE-----");
        }

        private static void PrintUsage()
        {
            // Print usage instructions to the standard error stream.
            Console.Error.WriteLine("Usage:");
            Console.Error.WriteLine("  CertificateChainExporter.exe <binary_path> [output.pem]");
            Console.Error.WriteLine();
            Console.Error.WriteLine("If output.pem is omitted, <binary_name>.pem is created in the current directory.");
        }
    }
}
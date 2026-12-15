// HOW-TO: Batch Embed Digital Signature into PNG Files with Password in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            string inputDirectory = @"C:\Images\Input";
            string outputDirectory = @"C:\Images\Output";
            string password = "SharedPassword";

            // Ensure the base output directory exists
            Directory.CreateDirectory(outputDirectory);

            string[] pngFiles = Directory.GetFiles(inputDirectory, "*.png");
            foreach (string inputPath in pngFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName);

                // Ensure the directory for the output file exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    image.EmbedDigitalSignature(password);
                    image.Save(outputPath);
                }

                Console.WriteLine($"Signed: {fileName}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to protect a collection of PNG assets by adding a password‑protected digital signature before distributing them to clients.
 * 2. When an automated build process must sign every PNG image in a folder to ensure integrity and traceability in a CI/CD pipeline.
 * 3. When a desktop application has to process user‑uploaded screenshots and embed a shared signature to prevent tampering.
 * 4. When a compliance team requires batch signing of product images stored on a server to meet audit regulations.
 * 5. When you want to generate a signed copy of each PNG in a source directory and keep a log of successful operations for monitoring.
 */

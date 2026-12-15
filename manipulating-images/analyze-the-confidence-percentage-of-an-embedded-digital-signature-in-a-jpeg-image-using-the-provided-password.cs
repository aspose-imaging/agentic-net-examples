// HOW-TO: Analyze Digital Signature Confidence in JPEG Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Image is not a raster image.");
                    return;
                }

                string password = "yourPassword"; // replace with actual password
                int confidence = raster.AnalyzePercentageDigitalSignature(password);
                string result = $"Confidence percentage: {confidence}%";

                File.WriteAllText(outputPath, result);
                Console.WriteLine(result);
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
 * 1. When a developer needs to verify the authenticity of a signed JPEG file by calculating the confidence percentage of its embedded digital signature using a password.
 * 2. When integrating document workflow automation that must confirm that images received from external partners have not been tampered with before processing them further.
 * 3. When building a C# application that extracts and logs the digital signature confidence of product photos to meet regulatory compliance requirements.
 * 4. When creating a batch script that scans a directory of JPEG images, validates each signature with a known password, and records the results in a text report.
 * 5. When troubleshooting image security issues by programmatically checking the strength of an embedded digital signature in a raster image using Aspose.Imaging.
 */

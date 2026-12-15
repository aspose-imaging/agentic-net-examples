// HOW-TO: Retry DICOM to PNG Conversion Up to Three Times in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace DicomToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output paths
                string inputPath = "input.dcm";
                string outputPath = "output/output.png";

                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                const int maxAttempts = 3;
                int attempt = 0;
                while (true)
                {
                    try
                    {
                        // Load DICOM image and save as PNG
                        using (Image image = Image.Load(inputPath))
                        {
                            var pngOptions = new PngOptions();
                            image.Save(outputPath, pngOptions);
                        }
                        // Success, exit loop
                        break;
                    }
                    catch (Exception ex)
                    {
                        attempt++;
                        if (attempt >= maxAttempts)
                        {
                            // Rethrow after max attempts to be caught by outer handler
                            throw;
                        }
                        // Optional: small delay before retry
                        Thread.Sleep(500);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a hospital’s PACS system occasionally fails to read a DICOM file, you can use this code to retry the conversion to PNG and avoid losing the image.
 * 2. When building a medical imaging web service that must deliver PNG thumbnails even if the network or file system experiences temporary glitches, the retry loop ensures the conversion succeeds after transient errors.
 * 3. When automating a nightly batch job that converts thousands of DICOM scans to PNG for archival, the code protects against occasional I/O timeouts by attempting the conversion up to three times.
 * 4. When integrating Aspose.Imaging into a diagnostic application that needs to display patient scans as PNGs, the retry mechanism helps handle sporadic library exceptions without crashing the app.
 * 5. When deploying a containerized image‑processing microservice, the retry logic allows the service to recover from brief storage or permission issues while converting DICOM files to PNG format.
 */

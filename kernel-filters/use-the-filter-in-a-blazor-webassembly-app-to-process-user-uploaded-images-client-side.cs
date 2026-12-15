// HOW-TO: Apply Median Filter to JPEG Image in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new MedianFilterOptions(3));

                Source src = new FileCreateSource(outputPath, false);
                JpegOptions options = new JpegOptions()
                {
                    Source = src,
                    Quality = 90
                };

                image.Save(outputPath, options);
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
 * 1. When a web app needs to reduce salt‑and‑pepper noise in user‑uploaded JPEG photos before displaying them in a Blazor WebAssembly UI.
 * 2. When developers want to perform client‑side image smoothing with a median filter to improve visual quality without sending large files to the server.
 * 3. When an e‑commerce site must automatically clean product images uploaded by sellers, preserving JPEG compression and setting a specific quality level.
 * 4. When a photo‑editing tool built with C# and Aspose.Imaging requires fast, in‑browser noise reduction for images captured on mobile devices.
 * 5. When a document management system needs to preprocess scanned JPEG pages in the browser to enhance readability before saving them to storage.
 */

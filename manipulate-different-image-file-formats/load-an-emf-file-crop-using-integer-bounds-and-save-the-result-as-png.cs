// HOW-TO: Crop EMF Image With Fixed Margins And Save As PNG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EmfImage image = (EmfImage)Image.Load(inputPath))
            {
                int left = 10;
                int right = 10;
                int top = 10;
                int bottom = 10;

                image.Crop(left, right, top, bottom);

                var options = new PngOptions();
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
 * 1. When you need to extract a specific region from a vector EMF logo and convert it to a raster PNG for web display.
 * 2. When you must remove unwanted borders from an EMF diagram before embedding it into a PDF report.
 * 3. When an application generates EMF charts that need to be cropped to a uniform size and saved as PNG thumbnails.
 * 4. When you are automating batch processing of EMF files to create PNG assets with consistent padding for a UI.
 * 5. When you need to programmatically trim whitespace from scanned EMF drawings and output them as PNG images for archival.
 */

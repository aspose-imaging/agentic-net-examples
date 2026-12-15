// HOW-TO: Create 200x200 JPEG Thumbnail from Large Image Using Memory Buffer in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/large.jpg";
        string outputPath = "Output/thumbnail.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new LoadOptions { BufferSizeHint = 10 * 1024 * 1024 };

            using (Image image = Image.Load(inputPath, loadOptions))
            {
                RasterImage raster = (RasterImage)image;
                raster.Resize(200, 200, ResizeType.NearestNeighbourResample);
                var jpegOptions = new JpegOptions { Quality = 90 };
                raster.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate a small preview of a high‑resolution JPEG for a web gallery without loading the entire image into memory.
 * 2. When an application must create consistent 200 × 200 thumbnails for user‑uploaded photos while controlling memory usage with a buffer hint.
 * 3. When a batch‑processing service resizes large JPEG files to a fixed size before storing them in a content‑delivery network.
 * 4. When you want to preserve JPEG quality (e.g., 90%) while producing a thumbnail for email attachments or mobile previews.
 * 5. When a desktop tool must safely handle missing files and automatically create an output folder for the generated thumbnail.
 */

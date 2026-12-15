// HOW-TO: Vertically Merge JPEG Images with Right‑Aligned Placement in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputPath = "Output/merged.jpg";

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Collect image files
            var imageFiles = new List<string>();
            imageFiles.AddRange(Directory.GetFiles(inputDirectory, "*.jpg"));
            imageFiles.AddRange(Directory.GetFiles(inputDirectory, "*.jpeg"));

            if (imageFiles.Count == 0)
            {
                Console.WriteLine("No JPEG images found in the input directory.");
                return;
            }

            // Validate each input file
            foreach (string filePath in imageFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }
            }

            // First pass: collect sizes
            var sizes = new List<Size>();
            foreach (string filePath in imageFiles)
            {
                using (RasterImage img = (RasterImage)Image.Load(filePath))
                {
                    sizes.Add(img.Size);
                }
            }

            int canvasWidth = sizes.Max(s => s.Width);
            int canvasHeight = sizes.Sum(s => s.Height);

            // Create output canvas
            Source outputSource = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions() { Source = outputSource, Quality = 100 };
            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (string filePath in imageFiles)
                {
                    using (RasterImage img = (RasterImage)Image.Load(filePath))
                    {
                        int offsetX = canvasWidth - img.Width;
                        Rectangle bounds = new Rectangle(offsetX, offsetY, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
                    }
                }

                // Save the bound image
                canvas.Save();
            }

            Console.WriteLine("Images merged successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to create a single tall photo strip from multiple JPEG photos while keeping each picture aligned to the right edge of the final image.
 * 2. When generating a printable receipt or invoice that stacks scanned JPEG pages vertically and requires right‑aligned content for consistent margins.
 * 3. When building a product catalog where each product’s JPEG image must be appended below the previous one, aligned to the right to match a fixed layout width.
 * 4. When preparing a social‑media story collage that merges several JPEG snapshots into one vertical image with right‑justified alignment for aesthetic balance.
 * 5. When automating the assembly of vertically ordered JPEG screenshots into a single document while preserving right‑aligned formatting for easy viewing.
 */

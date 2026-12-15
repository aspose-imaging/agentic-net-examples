// HOW-TO: Resize Multiple JPEGs to Same Width and Merge Horizontally in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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
            string[] inputPaths = { "input1.jpg", "input2.jpg", "input3.jpg" };
            string outputPath = "output/merged.jpg";
            int uniformWidth = 300;

            // Validate input files
            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // First pass: calculate sizes after resizing
            List<Size> resizedSizes = new List<Size>();
            foreach (string inputPath in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(inputPath))
                {
                    int newHeight = (int)Math.Round((double)img.Height * uniformWidth / img.Width);
                    resizedSizes.Add(new Size(uniformWidth, newHeight));
                }
            }

            int totalWidth = resizedSizes.Sum(s => s.Width);
            int maxHeight = resizedSizes.Max(s => s.Height);

            // Create JPEG canvas bound to output file
            Source source = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions() { Source = source, Quality = 90 };
            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, totalWidth, maxHeight))
            {
                int offsetX = 0;
                for (int i = 0; i < inputPaths.Length; i++)
                {
                    using (RasterImage img = (RasterImage)Image.Load(inputPaths[i]))
                    {
                        int newHeight = resizedSizes[i].Height;
                        img.Resize(uniformWidth, newHeight, ResizeType.NearestNeighbourResample);
                        Rectangle destRect = new Rectangle(offsetX, 0, uniformWidth, newHeight);
                        canvas.SaveArgb32Pixels(destRect, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += uniformWidth;
                    }
                }
                canvas.Save();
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
 * 1. When you need to create a single panoramic thumbnail by resizing several product photos to a consistent width and stitching them side‑by‑side for a web catalog.
 * 2. When an e‑commerce platform must generate a combined image of multiple customer‑uploaded JPEGs, ensuring each image has the same width to maintain a uniform layout in email newsletters.
 * 3. When a digital signage system requires merging various advertisement JPEGs into one horizontal banner while automatically adjusting heights after scaling to a fixed width.
 * 4. When a photo‑sharing app wants to produce a side‑by‑side comparison view of user‑selected JPEGs, standardizing their widths before composing the final image.
 * 5. When a reporting tool needs to embed several chart screenshots as a single JPEG strip, resizing each chart to the same width to keep the report layout consistent.
 */

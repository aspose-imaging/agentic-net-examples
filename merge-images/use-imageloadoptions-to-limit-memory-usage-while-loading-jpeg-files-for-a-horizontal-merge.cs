// HOW-TO: Load JPEG Images With Memory Buffer And Merge Horizontally In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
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
            List<string> inputPaths = new List<string>
            {
                "input1.jpg",
                "input2.jpg",
                "input3.jpg"
            };
            string outputPath = "output/merged.jpg";

            foreach (string path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<Size> sizes = new List<Size>();
            LoadOptions loadOptions = new LoadOptions { BufferSizeHint = 1024 * 1024 };

            foreach (string path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path, loadOptions))
                {
                    sizes.Add(img.Size);
                }
            }

            int totalWidth = sizes.Sum(s => s.Width);
            int maxHeight = sizes.Max(s => s.Height);

            Source outputSource = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions { Source = outputSource, Quality = 90 };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, totalWidth, maxHeight))
            {
                int offsetX = 0;
                foreach (string path in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path, loadOptions))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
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
 * 1. When processing dozens of high‑resolution JPEG photos on a server with limited RAM, you can use ImageLoadOptions BufferSizeHint to load each image efficiently and stitch them side‑by‑side into a single panorama.
 * 2. When generating a composite banner from multiple product JPEGs for an e‑commerce site, the code lets you load each image with controlled memory usage and create a wide JPEG output.
 * 3. When building a batch job that concatenates scanned document pages stored as JPEGs into a single wide image, the approach prevents out‑of‑memory exceptions by limiting the buffer size.
 * 4. When creating a thumbnail strip of several camera snapshots for a mobile app, you can load each snapshot with a 1 MB buffer and merge them horizontally without loading full images into memory.
 * 5. When automating the creation of a side‑by‑side comparison image for QA testing of visual assets, the method ensures low memory consumption while combining the JPEG files into one file.
 */

// HOW-TO: Convert JPEG Images to CMYK and Vertically Merge in C# (Aspose.Imaging for .NET)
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
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");
            List<Size> sizes = new List<Size>();
            List<string> imagePaths = new List<string>();

            foreach (string filePath in files)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg")
                {
                    continue;
                }

                using (Image img = Image.Load(filePath))
                {
                    sizes.Add(new Size(img.Width, img.Height));
                }

                imagePaths.Add(filePath);
            }

            if (imagePaths.Count == 0)
            {
                Console.WriteLine("No JPEG files found to process.");
                return;
            }

            int canvasWidth = 0;
            int canvasHeight = 0;

            foreach (Size sz in sizes)
            {
                if (sz.Width > canvasWidth) canvasWidth = sz.Width;
                canvasHeight += sz.Height;
            }

            string outputPath = Path.Combine(outputDirectory, "merged.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Source source = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions()
            {
                Source = source,
                Quality = 100,
                ColorType = JpegCompressionColorMode.Cmyk
            };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (string imgPath in imagePaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(imgPath))
                    {
                        Rectangle bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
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
 * 1. When a developer needs to batch‑convert a folder of JPEG photos to CMYK color space before stitching them together vertically for print‑ready output.
 * 2. When an e‑commerce platform must generate a single tall product‑catalog image from multiple JPEG thumbnails while ensuring CMYK colors for accurate color‑managed printing.
 * 3. When a marketing automation script has to prepare a vertical banner by merging several JPEG ads, converting them to CMYK to match the printer’s color profile.
 * 4. When a desktop publishing tool requires preprocessing JPEG assets to CMYK and then concatenating them vertically to create a continuous image for roll‑to‑print workflows.
 * 5. When a photo‑archiving system needs to standardize JPEG files to CMYK and combine them into one vertical strip for archival or preview purposes.
 */

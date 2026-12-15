// HOW-TO: Merge Multiple JPEGs Horizontally and Add Bottom Right Logo in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "InputImages";
            string logoPath = "logo.png";
            string outputPath = "Output/merged.png";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            string[] imageFiles = Directory.GetFiles(inputDirectory, "*.jpg");
            if (imageFiles.Length == 0)
            {
                Console.Error.WriteLine("No JPEG files found in the input directory.");
                return;
            }

            int totalWidth = 0;
            int maxHeight = 0;
            foreach (var file in imageFiles)
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    return;
                }
                using (RasterImage img = (RasterImage)Image.Load(file))
                {
                    totalWidth += img.Width;
                    if (img.Height > maxHeight) maxHeight = img.Height;
                }
            }

            Source outSource = new FileCreateSource(outputPath, false);
            PngOptions pngOptions = new PngOptions() { Source = outSource };

            using (RasterImage canvas = (RasterImage)Image.Create(pngOptions, totalWidth, maxHeight))
            {
                int offsetX = 0;
                foreach (var file in imageFiles)
                {
                    using (RasterImage img = (RasterImage)Image.Load(file))
                    {
                        var bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }

                if (!File.Exists(logoPath))
                {
                    Console.Error.WriteLine($"File not found: {logoPath}");
                    return;
                }

                using (RasterImage logo = (RasterImage)Image.Load(logoPath))
                {
                    int posX = canvas.Width - logo.Width;
                    int posY = canvas.Height - logo.Height;
                    if (posX < 0) posX = 0;
                    if (posY < 0) posY = 0;
                    var logoBounds = new Rectangle(posX, posY, logo.Width, logo.Height);
                    canvas.SaveArgb32Pixels(logoBounds, logo.LoadArgb32Pixels(logo.Bounds));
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
 * 1. When you need to create a single panoramic image from several product photos and brand it with a company logo before publishing online.
 * 2. When an e‑commerce platform wants to combine customer‑uploaded JPEG screenshots into one image and place a watermark logo at the bottom‑right for copyright protection.
 * 3. When generating a report that includes a side‑by‑side comparison of JPEG charts and you must overlay a certification badge as a PNG on the final PNG output.
 * 4. When automating the preparation of marketing collages that stitch together multiple JPEG advertisements and require a consistent logo overlay in the corner for brand consistency.
 * 5. When building a desktop utility that merges scanned JPEG pages into a single image and adds a logo PNG to the lower‑right corner to identify the source organization.
 */

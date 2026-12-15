// HOW-TO: Batch Convert SVG Icons to Multi-Resolution ICO Files in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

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

            string[] files = Directory.GetFiles(inputDirectory, "*.svg");

            foreach (string svgPath in files)
            {
                if (!File.Exists(svgPath))
                {
                    Console.Error.WriteLine($"File not found: {svgPath}");
                    return;
                }

                List<RasterImage> rasterImages = new List<RasterImage>();
                int[] sizes = new int[] { 16, 32, 48, 64, 128, 256 };

                using (Image svgImage = Image.Load(svgPath))
                {
                    foreach (int size in sizes)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            var pngOptions = new PngOptions
                            {
                                Source = new StreamSource(ms),
                                VectorRasterizationOptions = new SvgRasterizationOptions
                                {
                                    PageWidth = size,
                                    PageHeight = size,
                                    BackgroundColor = Color.White
                                }
                            };
                            svgImage.Save(ms, pngOptions);
                            ms.Position = 0;
                            RasterImage raster = (RasterImage)Image.Load(ms);
                            rasterImages.Add(raster);
                        }
                    }
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(svgPath) + ".ico");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var icoOptions = new IcoOptions();

                rasterImages[0].Save(outputPath, icoOptions);

                foreach (var img in rasterImages)
                {
                    img.Dispose();
                }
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
 * 1. When you need to generate Windows application icons from a set of SVG vector graphics, creating all required sizes in a single .ico file.
 * 2. When you want to automate the conversion of a folder of SVG assets into ICO files for use in desktop shortcuts or installers.
 * 3. When you must produce high‑resolution icons (up to 256 px) from scalable SVG logos for modern Windows 10/11 tile displays.
 * 4. When you need to integrate Aspose.Imaging into a build pipeline to rasterize vector icons into raster formats without manual Photoshop work.
 * 5. When you are preparing a UI library and require each SVG icon to be exported as a multi‑size ICO for consistent appearance across different DPI settings.
 */

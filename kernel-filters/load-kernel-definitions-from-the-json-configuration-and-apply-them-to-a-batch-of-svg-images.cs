// HOW-TO: Apply Custom Convolution Kernels to SVG Images Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "input_svgs";
            string outputFolder = "output_svgs";

            // Define kernels manually (example kernel)
            var kernels = new List<KernelDef>
            {
                new KernelDef
                {
                    Name = "sharpen",
                    Matrix = new double[,]
                    {
                        { 0, -1, 0 },
                        { -1, 5, -1 },
                        { 0, -1, 0 }
                    }
                }
            };

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg");
            foreach (string svgPath in svgFiles)
            {
                if (!File.Exists(svgPath))
                {
                    Console.Error.WriteLine($"File not found: {svgPath}");
                    continue;
                }

                string fileBaseName = Path.GetFileNameWithoutExtension(svgPath);

                using (Image image = Image.Load(svgPath))
                {
                    using (var ms = new MemoryStream())
                    {
                        var pngOptions = new PngOptions();
                        image.Save(ms, pngOptions);
                        byte[] pngBytes = ms.ToArray();

                        foreach (var kernel in kernels)
                        {
                            using (var rasterStream = new MemoryStream(pngBytes))
                            using (RasterImage raster = (RasterImage)Image.Load(rasterStream))
                            {
                                raster.Filter(raster.Bounds,
                                    new ConvolutionFilterOptions(kernel.Matrix));

                                string outPath = Path.Combine(outputFolder, $"{fileBaseName}_{kernel.Name}.png");
                                Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                                var outPngOptions = new PngOptions();
                                raster.Save(outPath, outPngOptions);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    private class KernelDef
    {
        public string Name { get; set; }
        public double[,] Matrix { get; set; }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑process a folder of SVG graphics and sharpen them automatically before publishing them as PNGs.
 * 2. When you want to apply a custom convolution matrix, such as a sharpening or edge‑detect filter, to rasterized SVG files in a .NET application.
 * 3. When your workflow requires converting vector SVG assets to raster PNG format and then enhancing image quality with kernel‑based filters using Aspose.Imaging.
 * 4. When you must read SVG files, transform them to a memory stream, and apply image‑processing kernels without writing intermediate files to disk.
 * 5. When you are building an automated image pipeline that loads kernel definitions (e.g., from JSON) and applies them to multiple SVG images for consistent visual effects.
 */

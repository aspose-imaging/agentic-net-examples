// HOW-TO: Batch Apply Custom Edge Detection Kernels to SVG Files in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "input_svgs";
            string outputFolder = "output_edges";
            Directory.CreateDirectory(outputFolder);

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg");
            foreach (string svgPath in svgFiles)
            {
                if (!File.Exists(svgPath))
                {
                    Console.Error.WriteLine($"File not found: {svgPath}");
                    continue;
                }

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(svgPath))
                {
                    Aspose.Imaging.FileFormats.Svg.SvgImage svgImage = image as Aspose.Imaging.FileFormats.Svg.SvgImage;
                    if (svgImage == null)
                        continue;

                    // Rasterize SVG to PNG in memory
                    using (MemoryStream ms = new MemoryStream())
                    {
                        PngOptions pngOptions = new PngOptions();
                        pngOptions.Source = new StreamSource(ms);
                        svgImage.Save(ms, pngOptions);
                        ms.Position = 0;

                        using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(ms))
                        {
                            Aspose.Imaging.RasterImage raster = rasterImg as Aspose.Imaging.RasterImage;
                            if (raster == null)
                                continue;

                            // Define custom edge detection kernels
                            double[,] kernelHorizontal = new double[,]
                            {
                                { -1, -2, -1 },
                                {  0,  0,  0 },
                                {  1,  2,  1 }
                            };

                            double[,] kernelVertical = new double[,]
                            {
                                { -1, 0, 1 },
                                { -2, 0, 2 },
                                { -1, 0, 1 }
                            };

                            // Apply horizontal edge detection
                            raster.Filter(raster.Bounds,
                                new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernelHorizontal));

                            string horizontalOutput = Path.Combine(outputFolder,
                                Path.GetFileNameWithoutExtension(svgPath) + "_horizontal.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(horizontalOutput));
                            PngOptions outOptionsH = new PngOptions();
                            raster.Save(horizontalOutput, outOptionsH);

                            // Reload original raster for vertical kernel
                            ms.Position = 0;
                            using (Aspose.Imaging.Image rasterImg2 = Aspose.Imaging.Image.Load(ms))
                            {
                                Aspose.Imaging.RasterImage rasterV = rasterImg2 as Aspose.Imaging.RasterImage;
                                if (rasterV == null)
                                    continue;

                                rasterV.Filter(rasterV.Bounds,
                                    new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernelVertical));

                                string verticalOutput = Path.Combine(outputFolder,
                                    Path.GetFileNameWithoutExtension(svgPath) + "_vertical.png");
                                Directory.CreateDirectory(Path.GetDirectoryName(verticalOutput));
                                PngOptions outOptionsV = new PngOptions();
                                rasterV.Save(verticalOutput, outOptionsV);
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate edge maps for a batch of SVG icons to use as input for computer‑vision or OCR preprocessing.
 * 2. When you want to rasterize SVG diagrams to PNG and apply orientation‑specific edge detection kernels to highlight vertical and horizontal features.
 * 3. When you must convert vector graphics to raster images and immediately run custom convolution filters for high‑quality thumbnail creation.
 * 4. When you are building an automated pipeline that extracts edge outlines from SVG logos for machine‑learning training datasets.
 * 5. When you need to process a collection of SVG assets in a design system and output PNG edge maps for documentation, visual testing, or quality control.
 */

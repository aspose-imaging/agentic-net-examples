// HOW-TO: Measure Image Brightness Before and After Emboss Filter in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                int width = raster.Width;
                int height = raster.Height;
                int[] originalPixels = new int[width * height];
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        originalPixels[y * width + x] = raster.GetArgb32Pixel(x, y);
                    }
                }

                double sumBefore = 0;
                foreach (int pixel in originalPixels)
                {
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;
                    sumBefore += (r + g + b) / 3.0;
                }
                double avgBefore = sumBefore / originalPixels.Length;
                Console.WriteLine($"Average brightness before: {avgBefore}");

                double[,] kernel = new double[,]
                {
                    { -2, -1, 0 },
                    { -1,  1, 1 },
                    {  0,  1, 2 }
                };

                int[] resultPixels = new int[originalPixels.Length];

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                        {
                            resultPixels[y * width + x] = originalPixels[y * width + x];
                            continue;
                        }

                        double sumR = 0, sumG = 0, sumB = 0;
                        for (int ky = -1; ky <= 1; ky++)
                        {
                            for (int kx = -1; kx <= 1; kx++)
                            {
                                int neighborX = x + kx;
                                int neighborY = y + ky;
                                int neighborIdx = neighborY * width + neighborX;
                                int neighborPixel = originalPixels[neighborIdx];

                                int nr = (neighborPixel >> 16) & 0xFF;
                                int ng = (neighborPixel >> 8) & 0xFF;
                                int nb = neighborPixel & 0xFF;

                                double coeff = kernel[ky + 1, kx + 1];
                                sumR += nr * coeff;
                                sumG += ng * coeff;
                                sumB += nb * coeff;
                            }
                        }

                        int r = (int)Math.Round(sumR);
                        int g = (int)Math.Round(sumG);
                        int b = (int)Math.Round(sumB);
                        r = Math.Max(0, Math.Min(255, r));
                        g = Math.Max(0, Math.Min(255, g));
                        b = Math.Max(0, Math.Min(255, b));

                        int originalPixel = originalPixels[y * width + x];
                        int a = (originalPixel >> 24) & 0xFF;

                        resultPixels[y * width + x] = (a << 24) | (r << 16) | (g << 8) | b;
                    }
                }

                raster.SaveArgb32Pixels(raster.Bounds, resultPixels);

                double sumAfter = 0;
                foreach (int pixel in resultPixels)
                {
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;
                    sumAfter += (r + g + b) / 3.0;
                }
                double avgAfter = sumAfter / resultPixels.Length;
                Console.WriteLine($"Average brightness after: {avgAfter}");

                JpegOptions options = new JpegOptions();
                raster.Save(outputPath, options);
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
 * 1. When you need to verify that applying an emboss effect does not significantly change the overall luminance of a JPEG photo in a C# application.
 * 2. When you want to compare the average brightness of the original and filtered images to ensure visual consistency in an automated image‑processing pipeline.
 * 3. When building a quality‑control tool that logs brightness changes after applying convolution filters using Aspose.Imaging for .NET.
 * 4. When creating a batch‑processing script that adds artistic filters but must keep exposure levels within acceptable limits for print or web publishing.
 * 5. When debugging a custom kernel implementation and require numeric brightness metrics to confirm the emboss filter behaves as expected.
 */

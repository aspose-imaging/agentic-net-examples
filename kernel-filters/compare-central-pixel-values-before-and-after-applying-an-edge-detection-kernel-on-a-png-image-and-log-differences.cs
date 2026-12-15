// HOW-TO: Compare Central Pixel Before and After Edge Detection on PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output\\output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int width = raster.Width;
                int height = raster.Height;
                var bounds = new Aspose.Imaging.Rectangle(0, 0, width, height);
                int[] argbPixels = raster.LoadArgb32Pixels(bounds);

                int cx = width / 2;
                int cy = height / 2;
                int beforeArgb = argbPixels[cy * width + cx];

                double[,] kernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1,  8, -1 },
                    { -1, -1, -1 }
                };

                int sumR = 0, sumG = 0, sumB = 0;
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = cx + dx;
                        int ny = cy + dy;
                        double k = kernel[dy + 1, dx + 1];

                        if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                        {
                            int neighborArgb = argbPixels[ny * width + nx];
                            int r = (neighborArgb >> 16) & 0xFF;
                            int g = (neighborArgb >> 8) & 0xFF;
                            int b = neighborArgb & 0xFF;

                            sumR += (int)(r * k);
                            sumG += (int)(g * k);
                            sumB += (int)(b * k);
                        }
                    }
                }

                sumR = Math.Max(0, Math.Min(255, sumR));
                sumG = Math.Max(0, Math.Min(255, sumG));
                sumB = Math.Max(0, Math.Min(255, sumB));

                int alpha = (beforeArgb >> 24) & 0xFF;
                int afterArgb = (alpha << 24) | (sumR << 16) | (sumG << 8) | sumB;

                Console.WriteLine($"Central pixel before: ARGB=0x{beforeArgb:X8}");
                Console.WriteLine($"Central pixel after : ARGB=0x{afterArgb:X8}");

                argbPixels[cy * width + cx] = afterArgb;

                raster.SaveArgb32Pixels(bounds, argbPixels);

                var saveOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, saveOptions);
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
 * 1. When you need to verify that an edge‑detection filter changes the color of the image’s central pixel in a PNG file using C#.
 * 2. When you want to log differences between original and processed pixel values for quality‑control in automated image‑processing pipelines.
 * 3. When you are debugging a custom convolution kernel and need to compare before/after ARGB values at a specific location.
 * 4. When you need to ensure that applying a Laplacian‑style edge detection does not corrupt the PNG’s central region before further analysis.
 * 5. When you are building a diagnostic tool that reports pixel‑level changes after applying image filters in a .NET application.
 */

// HOW-TO: Apply Emboss3x3 Filter to PNG While Preserving Alpha Transparency in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                int width = raster.Width;
                int height = raster.Height;
                Aspose.Imaging.Rectangle bounds = new Aspose.Imaging.Rectangle(0, 0, width, height);

                int[] originalPixels = raster.LoadArgb32Pixels(bounds);
                int[] resultPixels = new int[originalPixels.Length];

                double[,] kernel = new double[,]
                {
                    { -2, -1, 0 },
                    { -1, 1, 1 },
                    { 0, 1, 2 }
                };

                // Copy border pixels unchanged
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                        {
                            int idx = y * width + x;
                            resultPixels[idx] = originalPixels[idx];
                        }
                    }
                }

                // Apply emboss kernel to inner pixels
                for (int y = 1; y < height - 1; y++)
                {
                    for (int x = 1; x < width - 1; x++)
                    {
                        double sumR = 0, sumG = 0, sumB = 0;
                        for (int ky = -1; ky <= 1; ky++)
                        {
                            for (int kx = -1; kx <= 1; kx++)
                            {
                                int srcX = x + kx;
                                int srcY = y + ky;
                                int srcIdx = srcY * width + srcX;
                                int pixel = originalPixels[srcIdx];

                                int a = (pixel >> 24) & 0xFF;
                                int r = (pixel >> 16) & 0xFF;
                                int g = (pixel >> 8) & 0xFF;
                                int b = pixel & 0xFF;

                                double k = kernel[ky + 1, kx + 1];
                                sumR += r * k;
                                sumG += g * k;
                                sumB += b * k;
                            }
                        }

                        int dstIdx = y * width + x;
                        int srcPixel = originalPixels[dstIdx];
                        int aOrig = (srcPixel >> 24) & 0xFF;

                        int rNew = (int)Math.Round(sumR);
                        int gNew = (int)Math.Round(sumG);
                        int bNew = (int)Math.Round(sumB);

                        rNew = Math.Max(0, Math.Min(255, rNew));
                        gNew = Math.Max(0, Math.Min(255, gNew));
                        bNew = Math.Max(0, Math.Min(255, bNew));

                        resultPixels[dstIdx] = (aOrig << 24) | (rNew << 16) | (gNew << 8) | bNew;
                    }
                }

                raster.SaveArgb32Pixels(bounds, resultPixels);

                PngOptions options = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };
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
 * 1. When you need to add a subtle 3‑D emboss effect to a logo PNG without losing its transparent background.
 * 2. When generating game UI assets where the embossed style must keep the original alpha channel for proper overlay.
 * 3. When processing product images for an e‑commerce site and you want the emboss effect while retaining transparent padding.
 * 4. When creating custom icons for a desktop application and you must maintain click‑through transparency after applying the filter.
 * 5. When automating batch image transformations in a CI pipeline and you need to ensure PNGs keep their alpha channel after embossing.
 */

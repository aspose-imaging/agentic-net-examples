// HOW-TO: Apply Different Motion Blur Angles to Each Page of a PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    double[] angles = { 0, 45, 90, 135 };
                    int pageCount = multipage.PageCount;

                    for (int i = 0; i < pageCount; i++)
                    {
                        using (Image pageImage = multipage.Pages[i])
                        {
                            RasterImage raster = pageImage as RasterImage;
                            if (raster == null)
                                continue;

                            int width = raster.Width;
                            int height = raster.Height;
                            int[] pixels = raster.LoadArgb32Pixels(new Rectangle(0, 0, width, height));
                            int[] result = new int[pixels.Length];

                            double angle = angles[i % angles.Length];
                            int dx = 0, dy = 0;
                            if (angle == 0) { dx = 1; dy = 0; }
                            else if (angle == 90) { dx = 0; dy = 1; }
                            else if (angle == 45) { dx = 1; dy = 1; }
                            else if (angle == 135) { dx = -1; dy = 1; }
                            else { dx = 1; dy = 0; }

                            for (int y = 0; y < height; y++)
                            {
                                for (int x = 0; x < width; x++)
                                {
                                    int idx = y * width + x;
                                    int sumA = 0, sumR = 0, sumG = 0, sumB = 0;
                                    int count = 0;

                                    int argb = pixels[idx];
                                    sumA += (argb >> 24) & 0xFF;
                                    sumR += (argb >> 16) & 0xFF;
                                    sumG += (argb >> 8) & 0xFF;
                                    sumB += argb & 0xFF;
                                    count++;

                                    int nx = x + dx;
                                    int ny = y + dy;
                                    if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                                    {
                                        int nIdx = ny * width + nx;
                                        int nArgb = pixels[nIdx];
                                        sumA += (nArgb >> 24) & 0xFF;
                                        sumR += (nArgb >> 16) & 0xFF;
                                        sumG += (nArgb >> 8) & 0xFF;
                                        sumB += nArgb & 0xFF;
                                        count++;
                                    }

                                    nx = x - dx;
                                    ny = y - dy;
                                    if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                                    {
                                        int nIdx = ny * width + nx;
                                        int nArgb = pixels[nIdx];
                                        sumA += (nArgb >> 24) & 0xFF;
                                        sumR += (nArgb >> 16) & 0xFF;
                                        sumG += (nArgb >> 8) & 0xFF;
                                        sumB += nArgb & 0xFF;
                                        count++;
                                    }

                                    int avgA = sumA / count;
                                    int avgR = sumR / count;
                                    int avgG = sumG / count;
                                    int avgB = sumB / count;
                                    result[idx] = (avgA << 24) | (avgR << 16) | (avgG << 8) | avgB;
                                }
                            }

                            raster.SaveArgb32Pixels(new Rectangle(0, 0, width, height), result);

                            string outputPath = $"output_page_{i}.png";
                            string outputDir = Path.GetDirectoryName(outputPath);
                            if (!string.IsNullOrWhiteSpace(outputDir))
                            {
                                Directory.CreateDirectory(outputDir);
                            }

                            PngOptions options = new PngOptions
                            {
                                Source = new FileCreateSource(outputPath, false)
                            };
                            raster.Save(outputPath, options);
                        }
                    }
                }
                else
                {
                    Console.Error.WriteLine("Input image is not a multi-page image.");
                    return;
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
 * 1. When you need to create an animated effect by blurring each frame of a multi‑page PNG with a unique direction.
 * 2. When generating a series of preview images where each page should emphasize a different motion direction for visual storytelling.
 * 3. When preparing assets for a game UI that requires per‑frame motion blur to simulate camera movement across different angles.
 * 4. When processing scanned documents saved as a multi‑page PNG and you want to apply directional smoothing to each page for better readability.
 * 5. When automating batch image processing to add custom motion blur to each layer of a multi‑page PNG before exporting to a PDF.
 */

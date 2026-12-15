// HOW-TO: Automatically Remove Solid Color Borders from BMP Images in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath) ?? ".";
            Directory.CreateDirectory(outputDir);

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Determine border color (top-left pixel)
                Color borderColor = image.GetPixel(0, 0);

                int top = 0, bottom = image.Height - 1, left = 0, right = image.Width - 1;

                // Find top boundary
                for (int y = 0; y < image.Height; y++)
                {
                    bool same = true;
                    for (int x = 0; x < image.Width; x++)
                    {
                        if (image.GetPixel(x, y) != borderColor)
                        {
                            same = false;
                            break;
                        }
                    }
                    if (!same)
                    {
                        top = y;
                        break;
                    }
                }

                // Find bottom boundary
                for (int y = image.Height - 1; y >= 0; y--)
                {
                    bool same = true;
                    for (int x = 0; x < image.Width; x++)
                    {
                        if (image.GetPixel(x, y) != borderColor)
                        {
                            same = false;
                            break;
                        }
                    }
                    if (!same)
                    {
                        bottom = y;
                        break;
                    }
                }

                // Find left boundary
                for (int x = 0; x < image.Width; x++)
                {
                    bool same = true;
                    for (int y = top; y <= bottom; y++)
                    {
                        if (image.GetPixel(x, y) != borderColor)
                        {
                            same = false;
                            break;
                        }
                    }
                    if (!same)
                    {
                        left = x;
                        break;
                    }
                }

                // Find right boundary
                for (int x = image.Width - 1; x >= 0; x--)
                {
                    bool same = true;
                    for (int y = top; y <= bottom; y++)
                    {
                        if (image.GetPixel(x, y) != borderColor)
                        {
                            same = false;
                            break;
                        }
                    }
                    if (!same)
                    {
                        right = x;
                        break;
                    }
                }

                int cropWidth = right - left + 1;
                int cropHeight = bottom - top + 1;

                if (cropWidth > 0 && cropHeight > 0 && (cropWidth != image.Width || cropHeight != image.Height))
                {
                    var cropRect = new Rectangle(left, top, cropWidth, cropHeight);
                    image.Crop(cropRect);
                }

                image.Save(outputPath, new BmpOptions());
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
 * 1. When processing scanned BMP documents that have a uniform white margin, you can use this code to trim the margin before OCR or archival.
 * 2. When preparing BMP screenshots captured from legacy applications that include a solid background frame, the code automatically crops the frame for cleaner UI analysis.
 * 3. When batch‑converting BMP assets for a game engine, removing solid color borders ensures consistent sprite dimensions without manual editing.
 * 4. When feeding BMP images into a computer‑vision pipeline, stripping uniform borders improves feature detection and reduces false positives.
 * 5. When generating thumbnails from BMP files that contain padding, the code trims the padding so the thumbnail focuses on the actual content.
 */

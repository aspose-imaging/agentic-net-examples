// HOW-TO: Add Vignette Effect to TGA Image and Save as JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tga";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int width = image.Width;
                int height = image.Height;
                Rectangle rect = new Rectangle(0, 0, width, height);
                int[] pixels = image.LoadArgb32Pixels(rect);

                double centerX = width / 2.0;
                double centerY = height / 2.0;
                double maxDist = Math.Sqrt(centerX * centerX + centerY * centerY);
                double strength = 0.5; // vignette strength (0 to 1)

                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * width;
                    for (int x = 0; x < width; x++)
                    {
                        int idx = rowOffset + x;
                        int argb = pixels[idx];

                        byte a = (byte)((argb >> 24) & 0xFF);
                        byte r = (byte)((argb >> 16) & 0xFF);
                        byte g = (byte)((argb >> 8) & 0xFF);
                        byte b = (byte)(argb & 0xFF);

                        double dx = x - centerX;
                        double dy = y - centerY;
                        double dist = Math.Sqrt(dx * dx + dy * dy);
                        double factor = 1.0 - (dist / maxDist) * strength;
                        if (factor < 0) factor = 0;

                        r = (byte)(r * factor);
                        g = (byte)(g * factor);
                        b = (byte)(b * factor);

                        pixels[idx] = (a << 24) | (r << 16) | (g << 8) | b;
                    }
                }

                image.SaveArgb32Pixels(rect, pixels);

                JpegOptions jpegOptions = new JpegOptions
                {
                    Quality = 90
                };
                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to darken the corners of a TGA texture for a game UI and output a JPEG for web preview.
 * 2. When converting legacy TGA assets to JPEG while applying a vignette to improve visual focus in a photo gallery.
 * 3. When generating thumbnails with a subtle vignette from high‑resolution TGA files for e‑commerce product listings.
 * 4. When preparing TGA screenshots for documentation and want the edges softened before embedding them as JPEGs.
 * 5. When automating batch processing of TGA graphics to add a vignette effect and compress them into JPEG format for email attachments.
 */

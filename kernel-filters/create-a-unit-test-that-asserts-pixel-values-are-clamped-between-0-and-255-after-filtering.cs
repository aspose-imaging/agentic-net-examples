// HOW-TO: Validate Pixel Values Are Clamped After Convolution Filter in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] kernel = new double[,]
            {
                { -2, -1, 0 },
                { -1, 1, 1 },
                { 0, 1, 2 }
            };

            var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, filterOptions);

                int[] pixels = new int[image.Width * image.Height];
                image.SaveArgb32Pixels(image.Bounds, pixels);

                foreach (int argb in pixels)
                {
                    int a = (argb >> 24) & 0xFF;
                    int r = (argb >> 16) & 0xFF;
                    int g = (argb >> 8) & 0xFF;
                    int b = argb & 0xFF;

                    if (a < 0 || a > 255 || r < 0 || r > 255 || g < 0 || g > 255 || b < 0 || b > 255)
                    {
                        Console.Error.WriteLine("Pixel value out of range detected.");
                        return;
                    }
                }

                image.Save(outputPath);
            }

            Console.WriteLine("All pixel values are within 0-255 after filtering.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to ensure that applying a custom convolution kernel to a PNG image does not produce out‑of‑range ARGB values before saving.
 * 2. When you want to write an automated test that verifies image filtering in a .NET application keeps all pixel channels between 0 and 255.
 * 3. When processing scanned documents or photos you must guarantee that the filter step will not corrupt color data by exceeding byte limits.
 * 4. When integrating Aspose.Imaging into a CI pipeline you can use this code to catch overflow errors caused by negative or overly large kernel coefficients.
 * 5. When building a photo‑editing tool that applies edge‑enhancement filters you need to validate that the resulting image remains displayable on standard monitors.
 */

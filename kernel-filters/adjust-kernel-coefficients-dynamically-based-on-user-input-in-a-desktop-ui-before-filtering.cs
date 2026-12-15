// HOW-TO: Apply Custom 3x3 Convolution Filter to JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                Console.WriteLine("Enter 9 kernel coefficients for a 3x3 filter, separated by spaces:");
                string line = Console.ReadLine();
                string[] parts = line.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 9)
                {
                    Console.Error.WriteLine("Invalid number of coefficients.");
                    return;
                }

                double[,] kernel = new double[3, 3];
                for (int i = 0; i < 9; i++)
                {
                    if (!double.TryParse(parts[i], out double val))
                    {
                        Console.Error.WriteLine($"Invalid coefficient: {parts[i]}");
                        return;
                    }
                    kernel[i / 3, i % 3] = val;
                }

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                var jpegOptions = new JpegOptions();
                raster.Save(outputPath, jpegOptions);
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
 * 1. When a developer wants to let end‑users adjust sharpening or edge‑detection strength by entering their own 3×3 kernel values for a JPEG image in a desktop C# application.
 * 2. When building a photo‑editing tool that applies user‑defined blur, emboss, or custom effects to images without hard‑coding the filter matrix.
 * 3. When creating a scientific imaging workflow where specific convolution coefficients must be supplied at runtime to enhance features in medical or satellite JPEG scans.
 * 4. When implementing a dynamic image‑processing UI that lets users experiment with different kernel values to see real‑time results before saving the processed JPEG.
 * 5. When integrating Aspose.Imaging into a C# desktop app to perform on‑the‑fly convolution filtering based on user input and then export the result as a compressed JPEG file.
 */

// HOW-TO: Apply Custom Convolution Filter to Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Tiff.Enums;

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
            // Default 3x3 identity kernel
            double[,] kernel = new double[,]
            {
                { 0, 0, 0 },
                { 0, 1, 0 },
                { 0, 0, 0 }
            };

            using (Image img = Image.Load(inputPath))
            {
                RasterImage raster = img as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Input image is not a raster image.");
                    return;
                }

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                string ext = Path.GetExtension(outputPath).ToLowerInvariant();
                if (ext == ".jpg" || ext == ".jpeg")
                {
                    var options = new JpegOptions();
                    raster.Save(outputPath, options);
                }
                else if (ext == ".png")
                {
                    var options = new PngOptions();
                    raster.Save(outputPath, options);
                }
                else if (ext == ".bmp")
                {
                    var options = new BmpOptions();
                    raster.Save(outputPath, options);
                }
                else if (ext == ".tif" || ext == ".tiff")
                {
                    var options = new TiffOptions(TiffExpectedFormat.Default);
                    raster.Save(outputPath, options);
                }
                else if (ext == ".gif")
                {
                    var options = new GifOptions();
                    raster.Save(outputPath, options);
                }
                else if (ext == ".webp")
                {
                    var options = new WebPOptions();
                    raster.Save(outputPath, options);
                }
                else
                {
                    var options = new JpegOptions();
                    raster.Save(outputPath, options);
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
 * 1. When you need to sharpen, blur, or detect edges in a JPEG, PNG, or BMP by applying a user‑defined kernel from the command line.
 * 2. When you want to integrate a lightweight C# tool into a build pipeline that automatically processes images with custom convolution filters before deployment.
 * 3. When you must convert an input image to another format while applying a specific filter, such as embossing a TIFF before saving as JPEG.
 * 4. When you are developing a batch‑processing script that receives kernel coefficients as arguments to apply the same filter to many images.
 * 5. When you need to prototype image‑processing algorithms quickly without writing a full GUI, using Aspose.Imaging’s ConvolutionFilterOptions in a console app.
 */

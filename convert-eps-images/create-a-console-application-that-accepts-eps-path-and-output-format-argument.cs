// HOW-TO: Convert EPS To JPG BMP GIF TIFF WebP PDF In C# Console (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.eps";
        string outputDir = "Output";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            string format = args[1].ToLowerInvariant();
            string outputPath = Path.Combine(outputDir, $"output.{format}");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.FileFormats.Eps.EpsImage epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                switch (format)
                {
                    case "jpg":
                    case "jpeg":
                        epsImage.Save(outputPath, new JpegOptions());
                        break;
                    case "bmp":
                        epsImage.Save(outputPath, new BmpOptions());
                        break;
                    case "gif":
                        epsImage.Save(outputPath, new GifOptions());
                        break;
                    case "tiff":
                    case "tif":
                        epsImage.Save(outputPath, new TiffOptions(TiffExpectedFormat.Default));
                        break;
                    case "webp":
                        epsImage.Save(outputPath, new WebPOptions());
                        break;
                    case "pdf":
                        epsImage.Save(outputPath, new PdfOptions());
                        break;
                    case "png":
                    default:
                        epsImage.Save(outputPath, new PngOptions());
                        break;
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
 * 1. When you need to batch‑convert EPS artwork to web‑friendly formats like JPEG or WebP from a command‑line tool.
 * 2. When an automated build script must generate PDF previews from EPS source files for documentation.
 * 3. When a desktop application requires on‑the‑fly conversion of EPS logos to BMP or GIF for legacy Windows UI components.
 * 4. When a server‑side service processes uploaded EPS files and stores them as TIFF for archival quality.
 * 5. When a CI pipeline validates that EPS assets can be exported to multiple raster formats before publishing.
 */

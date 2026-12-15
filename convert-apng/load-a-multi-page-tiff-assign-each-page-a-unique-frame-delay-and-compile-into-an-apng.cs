// HOW-TO: Convert Multi‑Page TIFF to Animated PNG with Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output/output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image tiffImage = Image.Load(inputPath))
            {
                if (!(tiffImage is IMultipageImage multipage))
                {
                    Console.Error.WriteLine("Input image is not a multipage image.");
                    return;
                }

                int maxWidth = 0;
                int maxHeight = 0;
                foreach (var page in multipage.Pages)
                {
                    if (page.Width > maxWidth) maxWidth = page.Width;
                    if (page.Height > maxHeight) maxHeight = page.Height;
                }

                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                using (ApngImage apngImage = (ApngImage)Image.Create(apngOptions, maxWidth, maxHeight))
                {
                    foreach (var page in multipage.Pages)
                    {
                        using (RasterImage rasterPage = (RasterImage)page)
                        {
                            apngImage.AddFrame(rasterPage);
                        }
                    }

                    apngImage.Save();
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
 * 1. When you need to turn a scanned multi‑page TIFF document into a single animated PNG for web display, this code automates the conversion in C#.
 * 2. When creating product animations from layered TIFF files, the example extracts each page and assembles them into an APNG that can be used on e‑commerce sites.
 * 3. When a medical imaging system stores series of DICOM slices as a TIFF stack, you can generate a lightweight APNG for quick review in browsers.
 * 4. When building a desktop tool that converts multi‑page design assets into animated icons, this snippet shows how to load the TIFF pages and output an APNG with Aspose.Imaging.
 * 5. When implementing a server‑side batch job to compress archival TIFF files into web‑friendly animated PNGs, the code provides a ready‑to‑use C# workflow.
 */

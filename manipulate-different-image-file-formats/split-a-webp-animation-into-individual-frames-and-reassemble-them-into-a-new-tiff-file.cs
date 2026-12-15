// HOW-TO: Extract Frames From Animated WebP And Save As Multi‑Page TIFF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output\\output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (WebPImage webp = (WebPImage)Aspose.Imaging.Image.Load(inputPath))
            {
                if (!(webp is Aspose.Imaging.IMultipageImage multipage))
                {
                    Console.Error.WriteLine("Input is not a multipage WebP image.");
                    return;
                }

                if (multipage.Pages.Count() == 0)
                {
                    Console.Error.WriteLine("No frames found in the WebP animation.");
                    return;
                }

                Aspose.Imaging.RasterImage firstFrame = (Aspose.Imaging.RasterImage)multipage.Pages[0];
                int width = firstFrame.Width;
                int height = firstFrame.Height;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.Source = new FileCreateSource(outputPath, false);
                tiffOptions.BitsPerSample = new ushort[] { 8, 8, 8 };
                tiffOptions.Compression = TiffCompressions.Lzw;

                using (Aspose.Imaging.Image tiffImage = Aspose.Imaging.Image.Create(tiffOptions, width, height))
                {
                    ((Aspose.Imaging.RasterImage)tiffImage).SavePixels(
                        new Aspose.Imaging.Rectangle(0, 0, width, height),
                        firstFrame.LoadPixels(firstFrame.Bounds));

                    for (int i = 1; i < multipage.Pages.Count(); i++)
                    {
                        Aspose.Imaging.RasterImage frame = (Aspose.Imaging.RasterImage)multipage.Pages[i];
                        ((TiffImage)tiffImage).AddFrame(new TiffFrame(tiffOptions, width, height));
                        var tiffFrame = ((TiffImage)tiffImage).Frames[i];
                        tiffFrame.SavePixels(tiffFrame.Bounds, frame.LoadPixels(frame.Bounds));
                    }

                    tiffImage.Save();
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
 * 1. When a developer needs to convert an animated WebP advertisement into a multi‑page TIFF for archival in a document management system.
 * 2. When a developer wants to extract each frame of a WebP animation to edit or watermark them individually before recombining into a TIFF.
 * 3. When a developer must generate a high‑resolution TIFF preview of a WebP animation for printing or publishing workflows.
 * 4. When a developer is building a migration tool that moves legacy WebP animations into TIFF format for compatibility with older imaging software.
 * 5. When a developer needs to programmatically split a WebP animation into frames and store them as a single compressed TIFF file for efficient storage and transmission.
 */

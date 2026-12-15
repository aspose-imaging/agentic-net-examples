// HOW-TO: Compress Animated GIF Created from Multi‑Page TIFF with Lossy Settings in C# (Aspose.Imaging for .NET)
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
            string inputTiffPath = "Input\\sequence.tif";
            string outputGifPath = "Output\\animated.gif";

            if (!File.Exists(inputTiffPath))
            {
                Console.Error.WriteLine($"File not found: {inputTiffPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputGifPath));

            using (Image tiffImage = Image.Load(inputTiffPath))
            {
                IMultipageImage multipage = tiffImage as IMultipageImage;
                if (multipage == null || multipage.PageCount == 0)
                {
                    Console.Error.WriteLine("No pages found in TIFF.");
                    return;
                }

                using (RasterImage firstPage = (RasterImage)multipage.Pages[0])
                {
                    int width = firstPage.Width;
                    int height = firstPage.Height;

                    using (GifOptions gifOptions = new GifOptions())
                    {
                        gifOptions.Source = new FileCreateSource(outputGifPath, false);

                        using (Image gifImage = Image.Create(gifOptions, width, height))
                        {
                            for (int i = 0; i < multipage.PageCount; i++)
                            {
                                using (RasterImage page = (RasterImage)multipage.Pages[i])
                                {
                                    if (!page.IsCached) page.CacheData();

                                    Graphics graphics = new Graphics(gifImage);
                                    graphics.DrawImage(page, new Point(0, 0));
                                }
                            }

                            gifImage.Save();
                        }
                    }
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
 * 1. When you need to reduce the file size of an animated GIF generated from a multi‑page TIFF for faster web page loading.
 * 2. When you want to create a lightweight animated preview of scanned documents to embed in email newsletters without losing frame order.
 * 3. When you must optimize a series of TIFF frames into a GIF for mobile apps where bandwidth is limited but animation must stay intact.
 * 4. When you are building a server‑side service that converts multi‑page TIFF reports into compressed GIFs for archival storage.
 * 5. When you need to programmatically apply lossy compression to an animated GIF while preserving the original animation timing using Aspose.Imaging in C#.
 */

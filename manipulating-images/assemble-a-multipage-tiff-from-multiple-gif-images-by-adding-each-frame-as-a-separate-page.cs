// HOW-TO: Create Multipage TIFF from Multiple GIF Frames in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input GIF file paths (hardcoded)
            string gifPath1 = "Input\\anim1.gif";
            string gifPath2 = "Input\\anim2.gif";

            // Validate input files
            if (!File.Exists(gifPath1))
            {
                Console.Error.WriteLine($"File not found: {gifPath1}");
                return;
            }
            if (!File.Exists(gifPath2))
            {
                Console.Error.WriteLine($"File not found: {gifPath2}");
                return;
            }

            // Output TIFF path (hardcoded)
            string outputPath = "Output\\multipage.tif";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Prepare TIFF options
            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);

            // Load first GIF to obtain initial dimensions
            using (GifImage firstGif = (GifImage)Image.Load(gifPath1))
            {
                firstGif.ActiveFrame = (GifFrameBlock)firstGif.Pages[0];
                RasterCachedImage firstRaster = (RasterCachedImage)firstGif;
                if (!firstRaster.IsCached)
                {
                    firstRaster.CacheData();
                }
                int width = firstRaster.Width;
                int height = firstRaster.Height;

                // Create the multipage TIFF with the dimensions of the first frame
                using (TiffImage tiff = (TiffImage)Image.Create(tiffOptions, width, height))
                {
                    // Add first frame pixels
                    var firstPixels = firstRaster.LoadPixels(firstRaster.Bounds);
                    tiff.ActiveFrame.SavePixels(tiff.ActiveFrame.Bounds, firstPixels);

                    // Process all GIFs and their frames
                    string[] gifPaths = new string[] { gifPath1, gifPath2 };
                    foreach (string gifPath in gifPaths)
                    {
                        using (GifImage gif = (GifImage)Image.Load(gifPath))
                        {
                            for (int i = 0; i < gif.PageCount; i++)
                            {
                                // Skip the first frame of the first GIF (already added)
                                if (gifPath == gifPath1 && i == 0)
                                    continue;

                                gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                                RasterCachedImage raster = (RasterCachedImage)gif;
                                if (!raster.IsCached)
                                {
                                    raster.CacheData();
                                }
                                var pixels = raster.LoadPixels(raster.Bounds);

                                // Add a new frame to the TIFF
                                tiff.AddFrame(new TiffFrame(tiffOptions, raster.Width, raster.Height));
                                tiff.ActiveFrame = tiff.Frames[tiff.Frames.Count() - 1];
                                tiff.ActiveFrame.SavePixels(tiff.ActiveFrame.Bounds, pixels);
                            }
                        }
                    }

                    // Save the multipage TIFF
                    tiff.Save(outputPath);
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
 * 1. When you need to combine animated GIFs into a single multipage TIFF for archival or printing purposes.
 * 2. When a web application must generate a high‑resolution TIFF document from several GIF assets to preserve each frame as a separate page.
 * 3. When converting user‑uploaded GIF animations into a multipage TIFF for compatibility with legacy imaging systems.
 * 4. When creating a PDF‑like document by stitching multiple GIF frames into a TIFF that can be easily viewed in standard image viewers.
 * 5. When automating batch processing to merge multiple GIF files into one TIFF file for efficient storage and transmission.
 */

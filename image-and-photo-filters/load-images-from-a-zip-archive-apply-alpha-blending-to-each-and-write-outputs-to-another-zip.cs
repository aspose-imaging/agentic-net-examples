// HOW-TO: Alpha Blend Images From a ZIP and Export to New ZIP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputZipPath = "input.zip";
            string outputZipPath = "output.zip";

            if (!File.Exists(inputZipPath))
            {
                Console.Error.WriteLine($"File not found: {inputZipPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputZipPath) ?? ".");

            using (FileStream inputZipStream = new FileStream(inputZipPath, FileMode.Open, FileAccess.Read))
            using (var inputArchive = new System.IO.Compression.ZipArchive(inputZipStream, System.IO.Compression.ZipArchiveMode.Read, true))
            using (FileStream outputZipStream = new FileStream(outputZipPath, FileMode.Create, FileAccess.Write))
            using (var outputArchive = new System.IO.Compression.ZipArchive(outputZipStream, System.IO.Compression.ZipArchiveMode.Create, true))
            {
                foreach (var entry in inputArchive.Entries)
                {
                    if (string.IsNullOrEmpty(entry.Name))
                        continue; // skip directories

                    string ext = Path.GetExtension(entry.Name).ToLowerInvariant();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp" && ext != ".gif" && ext != ".webp" && ext != ".tif" && ext != ".tiff")
                        continue; // skip non-image files

                    using (MemoryStream entryData = new MemoryStream())
                    {
                        using (var entryStream = entry.Open())
                        {
                            entryStream.CopyTo(entryData);
                        }
                        entryData.Position = 0;

                        using (RasterImage background = (RasterImage)Image.Load(entryData))
                        {
                            // Create overlay of same size with semi-transparent red
                            string tempOverlayPath = Path.GetTempFileName();
                            Source overlaySource = new FileCreateSource(tempOverlayPath, false);
                            BmpOptions overlayOptions = new BmpOptions() { Source = overlaySource };
                            using (RasterImage overlay = (RasterImage)Image.Create(overlayOptions, background.Width, background.Height))
                            {
                                int pixelCount = background.Width * background.Height;
                                int[] overlayPixels = new int[pixelCount];
                                int argb = Aspose.Imaging.Color.FromArgb(127, 255, 0, 0).ToArgb();
                                for (int i = 0; i < pixelCount; i++)
                                {
                                    overlayPixels[i] = argb;
                                }
                                overlay.SaveArgb32Pixels(overlay.Bounds, overlayPixels);

                                // Alpha blend overlay onto background
                                background.Blend(new Aspose.Imaging.Point(0, 0), overlay, 127);
                            }
                            File.Delete(tempOverlayPath);

                            // Prepare output entry
                            var outEntry = outputArchive.CreateEntry(entry.FullName);
                            using (var outStream = outEntry.Open())
                            {
                                if (ext == ".jpg" || ext == ".jpeg")
                                {
                                    JpegOptions opts = new JpegOptions() { Quality = 90 };
                                    background.Save(outStream, opts);
                                }
                                else if (ext == ".png")
                                {
                                    PngOptions opts = new PngOptions();
                                    background.Save(outStream, opts);
                                }
                                else if (ext == ".bmp")
                                {
                                    BmpOptions opts = new BmpOptions();
                                    background.Save(outStream, opts);
                                }
                                else if (ext == ".gif")
                                {
                                    GifOptions opts = new GifOptions();
                                    background.Save(outStream, opts);
                                }
                                else if (ext == ".webp")
                                {
                                    WebPOptions opts = new WebPOptions();
                                    background.Save(outStream, opts);
                                }
                                else if (ext == ".tif" || ext == ".tiff")
                                {
                                    TiffOptions opts = new TiffOptions(TiffExpectedFormat.Default);
                                    background.Save(outStream, opts);
                                }
                            }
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
 * 1. When you need to process a batch of user‑uploaded photos stored in a ZIP, apply alpha‑blending transparency, and provide the modified images as a single downloadable archive.
 * 2. When an e‑commerce platform wants to add semi‑transparent watermarks to product images that are archived for bulk export.
 * 3. When a digital asset management system must adjust the opacity of legacy image collections and repackage them into a new ZIP file.
 * 4. When a backend service receives compressed image packs, blends each image with a background layer, and returns the results bundled in a ZIP for the client application.
 * 5. When an automated reporting tool generates chart images, applies a uniform overlay using alpha blending, and distributes the final visuals as a ZIP archive.
 */

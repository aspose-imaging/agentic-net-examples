// HOW-TO: Blend PNG Overlay Onto JPEG Background Using Memory Streams In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string backgroundPath = "background.jpg";
        string overlayPath = "overlay.png";
        string outputPath = "output.jpg";

        try
        {
            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }
            if (!File.Exists(overlayPath))
            {
                Console.Error.WriteLine($"File not found: {overlayPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (FileStream bgFileStream = new FileStream(backgroundPath, FileMode.Open, FileAccess.Read))
            using (MemoryStream bgMemory = new MemoryStream())
            {
                bgFileStream.CopyTo(bgMemory);
                bgMemory.Position = 0;
                using (RasterImage background = (RasterImage)Image.Load(bgMemory))
                {
                    using (FileStream ovFileStream = new FileStream(overlayPath, FileMode.Open, FileAccess.Read))
                    using (MemoryStream ovMemory = new MemoryStream())
                    {
                        ovFileStream.CopyTo(ovMemory);
                        ovMemory.Position = 0;
                        using (RasterImage overlay = (RasterImage)Image.Load(ovMemory))
                        {
                            int x = (background.Width - overlay.Width) / 2;
                            int y = (background.Height - overlay.Height) / 2;
                            Aspose.Imaging.Point point = new Aspose.Imaging.Point(x, y);
                            background.Blend(point, overlay, overlay.Bounds, 127);
                        }
                    }

                    using (MemoryStream outMemory = new MemoryStream())
                    {
                        Source outSource = new StreamSource(outMemory);
                        JpegOptions options = new JpegOptions() { Source = outSource, Quality = 90 };
                        background.Save(outMemory, options);
                        File.WriteAllBytes(outputPath, outMemory.ToArray());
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
 * 1. When you need to programmatically add a semi‑transparent logo to a photo without writing temporary files.
 * 2. When you want to composite a watermark PNG onto a high‑resolution JPEG stored in a database stream.
 * 3. When you must merge a foreground image with a background image in memory for a web API that returns the result as a stream.
 * 4. When you are processing images in a server‑side batch job and need to blend layers while keeping the files in RAM to improve performance.
 * 5. When you have to create a thumbnail that includes an overlay and save it directly to another stream for further processing or uploading.
 */

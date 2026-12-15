// HOW-TO: Merge Multiple JPEGs Vertically With Quality 85 In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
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
        try
        {
            string[] inputPaths = new string[] { "input1.jpg", "input2.jpg", "input3.jpg" };
            string outputPath = "output\\merged.jpg";

            foreach (var path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int canvasWidth = 0;
            int canvasHeight = 0;

            foreach (var path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    if (img.Width > canvasWidth)
                        canvasWidth = img.Width;
                    canvasHeight += img.Height;
                }
            }

            Source source = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions()
            {
                Source = source,
                Quality = 85
            };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (var path in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        Rectangle bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        int[] pixels = img.LoadArgb32Pixels(img.Bounds);
                        canvas.SaveArgb32Pixels(bounds, pixels);
                        offsetY += img.Height;
                    }
                }

                canvas.Save();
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
 * 1. When you need to combine several scanned receipts into a single JPEG for easy emailing while keeping the file size reasonable by setting the JPEG quality to 85.
 * 2. When creating a vertical photo strip for a social media post, you can merge individual JPEG images and control the output compression using Aspose.Imaging in C#.
 * 3. When generating a printable catalog page that stacks product photos one after another, you can merge the images vertically and specify a consistent JPEG quality to maintain visual fidelity.
 * 4. When automating the preparation of a multi‑page invoice PDF converted to JPEG, you can stitch the page images together vertically and set the JPEG quality to balance clarity and file size.
 * 5. When developing a desktop application that assembles user‑uploaded screenshots into a single JPEG timeline, you can use this code to merge them vertically and enforce a quality level of 85 for consistent appearance.
 */

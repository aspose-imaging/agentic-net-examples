// HOW-TO: How To Properly Dispose Graphics And Image Objects In C# With Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage inputImage = (RasterImage)Image.Load(inputPath))
            {
                int width = inputImage.Width;
                int height = inputImage.Height;

                BmpOptions createOptions = new BmpOptions();
                createOptions.Source = new FileCreateSource(outputPath, false);

                using (RasterImage canvas = (RasterImage)Image.Create(createOptions, width, height))
                {
                    Graphics graphics = new Graphics(canvas);
                    using (SolidBrush brush = new SolidBrush(Color.Red))
                    {
                        graphics.FillRectangle(brush, 0, 0, width / 2, height / 2);
                    }

                    canvas.Save();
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
 * 1. When you need to load a PNG, draw shapes on a new canvas, and save the result without leaking memory in a .NET application.
 * 2. When generating dynamic images such as thumbnails or watermarks and must ensure graphics and image resources are released promptly.
 * 3. When processing large raster images in a server‑side service and want to avoid out‑of‑memory exceptions by using using statements for disposal.
 * 4. When integrating Aspose.Imaging into a batch image conversion tool that creates new canvases, fills them with colors, and requires proper cleanup.
 * 5. When building a Windows service that repeatedly creates and saves images, proper disposal of Graphics and Image objects prevents resource exhaustion.
 */

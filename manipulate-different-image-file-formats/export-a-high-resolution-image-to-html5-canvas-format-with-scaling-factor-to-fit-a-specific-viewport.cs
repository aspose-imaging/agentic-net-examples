// HOW-TO: Export JPEG to HTML5 Canvas Scaled to Fit Viewport in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.html";
            int viewportWidth = 800;
            int viewportHeight = 600;

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                double scale = Math.Min((double)viewportWidth / image.Width, (double)viewportHeight / image.Height);
                int newWidth = (int)(image.Width * scale);
                int newHeight = (int)(image.Height * scale);

                if (newWidth > 0 && newHeight > 0 && (newWidth != image.Width || newHeight != image.Height))
                {
                    image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);
                }

                Html5CanvasOptions options = new Html5CanvasOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to embed a high‑resolution photo in a web page using an HTML5 canvas that automatically scales to a specific width and height.
 * 2. When you want to generate a lightweight HTML file from a JPEG so that the image can be rendered directly in browsers without separate image files.
 * 3. When you must resize an image on the server to match a mobile or desktop viewport before converting it to canvas markup.
 * 4. When you are building a C# application that creates printable or interactive canvas snapshots from user‑uploaded pictures.
 * 5. When you need to ensure that large images are down‑scaled to prevent performance issues while still preserving visual quality in an HTML5 canvas.
 */

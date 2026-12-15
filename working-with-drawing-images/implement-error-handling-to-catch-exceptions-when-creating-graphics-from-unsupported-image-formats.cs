// HOW-TO: Handle Unsupported Image Formats When Creating Graphics in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output\\output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                Graphics graphics;
                try
                {
                    graphics = new Graphics(image);
                }
                catch (Exception gfxEx)
                {
                    Console.Error.WriteLine($"Graphics creation failed: {gfxEx.Message}");
                    return;
                }

                Pen pen = new Pen(Color.Blue, 5);
                graphics.DrawRectangle(pen, new Rectangle(10, 10, 100, 100));

                Source src = new FileCreateSource(outputPath, false);
                PngOptions options = new PngOptions() { Source = src };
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
 * 1. When you need to draw shapes on a PNG file in C# while safely handling formats that Aspose.Imaging cannot render.
 * 2. When your application must verify the existence of an input image, create the output directory, and log errors if the file is missing or unreadable.
 * 3. When you want to catch exceptions thrown by the Graphics constructor for unsupported raster formats to prevent crashes.
 * 4. When you need to add a blue rectangle overlay to an image and save the result as a new PNG using Aspose.Imaging’s PngOptions.
 * 5. When you require a single try‑catch structure that reports any loading, drawing, or saving errors to the console for debugging.
 */

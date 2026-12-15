// HOW-TO: Draw a Green Square on a JPEG and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output/output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                Pen pen = new Pen(Color.Green, 3);
                Graphics graphics = new Graphics(image);
                graphics.DrawRectangle(pen, 50, 50, 100, 100);
                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to highlight a region of interest in a JPEG by drawing a green rectangle with Aspose.Imaging before saving it as a PNG.
 * 2. When generating thumbnails in a C# web app that require a green square overlay to indicate selection, using Graphics.DrawRectangle.
 * 3. When preprocessing images for a reporting tool and must annotate a specific area with a green square using the Pen and Graphics classes.
 * 4. When converting scanned JPEG documents to PNG format while adding a visual green border to guide reviewers.
 * 5. When automating batch image processing to mark product photos with a green square for inventory tracking in a .NET application.
 */

// HOW-TO: Draw a Diagonal Orange Line on a 600x600 BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "diagonal_line.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            using (Image image = Image.Create(options, 600, 600))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.FromArgb(255, 255, 165, 0), 5);
                graphics.DrawLine(pen, 0, 0, 600, 600);
                image.Save();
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
 * 1. When you need to generate a simple placeholder BMP image with a colored diagonal line for UI testing or mock‑ups.
 * 2. When creating a custom watermark or branding element by drawing an orange diagonal across a 600 × 600 bitmap in a desktop application.
 * 3. When producing a diagnostic image that highlights coordinate axes or orientation using Graphics.DrawLine in an image‑processing pipeline.
 * 4. When generating graphics for a game sprite sheet where a diagonal line indicates movement direction on a BMP asset.
 * 5. When automating batch creation of 600 × 600 BMP files with a consistent visual guide for designers using Aspose.Imaging for .NET.
 */

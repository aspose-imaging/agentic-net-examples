// HOW-TO: Create BMP With Shifted Rectangle Using Graphics TranslateTransform In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            int width = 200;
            int height = 150;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 3);
                graphics.DrawRectangle(pen, new Rectangle(20, 20, 100, 60));

                graphics.TranslateTransform(50, 30);
                graphics.DrawRectangle(pen, new Rectangle(20, 20, 80, 40));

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
 * 1. When you need to generate a BMP file with multiple rectangles positioned relative to a moved origin for custom layout in a C# application.
 * 2. When you want to programmatically create a white canvas and draw shapes with precise offsets using Aspose.Imaging’s Graphics.TranslateTransform.
 * 3. When you are building a reporting tool that requires dynamic placement of graphic elements inside a bitmap without manually calculating each shape’s coordinates.
 * 4. When you need to prototype UI mock‑ups by drawing basic geometric shapes and shifting their coordinate system in .NET.
 * 5. When you are converting design specifications into bitmap assets and must apply a translation to align subsequent drawings automatically.
 */

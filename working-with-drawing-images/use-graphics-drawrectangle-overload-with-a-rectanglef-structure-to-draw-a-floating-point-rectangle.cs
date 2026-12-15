// HOW-TO: Draw a Floating Point Rectangle on BMP Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, 200, 200))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 3);
                RectangleF rect = new RectangleF(20.5f, 30.5f, 100.75f, 50.25f);
                graphics.DrawRectangle(pen, rect);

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
 * 1. When you need to generate a BMP file with a precisely positioned and sized rectangle for a custom UI overlay in a .NET application.
 * 2. When you want to create a high‑resolution diagram where rectangle dimensions require sub‑pixel accuracy using the RectangleF structure.
 * 3. When you are building a reporting tool that programmatically adds blue bordered boxes to bitmap charts for visual emphasis.
 * 4. When you need to export vector‑style annotations to a BMP image for legacy systems that only accept bitmap formats.
 * 5. When you are automating the creation of printable templates that require exact floating‑point measurements for cut‑lines or guides.
 */

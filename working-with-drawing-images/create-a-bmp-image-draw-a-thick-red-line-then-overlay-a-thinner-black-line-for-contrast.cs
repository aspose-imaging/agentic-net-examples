// HOW-TO: Create BMP with Thick Red Line and Thin Black Outline in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output\\output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (BmpOptions bmpOptions = new BmpOptions())
            {
                bmpOptions.Source = new FileCreateSource(outputPath, false);
                using (Image image = Image.Create(bmpOptions, 200, 200))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.Clear(Aspose.Imaging.Color.White);

                    Pen thickRedPen = new Pen(Aspose.Imaging.Color.Red, 10);
                    graphics.DrawLine(thickRedPen, new Aspose.Imaging.Point(20, 20), new Aspose.Imaging.Point(180, 180));

                    Pen thinBlackPen = new Pen(Aspose.Imaging.Color.Black, 2);
                    graphics.DrawLine(thinBlackPen, new Aspose.Imaging.Point(20, 20), new Aspose.Imaging.Point(180, 180));

                    image.Save();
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
 * 1. When you need to generate a BMP diagram that highlights a path with a bold red line and a subtle black border for better visibility in a .NET reporting tool.
 * 2. When creating custom icons or UI assets where a prominent red stroke must be emphasized with a thin black edge to improve contrast on light backgrounds.
 * 3. When producing test images for computer‑vision algorithms that require a clear, high‑contrast line pattern in BMP format.
 * 4. When automating the creation of printable schematics that need a thick colored line with a thin outline to meet branding guidelines.
 * 5. When developing a game or simulation that programmatically draws highlighted trajectories on a BMP canvas using Aspose.Imaging in C#.
 */

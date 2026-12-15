// HOW-TO: Create BMP Image with Blue Ellipse and Reset Transform in C# (Aspose.Imaging for .NET)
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
            using (BmpOptions bmpOptions = new BmpOptions())
            {
                bmpOptions.Source = new FileCreateSource(outputPath, false);
                using (Image image = Image.Create(bmpOptions, 200, 200))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.Clear(Aspose.Imaging.Color.White);
                    Pen pen = new Pen(Aspose.Imaging.Color.Blue, 3);
                    graphics.DrawEllipse(pen, 20, 20, 160, 120);
                    graphics.ResetTransform();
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
 * 1. When you need to generate a BMP thumbnail that contains a highlighted ellipse for a reporting dashboard.
 * 2. When you want to programmatically add a blue ellipse overlay to a blank bitmap before saving it as a BMP file.
 * 3. When you are building a custom graphics editor that must reset the transformation matrix after drawing shapes to avoid affecting subsequent drawing operations.
 * 4. When you need to create a simple BMP icon with a centered ellipse for use in Windows desktop applications.
 * 5. When you are testing Aspose.Imaging’s Graphics API and want to verify that ResetTransform restores the default coordinate system after drawing.
 */

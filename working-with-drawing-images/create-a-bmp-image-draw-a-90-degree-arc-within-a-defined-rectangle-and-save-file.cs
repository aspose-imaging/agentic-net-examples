// HOW-TO: Create BMP Image With 90 Degree Arc Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 300;
            int height = 300;

            using (var image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 2);
                Rectangle rect = new Rectangle(50, 50, 200, 200);
                graphics.DrawArc(pen, rect, 0, 90);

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
 * 1. When you need to generate a BMP file that contains a quarter‑circle graphic for a Windows desktop icon.
 * 2. When you want to programmatically draw a 90‑degree arc inside a defined rectangle for a custom chart or gauge in a .NET application.
 * 3. When you must create a simple vector‑based illustration in BMP format for legacy systems that only support bitmap images.
 * 4. When you are automating the production of test images that include precise arc geometry to validate image‑processing algorithms.
 * 5. When you need to embed a blue arc into a white background BMP as part of a report or documentation image generated on the server.
 */

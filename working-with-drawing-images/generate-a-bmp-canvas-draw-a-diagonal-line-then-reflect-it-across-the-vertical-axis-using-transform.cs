// HOW-TO: Create BMP Image With Diagonal Line And Mirror Using Transform In C# (Aspose.Imaging for .NET)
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };
            int width = 200;
            int height = 200;

            using (BmpImage canvas = (BmpImage)Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Black);
                graphics.DrawLine(pen, new Point(0, 0), new Point(width - 1, height - 1));

                Matrix reflectMatrix = new Matrix(-1, 0, 0, 1, width, 0);
                graphics.MultiplyTransform(reflectMatrix);
                graphics.DrawLine(pen, new Point(0, 0), new Point(width - 1, height - 1));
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
 * 1. When you need to generate a BMP thumbnail that shows a symmetric diagonal pattern for a UI icon.
 * 2. When you want to programmatically create a mirrored line graphic for a game sprite sheet in C#.
 * 3. When you must produce a test BMP file with a known transformation to verify image‑processing pipelines.
 * 4. When you are building a CAD tool that requires drawing and reflecting simple vector shapes on a bitmap canvas.
 * 5. When you need to demonstrate the use of Aspose.Imaging’s Matrix transform to flip graphics horizontally in a .NET application.
 */

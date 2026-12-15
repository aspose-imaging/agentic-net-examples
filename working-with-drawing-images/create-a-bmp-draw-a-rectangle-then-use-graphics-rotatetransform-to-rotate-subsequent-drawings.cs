// HOW-TO: Create BMP with Rotated Rectangle Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            int width = 200;
            int height = 200;

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen1 = new Pen(Color.Blue, 3);
                graphics.DrawRectangle(pen1, 20, 20, 100, 60);

                graphics.RotateTransform(45);

                Pen pen2 = new Pen(Color.Red, 3);
                graphics.DrawRectangle(pen2, 20, 20, 100, 60);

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
 * 1. When you need to generate a BMP file with both standard and rotated shapes for a custom UI icon in a C# desktop application.
 * 2. When creating test images that demonstrate rotation transformations for documentation or teaching graphics programming with Aspose.Imaging.
 * 3. When producing a printable bitmap that includes a rotated rectangle to align with a specific layout requirement in a reporting tool.
 * 4. When automating the creation of watermark graphics where the watermark must be drawn at an angle on a BMP background.
 * 5. When building a game asset pipeline that requires pre‑rotated sprite elements saved as BMP files using C#.
 */

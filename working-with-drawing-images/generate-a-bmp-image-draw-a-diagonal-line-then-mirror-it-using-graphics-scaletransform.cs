// HOW-TO: Create BMP with Mirrored Diagonal Line Using Graphics ScaleTransform in C# (Aspose.Imaging for .NET)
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

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Black, 2);

                graphics.DrawLine(pen, 0, 0, width - 1, height - 1);

                graphics.ScaleTransform(-1, 1);
                graphics.TranslateTransform(-width, 0);
                graphics.DrawLine(pen, 0, 0, width - 1, height - 1);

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
 * 1. When you need to generate a simple BMP icon that includes a symmetric diagonal line for UI components.
 * 2. When you want to programmatically add a mirrored diagonal line effect to a logo or watermark in a .NET application.
 * 3. When you are building a batch process that creates BMP assets with reflected graphics for game sprites.
 * 4. When you need to demonstrate or test Aspose.Imaging’s Graphics transformations such as ScaleTransform and TranslateTransform in C#.
 * 5. When you are automating the creation of printable diagrams that require a mirrored diagonal line without using external design tools.
 */

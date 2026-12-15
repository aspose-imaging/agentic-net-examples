// HOW-TO: Create BMP Image With Teal Background And Centered White Ellipse In C# (Aspose.Imaging for .NET)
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
        string outputPath = "output\\output.bmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            int width = 400;
            int height = 300;
            using (Image image = Image.Create(bmpOptions, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.Teal);
                int ellipseWidth = (int)(width * 0.8);
                int ellipseHeight = (int)(height * 0.8);
                int x = (width - ellipseWidth) / 2;
                int y = (height - ellipseHeight) / 2;
                var pen = new Pen(Aspose.Imaging.Color.White, 3);
                graphics.DrawEllipse(pen, x, y, ellipseWidth, ellipseHeight);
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
 * 1. When you need to generate a simple BMP placeholder graphic with a solid teal background for UI mockups.
 * 2. When you want to programmatically add a centered white ellipse to an image for logo or badge creation.
 * 3. When you are automating the production of test images in BMP format to verify image‑processing pipelines.
 * 4. When you need to create a custom background and overlay shape for a game sprite sheet without using external design tools.
 * 5. When you are building a reporting tool that inserts a teal‑filled BMP with a white ellipse as a visual marker in generated documents.
 */

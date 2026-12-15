// HOW-TO: Create BMP Image with Nested Rectangles Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        try
        {
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            int width = 200;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen bluePen = new Pen(Color.Blue, 3);
                Rectangle outerRect = new Rectangle(20, 20, 160, 160);
                graphics.DrawRectangle(bluePen, outerRect);

                Pen redPen = new Pen(Color.Red, 3);
                Rectangle fullRect = new Rectangle(0, 0, 200, 200);
                graphics.DrawRectangle(redPen, fullRect);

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
 * 1. When you need to programmatically generate a BMP file that contains a bordered diagram, such as a simple UI mock‑up or a placeholder graphic, you can use this code to draw rectangles and save the image.
 * 2. When creating test assets for image‑processing pipelines, this snippet lets you produce a BMP with known geometric shapes to verify detection or cropping algorithms.
 * 3. When building a reporting tool that adds visual frames around data sections, you can draw outer and full‑size rectangles on a BMP to highlight content areas.
 * 4. When automating the creation of printable labels or badges that require a solid background and defined borders, the code demonstrates how to draw and export the layout as a BMP.
 * 5. When teaching or prototyping basic graphics operations in C# with Aspose.Imaging, this example shows how to initialize an image, clear it, draw shapes, and persist the result.
 */

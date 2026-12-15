// HOW-TO: Create SVG with Shapes and Solid Fills Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-14
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.svg";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (var outputStream = new FileStream(outputPath, FileMode.Create))
            {
                var svgOptions = new SvgOptions();
                using (var image = Image.Create(svgOptions, 400, 400))
                {
                    var graphics = new Graphics(image);
                    graphics.Clear(Color.White);

                    var pen1 = new Pen(Color.Black, 2);
                    using (var brush1 = new SolidBrush(Color.LightBlue))
                    {
                        graphics.DrawRectangle(pen1, 50, 50, 300, 200);
                        graphics.FillRectangle(brush1, 50, 50, 300, 200);
                    }

                    var pen2 = new Pen(Color.Red, 2);
                    using (var brush2 = new SolidBrush(Color.LightCoral))
                    {
                        graphics.DrawEllipse(pen2, 100, 100, 200, 150);
                        graphics.FillEllipse(brush2, 100, 100, 200, 150);
                    }

                    image.Save(outputStream, svgOptions);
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
 * 1. When you need to generate a scalable SVG logo with rectangles and ellipses programmatically using Aspose.Imaging in a C# web service.
 * 2. When you want to create dynamic vector diagrams for technical documentation without manual design, leveraging Aspose.Imaging’s SVG support.
 * 3. When an application must export user‑drawn shapes as an SVG file for high‑resolution printing using Aspose.Imaging for .NET.
 * 4. When you are building a reporting engine that embeds simple vector graphics like colored bars and ellipses into SVG charts via Aspose.Imaging.
 * 5. When you need to automate the creation of SVG assets for responsive web pages directly from C# code with Aspose.Imaging.
 */

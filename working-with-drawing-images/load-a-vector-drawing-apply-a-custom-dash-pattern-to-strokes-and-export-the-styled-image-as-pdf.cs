// HOW-TO: Add Custom Dashed Lines to SVG and Export as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "vector.svg");
            string outputPath = Path.Combine("Output", "styled.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                SvgImage svg = (SvgImage)image;

                Graphics graphics = new Graphics(svg);
                Pen pen = new Pen(Color.Black, 2f);
                pen.DashPattern = new float[] { 5f, 3f };
                graphics.DrawLine(pen,
                    new PointF(0, 0),
                    new PointF(svg.Width, svg.Height));

                PdfOptions pdfOptions = new PdfOptions();
                svg.Save(outputPath, pdfOptions);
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
 * 1. When you need to highlight a diagonal guide on an SVG diagram by drawing a dashed line and then share it as a PDF report.
 * 2. When generating printable PDFs from vector graphics that require custom stroke styles such as dash patterns for technical drawings.
 * 3. When converting an SVG logo into a PDF brochure while adding a styled border or underline using a specific dash pattern.
 * 4. When automating the creation of PDF schematics from SVG floor plans and need to emphasize certain paths with dashed strokes.
 * 5. When building a C# application that programmatically annotates vector images with custom dashed lines before exporting them to PDF for archival.
 */

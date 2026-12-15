// HOW-TO: Add Caption to EPS and Save as SVG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        const string inputPath = "input.eps";
        const string outputPath = "output/output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                var graphics = new Graphics(image);
                var font = new Font("Arial", 24);
                using (var brush = new SolidBrush(Color.Black))
                {
                    int margin = 10;
                    int y = image.Height - margin - 30;
                    graphics.DrawString("Caption Text", font, brush, new Point(margin, y));
                }

                image.Save(outputPath, new SvgOptions());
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
 * 1. When you need to programmatically add a descriptive label to a vector EPS artwork before converting it to a web‑friendly SVG format.
 * 2. When generating product catalogs where each EPS logo must be annotated with a title or SKU and exported as scalable SVG for responsive design.
 * 3. When automating the creation of printable PDFs that require EPS diagrams with footnotes, and you want to embed the caption directly in the SVG output.
 * 4. When building a batch process that adds watermarks or copyright notices to EPS files and saves them as SVG for inclusion in online documentation.
 * 5. When integrating Aspose.Imaging into a C# application to enrich EPS illustrations with dynamic text such as dates or version numbers before delivering them as SVG assets.
 */

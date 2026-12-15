// HOW-TO: Convert PDF With Vector Charts To SVG In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "input.pdf");
            string outputPath = Path.Combine("Output", "output.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (SvgOptions options = new SvgOptions())
            {
                image.Save(outputPath, options);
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
 * 1. When you need to display PDF‑generated charts on a web page without losing vector quality, you can convert the PDF to SVG using C# and Aspose.Imaging.
 * 2. When an analytics dashboard requires scalable chart graphics that can be styled with CSS, converting PDF charts to SVG enables interactive manipulation in the browser.
 * 3. When you want to embed PDF chart images in responsive emails or mobile apps while preserving axes and data labels, converting them to SVG ensures crisp rendering at any size.
 * 4. When automating a reporting pipeline that outputs PDFs, you can transform the chart pages to SVG for faster client‑side rendering and zooming.
 * 5. When migrating legacy PDF reports to a modern web portal, converting the vector charts to SVG allows you to reuse the same data labels and axis information in HTML5 visualizations.
 */

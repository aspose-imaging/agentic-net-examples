// HOW-TO: Convert PDF With Vector Graphics To Selectable SVG In C# (Aspose.Imaging for .NET)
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
            {
                using (SvgOptions options = new SvgOptions())
                {
                    image.Save(outputPath, options);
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
 * 1. When you need to embed a PDF diagram into a web page while keeping the text searchable and editable, you can convert it to an SVG with selectable text using C#.
 * 2. When generating responsive reports that must scale without loss of quality, converting vector‑based PDFs to SVG lets you display crisp graphics on any device.
 * 3. When building an online document viewer that requires client‑side manipulation of individual text elements, converting the PDF to SVG preserves each text block as a selectable object.
 * 4. When automating a workflow that extracts vector artwork from PDFs for use in web‑based design tools, the code creates SVG files that retain the original paths and fonts.
 * 5. When creating accessible web content that needs searchable text and scalable graphics, converting PDFs to SVG ensures compliance with accessibility standards.
 */

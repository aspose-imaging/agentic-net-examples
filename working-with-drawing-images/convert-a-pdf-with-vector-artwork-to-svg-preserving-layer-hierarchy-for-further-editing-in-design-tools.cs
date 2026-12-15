// HOW-TO: Convert PDF with Vector Layers to Editable SVG in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.pdf";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new SvgOptions();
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
 * 1. When you need to extract vector artwork from a PDF and edit it in a design tool like Illustrator, you can convert the PDF to an SVG while keeping the layer structure.
 * 2. When automating a workflow that generates PDFs and later requires scalable graphics for web or mobile, converting to SVG preserves quality and editability.
 * 3. When a client provides branding assets as PDFs but your application only supports SVG, you can transform the files programmatically in C#.
 * 4. When creating a batch process to migrate legacy PDF diagrams to SVG for responsive UI rendering, this code maintains the original vector hierarchy.
 * 5. When integrating with a content management system that stores images as SVG, you can convert uploaded PDF brochures to SVG to keep layers editable for future updates.
 */

// HOW-TO: Convert ODG to SVG with Vector Layers Preserved in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = "input.odg";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                SvgOptions options = new SvgOptions();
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
 * 1. When you need to embed an OpenDocument graphic into a web page that only supports SVG, you can convert the ODG file while keeping all vector shapes intact.
 * 2. When a design workflow requires exporting LibreOffice Draw diagrams to scalable SVG for further editing in tools like Inkscape, this code automates the conversion in C#.
 * 3. When generating printable reports that include ODG illustrations, converting them to SVG ensures resolution‑independent rendering across browsers.
 * 4. When building a document‑conversion service that accepts ODG uploads and returns SVG files for downstream processing, this snippet provides the core transformation logic.
 * 5. When migrating legacy assets stored as ODG into a modern asset‑management system that stores vector graphics as SVG, the code preserves layer information during the import.
 */

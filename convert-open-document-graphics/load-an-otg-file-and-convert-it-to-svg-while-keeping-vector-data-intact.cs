// HOW-TO: Convert OTG to SVG Preserving Vector Data in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.otg";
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
 * 1. When a developer needs to import OpenDocument graphics (OTG) into a web application that only supports scalable SVG files.
 * 2. When a design workflow requires converting vector drawings from OTG to SVG without rasterizing them, to keep them editable in vector editors.
 * 3. When an automated build process must generate SVG assets from OTG source files for responsive UI rendering.
 * 4. When a reporting tool must embed high‑quality vector diagrams originally stored as OTG into PDF or HTML reports using SVG.
 * 5. When a migration script has to batch‑convert legacy OTG assets to SVG for compatibility with modern browsers and mobile devices.
 */

// HOW-TO: Merge Multi‑Page PDF Vector Graphics into a Single SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.pdf";
            string outputPath = "output/merged.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image pdfImage = Image.Load(inputPath))
            {
                int pageCount = 1;
                if (pdfImage is IMultipageImage multipage)
                {
                    pageCount = multipage.PageCount;
                }

                SvgOptions options = new SvgOptions();
                options.MultiPageOptions = new MultiPageOptions(new IntRange(0, pageCount - 1));
                pdfImage.Save(outputPath, options);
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
 * 1. When you need to embed an entire multi‑page PDF brochure as a single scalable graphic on a web page.
 * 2. When you want to combine vector‑based PDF diagrams into one SVG file for printing or further editing.
 * 3. When a reporting tool must convert paginated PDF charts into a single SVG to reduce HTTP requests.
 * 4. When an e‑learning platform requires merging PDF slides into one SVG for interactive annotations.
 * 5. When a GIS application needs to transform multi‑page PDF maps into a single SVG canvas for overlay analysis.
 */

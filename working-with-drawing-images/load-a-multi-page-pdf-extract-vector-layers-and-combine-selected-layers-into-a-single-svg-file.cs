// HOW-TO: Extract Selected PDF Pages As Combined SVG Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.pdf";
            string outputPath = "output/combined.svg";
            string tempDir = "temp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(tempDir);

            using (Image pdf = Image.Load(inputPath))
            {
                if (!(pdf is IMultipageImage multipage))
                {
                    Console.Error.WriteLine("The loaded file is not a multipage image.");
                    return;
                }

                List<int> selectedPages = new List<int> { 0, 1 }; // zero‑based page indices
                List<string> tempSvgPaths = new List<string>();

                foreach (int pageIndex in selectedPages)
                {
                    if (pageIndex < 0 || pageIndex >= multipage.PageCount)
                        continue;

                    SvgOptions options = new SvgOptions();
                    options.MultiPageOptions = new MultiPageOptions(new IntRange(pageIndex + 1, 1));

                    string tempPath = Path.Combine(tempDir, $"page_{pageIndex + 1}.svg");
                    Directory.CreateDirectory(Path.GetDirectoryName(tempPath));
                    pdf.Save(tempPath, options);
                    tempSvgPaths.Add(tempPath);
                }

                if (tempSvgPaths.Count == 0)
                {
                    Console.Error.WriteLine("No pages were exported.");
                    return;
                }

                string combinedInner = "";
                string header = "";

                for (int i = 0; i < tempSvgPaths.Count; i++)
                {
                    string content = File.ReadAllText(tempSvgPaths[i]);
                    int startIdx = content.IndexOf('>');
                    int endIdx = content.LastIndexOf("</svg>", StringComparison.Ordinal);
                    if (startIdx < 0 || endIdx <= startIdx)
                        continue;

                    if (i == 0)
                        header = content.Substring(0, startIdx + 1);

                    string inner = content.Substring(startIdx + 1, endIdx - (startIdx + 1));
                    combinedInner += inner;
                }

                string combinedSvg = header + combinedInner + "</svg>";
                File.WriteAllText(outputPath, combinedSvg);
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
 * 1. When you need to convert specific pages of a multi‑page PDF into a single scalable vector graphic for web display.
 * 2. When you want to isolate vector layers from a PDF and merge them into one SVG for further editing in design tools.
 * 3. When generating a printable poster that combines several PDF pages into one high‑resolution SVG file.
 * 4. When creating an interactive diagram where selected PDF pages must be combined into a single SVG for a zoomable UI.
 * 5. When automating a workflow that extracts vector content from PDFs and consolidates it into a single SVG for archival or reuse.
 */

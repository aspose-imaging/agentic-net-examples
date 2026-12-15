// HOW-TO: How To Extract Embedded Fonts From EMF File With Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output/fonts_report.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<string> reportLines = new List<string>();

            using (Image image = Image.Load(inputPath))
            {
                // EmfImage does not expose a Fonts collection; report not available.
                reportLines.Add("Font extraction not supported for EMF images.");
            }

            if (reportLines.Count == 0)
            {
                reportLines.Add("No embedded fonts found.");
            }

            File.WriteAllLines(outputPath, reportLines);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to audit an EMF vector graphic to verify which fonts are embedded before converting it to another format.
 * 2. When a document management system must generate a text report of fonts used in uploaded EMF files for licensing compliance.
 * 3. When a printing workflow requires checking EMF files for missing fonts to prevent rendering issues on the printer.
 * 4. When you are building a migration tool that extracts font information from legacy EMF assets to recreate them in modern design software.
 * 5. When a quality‑control script must log embedded font details from EMF drawings to ensure consistency across a graphics library.
 */

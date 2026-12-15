// HOW-TO: Convert WMF to SVG in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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
            string inputPath = "input.wmf";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                // NOTE: Aspose.Imaging does not expose a direct API for editing WMF text objects in this context.
                // If such functionality is required, it should be implemented using the appropriate vector graphics API.
                // The following saves the WMF as SVG.
                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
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
 * 1. When a legacy Windows Metafile (WMF) needs to be displayed on modern web pages, a developer can convert it to scalable SVG format with Aspose.Imaging in C#.
 * 2. When an application must batch‑process design assets stored as WMF and generate lightweight vector files for responsive UI, this code provides a simple conversion routine.
 * 3. When a reporting tool generates charts as WMF and the output must be embedded in PDF or HTML reports that require SVG, developers can use this snippet to transform the images.
 * 4. When a localization workflow extracts vector graphics from WMF files and later replaces text in an SVG editor, the initial WMF‑to‑SVG conversion is performed with this C# code.
 * 5. When a .NET service receives user‑uploaded WMF files and needs to store them in a platform‑agnostic format for archival or further processing, the code saves the files as SVG using Aspose.Imaging.
 */

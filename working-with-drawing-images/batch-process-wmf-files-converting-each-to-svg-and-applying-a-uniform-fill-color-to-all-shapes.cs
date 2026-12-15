// HOW-TO: Batch Convert Multiple WMF Files to SVG in C# (Aspose.Imaging for .NET)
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
            string inputFolder = "input";
            string outputFolder = "output";

            string[] wmfFiles = Directory.GetFiles(inputFolder, "*.wmf");
            foreach (string inputPath in wmfFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".svg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var svgOptions = new SvgOptions();
                    image.Save(outputPath, svgOptions);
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
 * 1. When you need to automatically convert a large collection of legacy WMF icons into scalable SVG graphics for a web application.
 * 2. When a build pipeline must transform WMF diagrams into SVG format to ensure resolution‑independent rendering on modern browsers.
 * 3. When you are migrating a desktop product’s assets and require a script that batch processes WMF files into SVG without manual intervention.
 * 4. When you want to generate SVG versions of WMF logos for use in responsive UI components while keeping the original files unchanged.
 * 5. When an integration test suite needs to verify that every WMF asset can be successfully loaded and saved as SVG using Aspose.Imaging in C#.
 */

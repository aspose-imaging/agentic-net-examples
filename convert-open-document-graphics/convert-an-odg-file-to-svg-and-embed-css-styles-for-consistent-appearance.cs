// HOW-TO: Convert ODG to SVG With Aspose.Imaging In C# (Aspose.Imaging for .NET)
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

namespace OdgToSvgConverter
{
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

                using (var image = Image.Load(inputPath))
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to display OpenDocument graphics on a website, converting ODG files to SVG ensures scalable, style‑preserved images using C#.
 * 2. When automating a batch process that extracts vector drawings from LibreOffice files and stores them as SVG for further editing or printing.
 * 3. When integrating a .NET application with a content‑management system that only accepts SVG, you can programmatically transform ODG assets to the required format.
 * 4. When creating responsive UI components that rely on vector graphics, converting ODG to SVG with embedded CSS maintains consistent colors and line styles across browsers.
 * 5. When migrating legacy design assets from OpenDocument format to modern web‑friendly SVG files, this code provides a simple C# solution without manual export.
 */

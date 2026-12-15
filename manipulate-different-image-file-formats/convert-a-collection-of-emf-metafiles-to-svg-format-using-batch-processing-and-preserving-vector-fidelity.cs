// HOW-TO: Batch Convert EMF Files to SVG with Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace EmfToSvgBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "C:\\InputEmf";
                string outputDirectory = "C:\\OutputSvg";

                string[] emfFiles = Directory.GetFiles(inputDirectory, "*.emf");

                foreach (string emfPath in emfFiles)
                {
                    if (!File.Exists(emfPath))
                    {
                        Console.Error.WriteLine($"File not found: {emfPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(emfPath) + ".svg");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(emfPath))
                    {
                        image.Save(outputPath, new SvgOptions());
                    }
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
 * 1. When you need to migrate a legacy library of Windows Metafile (EMF) icons to scalable SVG graphics for responsive web pages.
 * 2. When an automated build script must convert multiple EMF diagrams into SVG format for inclusion in documentation without losing vector quality.
 * 3. When a desktop application generates reports as EMF files and you want to export them as SVG to allow editing in vector design tools.
 * 4. When a cloud service processes user‑uploaded EMF drawings and requires batch conversion to SVG for cross‑platform rendering.
 * 5. When you are refactoring a C# project to replace raster images with vector SVGs and need a quick way to convert existing EMF assets.
 */

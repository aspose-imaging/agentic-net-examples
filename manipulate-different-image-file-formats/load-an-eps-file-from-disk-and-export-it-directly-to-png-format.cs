// HOW-TO: Convert EPS File to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

namespace EpsToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input/input.eps";
                string outputPath = "output/output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to display vector‑based EPS artwork on a web page that only supports raster PNG images.
 * 2. When an automated workflow must batch‑convert design assets from EPS to PNG for thumbnail generation.
 * 3. When a desktop application imports EPS logos and saves them as PNG to embed in reports.
 * 4. When a server‑side service receives EPS files from users and must store them as PNG for faster preview loading.
 * 5. When you want to preserve the visual fidelity of an EPS diagram while reducing file size by exporting it to PNG.
 */

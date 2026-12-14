// HOW-TO: Convert Multiple ODG Files to PNG Concurrently Using C# Parallel.ForEach (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = @"C:\OdgInput";
            string outputDirectory = @"C:\PngOutput";

            string[] inputFiles = Directory.GetFiles(inputDirectory, "*.odg", SearchOption.TopDirectoryOnly);

            Parallel.ForEach(inputFiles, inputPath =>
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new PngOptions();
                    image.Save(outputPath, options);
                }
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a batch of OpenDocument graphics (ODG) needs to be exported as PNG images for web publishing, and you want to speed up the conversion by processing files in parallel.
 * 2. When an automated build or CI pipeline must generate thumbnail PNGs from ODG source files across many folders without slowing down the overall build time.
 * 3. When a desktop application allows users to select a folder of ODG drawings and instantly creates high‑resolution PNG previews using all CPU cores.
 * 4. When a server‑side service receives multiple ODG uploads and must convert them to PNG format for storage or further image analysis while minimizing latency.
 * 5. When migrating legacy design assets stored as ODG into a PNG‑based asset library and you need to handle thousands of files efficiently with multithreaded conversion.
 */

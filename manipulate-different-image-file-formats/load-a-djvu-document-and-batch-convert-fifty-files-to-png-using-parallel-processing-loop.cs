// HOW-TO: Convert First 50 DjVu Files to PNG in Parallel with C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = @"C:\DjVuInput";
            string outputFolder = @"C:\PngOutput";

            var inputFiles = Directory.GetFiles(inputFolder, "*.djvu")
                                      .Take(50)
                                      .ToList();

            Parallel.ForEach(inputFiles, inputPath =>
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputFolder,
                    Path.GetFileNameWithoutExtension(inputPath) + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (DjvuImage image = (DjvuImage)Image.Load(inputPath))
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
 * 1. When you need to quickly generate PNG previews of a large set of DjVu documents for a web gallery.
 * 2. When an automated pipeline must batch‑process a limited number of DjVu files into PNGs to reduce storage size.
 * 3. When you want to speed up conversion by using multi‑core parallelism in a C# application.
 * 4. When you have to ensure each output PNG is saved in a specific folder with the same base filename as the source DjVu.
 * 5. When you must handle missing files gracefully while converting a batch of DjVu images to PNG format.
 */

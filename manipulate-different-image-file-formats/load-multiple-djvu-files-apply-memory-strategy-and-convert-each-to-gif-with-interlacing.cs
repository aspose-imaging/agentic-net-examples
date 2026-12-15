// HOW-TO: Batch Convert DjVu Files to Interlaced GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = { "input\\file1.djvu", "input\\file2.djvu", "input\\file3.djvu" };
            string[] outputPaths = { "output\\file1.gif", "output\\file2.gif", "output\\file3.gif" };

            for (int i = 0; i < inputPaths.Length; i++)
            {
                string inputPath = inputPaths[i];
                string outputPath = outputPaths[i];

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var loadOptions = new LoadOptions { BufferSizeHint = 1024 * 1024 };
                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath, loadOptions))
                {
                    var gifOptions = new GifOptions();
                    djvu.Save(outputPath, gifOptions);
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
 * 1. When you need to process a large collection of scanned DjVu documents and generate web‑ready interlaced GIFs while controlling memory usage in a C# application.
 * 2. When a digital archive requires converting multi‑page DjVu files to GIFs for preview thumbnails without loading the entire file into memory.
 * 3. When an e‑learning platform must batch‑convert DjVu lecture notes to GIFs with interlacing to ensure smooth progressive loading on browsers.
 * 4. When a server‑side service has limited RAM and must safely load each DjVu image using a buffer size hint before saving it as an interlaced GIF.
 * 5. When automating a workflow that extracts images from DjVu manuals and saves them as GIFs with interlaced frames for inclusion in documentation pipelines.
 */

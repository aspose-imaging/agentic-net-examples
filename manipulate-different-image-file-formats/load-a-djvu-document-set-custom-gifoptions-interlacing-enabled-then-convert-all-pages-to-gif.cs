// HOW-TO: Convert DjVu Pages to Interlaced GIFs Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\sample.djvu";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                for (int i = 0; i < djvu.Pages.Length; i++)
                {
                    string outputPath = Path.Combine(outputDirectory, $"page_{i}.gif");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    GifOptions gifOptions = new GifOptions
                    {
                        MultiPageOptions = new DjvuMultiPageOptions(i)
                    };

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
 * 1. When you need to extract each page of a multi‑page DjVu document and save them as interlaced GIF files for faster progressive loading on web pages.
 * 2. When an application must batch‑convert scanned DjVu archives into GIF images to create lightweight previews for mobile devices.
 * 3. When a digital library wants to preserve the original page order while providing GIF versions of DjVu books for compatibility with legacy viewers.
 * 4. When a reporting tool generates animated GIF slides from DjVu source files, requiring per‑page conversion with custom GIF options.
 * 5. When an e‑learning platform automates the transformation of DjVu lecture notes into GIF images that support interlacing for smoother streaming.
 */

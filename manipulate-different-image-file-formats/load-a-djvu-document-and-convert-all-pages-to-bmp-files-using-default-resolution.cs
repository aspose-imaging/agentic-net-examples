// HOW-TO: Convert DjVu Document Pages to BMP Images in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.djvu";
            string outputDir = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (DjvuImage image = (DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int pageCount = image.Pages.Length;
                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"page_{i + 1}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    image.Pages[i].Save(outputPath, new BmpOptions());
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
 * 1. When you need to extract each page of a multi‑page DjVu file as a separate BMP for legacy Windows applications.
 * 2. When you want to batch‑convert scanned DjVu archives into BMP format for further processing with image‑analysis tools that only accept BMP.
 * 3. When a document management system stores contracts as DjVu and you must generate BMP thumbnails for preview in a .NET web portal.
 * 4. When you are preparing DjVu technical manuals for printing on devices that only support BMP raster images.
 * 5. When you need to automate the migration of DjVu assets to BMP to maintain compatibility with older .NET libraries that lack DjVu support.
 */

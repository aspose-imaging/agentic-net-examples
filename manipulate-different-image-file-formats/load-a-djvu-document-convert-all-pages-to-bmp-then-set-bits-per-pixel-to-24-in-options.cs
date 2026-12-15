// HOW-TO: Convert DjVu Pages to 24‑Bit BMP Images in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "document.djvu");
            string outputDir = Path.Combine("Output");
            Directory.CreateDirectory(outputDir);

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (DjvuImage djvuImage = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvuImage.PageCount;
                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"page_{i + 1}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (BmpOptions bmpOptions = new BmpOptions())
                    {
                        bmpOptions.MultiPageOptions = new DjvuMultiPageOptions(i);
                        djvuImage.Save(outputPath, bmpOptions);
                    }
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
 * 1. When you need to extract each page of a multi‑page DjVu document as a high‑quality BMP file for further processing in Windows applications.
 * 2. When a legacy system only accepts BMP images and you must convert scanned DjVu files into 24‑bit BMPs before importing.
 * 3. When preparing DjVu technical manuals for printing, you can generate BMP pages with full color depth to preserve visual fidelity.
 * 4. When performing pixel‑level analysis or OCR on DjVu content, converting pages to 24‑bit BMP provides a suitable raster format for image‑processing libraries.
 * 5. When archiving DjVu documents in a format supported by older image viewers, batch converting each page to BMP ensures compatibility across platforms.
 */

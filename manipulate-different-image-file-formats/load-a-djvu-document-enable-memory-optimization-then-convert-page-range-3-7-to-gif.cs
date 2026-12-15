// HOW-TO: Convert DjVu Pages 3 To 7 To GIF With Memory Optimization In C# (Aspose.Imaging for .NET)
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
            string outputPath = "Output\\range3to7.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath, new LoadOptions { BufferSizeHint = 1024 * 1024 }))
            {
                GifOptions gifOptions = new GifOptions();
                gifOptions.MultiPageOptions = new DjvuMultiPageOptions(new IntRange(3, 7));
                djvu.Save(outputPath, gifOptions);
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
 * 1. When you need to extract a specific range of pages from a large DjVu document and generate a GIF while keeping memory usage low.
 * 2. When building a document conversion service that processes only selected pages of scanned DjVu files and outputs them as GIFs for mobile devices.
 * 3. When creating an automated pipeline that converts archival DjVu files into GIF thumbnails, limiting processing to pages 3‑7 to reduce runtime.
 * 4. When developing a desktop application that lets users preview a subset of a DjVu file as a GIF animation without loading the entire document into memory.
 * 5. When integrating Aspose.Imaging into a server‑side C# API that must serve specific DjVu page ranges as GIFs while handling large files efficiently.
 */

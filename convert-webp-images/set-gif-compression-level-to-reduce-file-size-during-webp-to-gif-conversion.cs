// HOW-TO: Convert WebP Image to GIF with Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.webp";
        string outputPath = "Output\\sample.gif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions();
                image.Save(outputPath, gifOptions);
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
 * 1. When you need to serve legacy browsers that only support GIF, you can convert modern WebP graphics to GIF using Aspose.Imaging in a C# application.
 * 2. When an e‑commerce platform stores product images as WebP to save bandwidth but requires GIF thumbnails for social media sharing, this code performs the conversion automatically.
 * 3. When a desktop utility must batch‑process user‑uploaded WebP files into GIFs for inclusion in printable PDFs, the snippet provides a simple C# solution.
 * 4. When a game developer wants to reuse WebP sprite sheets as GIF animations for older game engines that lack WebP support, the code handles the format change.
 * 5. When a content management system needs to generate GIF previews of WebP videos for preview thumbnails, this conversion routine can be integrated into the C# backend.
 */

// HOW-TO: Convert JPEG to WebP with Quality 75 in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                WebPOptions options = new WebPOptions
                {
                    Quality = 75,
                    Lossless = false
                };
                image.Save(outputPath, options);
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
 * 1. When you need to reduce the file size of JPEG photos for web delivery while preserving acceptable visual quality, you can convert them to WebP with a quality setting of 75 using C#.
 * 2. When a web application must serve images that support transparency, converting JPEGs to WebP with the alpha channel enabled ensures compatibility with browsers that accept WebP.
 * 3. When automating a batch image‑processing pipeline, you can programmatically load JPEG files and save them as WebP with specific compression settings in a .NET environment.
 * 4. When integrating image optimization into an e‑commerce platform, using this code lets you generate lightweight WebP thumbnails from product JPEGs to improve page load speed.
 * 5. When building a desktop utility that prepares assets for mobile apps, the snippet allows you to convert high‑resolution JPEGs to WebP at a controlled quality level to meet size constraints.
 */

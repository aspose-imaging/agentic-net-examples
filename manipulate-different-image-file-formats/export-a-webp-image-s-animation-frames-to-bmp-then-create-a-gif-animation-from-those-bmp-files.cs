// HOW-TO: Convert Animated WebP to GIF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputWebP = "input.webp";
            if (!File.Exists(inputWebP))
            {
                Console.Error.WriteLine($"File not found: {inputWebP}");
                return;
            }

            string outputGif = "output.gif";
            string outputDir = Path.GetDirectoryName(outputGif);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputWebP))
            {
                GifOptions gifOptions = new GifOptions();
                image.Save(outputGif, gifOptions);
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
 * 1. When you need to show an animated WebP image on browsers or tools that only support GIF, you can convert the WebP to a GIF animation using Aspose.Imaging in C#.
 * 2. When a web service receives user‑uploaded animated WebP files and must generate GIF thumbnails for email or social media sharing, this code performs the conversion automatically.
 * 3. When migrating a legacy game’s sprite sheets from animated WebP to GIF for compatibility with older game engines, the conversion routine simplifies the batch process.
 * 4. When building a C# desktop application that creates slide presentations, you can turn animated WebP assets into GIFs to embed them in PowerPoint or PDF files.
 * 5. When processing image assets on a server to reduce client‑side decoding overhead, converting WebP animations to GIFs ensures broader device support with minimal code.
 */

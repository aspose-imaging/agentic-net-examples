// HOW-TO: Convert PNG to GIF in C# with Automatic Disposal (Aspose.Imaging for .NET)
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

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.png";
                string outputPath = "output/output.gif";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, new GifOptions());
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate animated or static GIFs from user‑uploaded PNG files in a C# web application while ensuring the Image object is released promptly.
 * 2. When a desktop utility must batch‑convert a folder of PNG assets to GIF format and you want reliable memory cleanup using a using block.
 * 3. When an automated reporting tool creates GIF charts from PNG diagrams and you want to avoid file‑handle leaks in .NET.
 * 4. When a game development pipeline transforms PNG sprites into GIFs for legacy platforms and requires deterministic disposal of the image resource.
 * 5. When a server‑side image service processes PNG uploads and returns GIF thumbnails, using Aspose.Imaging to handle the conversion safely.
 */

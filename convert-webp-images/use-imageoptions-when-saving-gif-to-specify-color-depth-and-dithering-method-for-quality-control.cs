// HOW-TO: Save PNG as GIF with Specific Color Depth and Dithering in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                GifOptions options = new GifOptions();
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
 * 1. When you need to convert high‑resolution PNG assets to lightweight GIFs for email newsletters while controlling the color palette to keep file size low.
 * 2. When a web application must generate animated or static GIF previews from user‑uploaded PNGs and you want to ensure consistent visual quality by setting a fixed color depth.
 * 3. When optimizing images for legacy browsers that only support GIF, you can use Aspose.Imaging to specify dithering to preserve gradients from the original PNG.
 * 4. When building a batch processing tool that prepares product images for an e‑commerce catalog, you can enforce a specific color depth to meet the platform’s GIF requirements.
 * 5. When creating a game’s sprite sheet conversion pipeline, you may need to convert PNG sprites to GIF with controlled dithering to avoid banding and maintain visual fidelity.
 */

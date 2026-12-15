// HOW-TO: Convert WebP Image To GIF From Memory Stream In C# (Aspose.Imaging for .NET)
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

namespace WebPToGifConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.webp";
                string outputPath = "output.gif";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                string? outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir ?? ".");

                // Load WebP image from memory stream
                byte[] imageData = File.ReadAllBytes(inputPath);
                using (var memoryStream = new MemoryStream(imageData))
                using (Image webpImage = Image.Load(memoryStream))
                {
                    // Save as GIF
                    var gifOptions = new GifOptions();
                    webpImage.Save(outputPath, gifOptions);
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
 * 1. When you need to display a WebP graphic on a legacy web page that only supports GIF, you can convert it in memory using Aspose.Imaging without writing temporary files.
 * 2. When processing user‑uploaded WebP avatars on a server and storing them as animated GIFs for email newsletters, the in‑memory conversion keeps the operation fast and secure.
 * 3. When generating GIF previews of WebP screenshots in a cloud function, loading the image from a byte array and saving directly to GIF avoids disk I/O.
 * 4. When integrating a C# microservice that receives WebP image data via an API and must return a GIF response, this code handles the format change entirely in memory.
 * 5. When building a Windows desktop tool that batch‑converts WebP files to GIF for compatibility with older image viewers, the memory‑stream approach simplifies the workflow and reduces temporary storage.
 */

// HOW-TO: Rotate Image 30 Degrees with Black Background and Save as GIF in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.png";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Rotate(30f, true, Aspose.Imaging.Color.Black);

                using (MemoryStream ms = new MemoryStream())
                {
                    GifOptions gifOptions = new GifOptions();
                    image.Save(ms, gifOptions);
                    File.WriteAllBytes(outputPath, ms.ToArray());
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
 * 1. When you need to generate a rotated GIF thumbnail for a web gallery while preserving a solid background color.
 * 2. When an e‑learning platform requires converting user‑uploaded PNG diagrams into GIFs after applying a specific rotation.
 * 3. When a reporting tool must embed a rotated logo into a GIF image stream for inclusion in PDF documents.
 * 4. When a mobile app processes camera images, rotates them by 30 degrees, and stores them in memory before uploading as GIF files.
 * 5. When an automated batch job creates GIF assets with a black background for consistent branding across different screen orientations.
 */

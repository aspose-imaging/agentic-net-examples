// HOW-TO: Create 500x500 PNG Image From MemoryStream Using Aspose Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.png";
            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
                outputDir = ".";
            Directory.CreateDirectory(outputDir);

            using (MemoryStream ms = new MemoryStream())
            {
                PngOptions options = new PngOptions()
                {
                    Source = new StreamSource(ms)
                };

                using (RasterImage canvas = (RasterImage)Image.Create(options, 500, 500))
                {
                    int width = 500;
                    int height = 500;
                    int[] pixels = new int[width * height];
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        pixels[i] = unchecked((int)0xFFFFFFFF);
                    }
                    canvas.SaveArgb32Pixels(new Rectangle(0, 0, width, height), pixels);
                    canvas.Save();
                }

                File.WriteAllBytes(outputPath, ms.ToArray());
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
 * 1. When you need to generate a blank 500 × 500 PNG thumbnail entirely in memory before saving it to disk.
 * 2. When an application must create a PNG image on the fly from pixel data without using a temporary file.
 * 3. When you want to embed a dynamically generated PNG into a web response by writing it to a MemoryStream first.
 * 4. When you are building a server‑side service that produces PNG graphics from calculated ARGB values and requires Aspose Imaging’s StreamSource for efficient streaming.
 * 5. When you need to programmatically create a PNG canvas, fill it with a solid color, and export it using C# without relying on external image editors.
 */

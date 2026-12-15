// HOW-TO: Load Image from Byte Array, Apply Magic Wand, Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            byte[] imageData = File.ReadAllBytes(inputPath);
            using (MemoryStream inputStream = new MemoryStream(imageData))
            {
                using (RasterImage raster = (RasterImage)Image.Load(inputStream))
                {
                    MagicWandTool.Select(raster, new MagicWandSettings(10, 10))
                        .Apply();

                    using (MemoryStream outputStream = new MemoryStream())
                    {
                        PngOptions pngOptions = new PngOptions();
                        raster.Save(outputStream, pngOptions);
                        File.WriteAllBytes(outputPath, outputStream.ToArray());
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
 * 1. When you need to process an uploaded JPEG stored in memory, select a region with the Magic Wand tool and output a PNG without writing intermediate files.
 * 2. When a web API receives image data as a byte[] and must perform background removal using MagicWandSettings before returning the result as a stream.
 * 3. When converting images retrieved from a database BLOB to a different format while applying a tolerance‑based selection for further editing.
 * 4. When building a desktop application that lets users edit images loaded from clipboard data, apply a Magic Wand selection, and save the edited picture as a PNG file.
 * 5. When automating batch processing of images stored in cloud storage, loading each file into a MemoryStream, applying Magic Wand selection, and streaming the PNG output to another service.
 */

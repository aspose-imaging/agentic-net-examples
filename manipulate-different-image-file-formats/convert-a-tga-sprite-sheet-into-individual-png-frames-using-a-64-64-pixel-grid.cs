// HOW-TO: Extract 64x64 PNG Frames from a TGA Sprite Sheet in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sprite.tga";
            string outputDirectory = "Frames";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (RasterImage sheet = (RasterImage)Image.Load(inputPath))
            {
                if (!sheet.IsCached)
                    sheet.CacheData();

                int tileWidth = 64;
                int tileHeight = 64;
                int cols = sheet.Width / tileWidth;
                int rows = sheet.Height / tileHeight;
                int frameIndex = 0;

                for (int y = 0; y < rows; y++)
                {
                    for (int x = 0; x < cols; x++)
                    {
                        string outputPath = Path.Combine(outputDirectory, $"frame_{frameIndex:D4}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        FileCreateSource source = new FileCreateSource(outputPath, false);
                        PngOptions pngOptions = new PngOptions() { Source = source };

                        using (RasterImage frame = (RasterImage)Image.Create(pngOptions, tileWidth, tileHeight))
                        {
                            Rectangle srcRect = new Rectangle(x * tileWidth, y * tileHeight, tileWidth, tileHeight);
                            int[] pixels = sheet.LoadArgb32Pixels(srcRect);
                            frame.SaveArgb32Pixels(new Rectangle(0, 0, tileWidth, tileHeight), pixels);
                            frame.Save();
                        }

                        frameIndex++;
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
 * 1. When you need to split a game’s TGA sprite sheet into separate PNG images for each animation frame.
 * 2. When you want to generate individual PNG assets from a large TGA texture to use in UI or web applications.
 * 3. When you are preparing frame‑by‑frame animation sequences for a mobile game and require 64×64 PNG tiles.
 * 4. When you must batch‑process legacy TGA sprite sheets into modern PNG files for compatibility with Unity or other engines.
 * 5. When you need to programmatically extract and save tiled graphics from a TGA file for automated testing or asset pipelines.
 */

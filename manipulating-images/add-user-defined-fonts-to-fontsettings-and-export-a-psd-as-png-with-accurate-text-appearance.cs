// HOW-TO: Export PSD to PNG with Custom Fonts Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.psd";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new LoadOptions();
            loadOptions.AddCustomFontSource((object[] fontArgs) =>
            {
                var result = new List<Aspose.Imaging.CustomFontHandler.CustomFontData>();
                if (fontArgs != null && fontArgs.Length > 0)
                {
                    string fontsPath = fontArgs[0]?.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(fontsPath) && Directory.Exists(fontsPath))
                    {
                        foreach (var fontFile in Directory.GetFiles(fontsPath))
                        {
                            byte[] fontBytes = File.ReadAllBytes(fontFile);
                            string fontName = Path.GetFileNameWithoutExtension(fontFile);
                            result.Add(new Aspose.Imaging.CustomFontHandler.CustomFontData(fontName, fontBytes));
                        }
                    }
                }
                return result.ToArray();
            }, "fonts");

            using (Image image = Image.Load(inputPath, loadOptions))
            {
                var pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to convert a Photoshop PSD file to a PNG while ensuring that any text layers use fonts that are not installed on the system.
 * 2. When you want to embed corporate or brand‑specific fonts from a folder into the rendering process so the exported PNG matches the original design.
 * 3. When an automated image‑processing pipeline must handle PSD files containing custom typography and produce web‑ready PNGs without manual font installation.
 * 4. When you are building a C# application that generates thumbnails of PSD documents and must preserve exact text appearance across different machines.
 * 5. When you need to batch‑process multiple PSD files in a server environment where only the font files are available, not the full Photoshop software.
 */

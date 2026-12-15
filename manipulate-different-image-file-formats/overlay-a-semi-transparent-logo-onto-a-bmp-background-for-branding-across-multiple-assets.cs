// HOW-TO: Overlay Semi Transparent PNG Logo onto BMP Images in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string logoPath = "logo.png";
            if (!File.Exists(logoPath))
            {
                Console.Error.WriteLine($"File not found: {logoPath}");
                return;
            }

            using (Aspose.Imaging.RasterImage logo = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(logoPath))
            {
                var backgroundPaths = new List<string> { "bg1.bmp", "bg2.bmp" };
                foreach (string bgPath in backgroundPaths)
                {
                    if (!File.Exists(bgPath))
                    {
                        Console.Error.WriteLine($"File not found: {bgPath}");
                        continue;
                    }

                    using (Aspose.Imaging.RasterImage background = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(bgPath))
                    {
                        background.Blend(new Aspose.Imaging.Point(0, 0), logo, 127);

                        string outputPath = Path.Combine("output", Path.GetFileNameWithoutExtension(bgPath) + "_branded.bmp");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        BmpOptions options = new BmpOptions() { Source = new FileCreateSource(outputPath, false) };
                        background.Save(outputPath, options);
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
 * 1. When you need to brand a series of BMP product photos by adding a semi‑transparent PNG logo as a watermark in a batch process using C#.
 * 2. When you want to programmatically place a company logo on legacy BMP assets without altering their original dimensions, preserving image quality.
 * 3. When you must generate branded BMP files for printing pipelines, ensuring the logo appears with consistent opacity across all files.
 * 4. When you are automating the creation of marketing assets and need to overlay a transparent PNG onto multiple background images stored as BMP.
 * 5. When you require a simple C# solution to blend a PNG logo onto BMP backgrounds and save the results with Aspose.Imaging’s BmpOptions.
 */

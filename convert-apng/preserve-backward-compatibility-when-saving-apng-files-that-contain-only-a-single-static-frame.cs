// HOW-TO: Create APNG With Single Static Frame From PNG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.png");
            string outputPath = Path.Combine("Output", "result.apng");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage source = (RasterImage)Image.Load(inputPath))
            {
                ApngOptions options = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 1000,
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (Aspose.Imaging.FileFormats.Apng.ApngImage apng = (Aspose.Imaging.FileFormats.Apng.ApngImage)Image.Create(options, source.Width, source.Height))
                {
                    apng.RemoveAllFrames();
                    apng.AddFrame(source);
                    apng.Save();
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
 * 1. When you need to generate an animated PNG file that contains only a single static image to maintain compatibility with older PNG viewers while using Aspose.Imaging in C#.
 * 2. When a web application must serve a PNG image as an APNG to satisfy APIs that expect the APNG format, even though the content is not animated.
 * 3. When you want to replace a legacy PNG asset with an APNG version without breaking software that only reads the first frame of an animated PNG.
 * 4. When converting batch PNG assets to APNG for a game engine that requires the APNG container but the assets are still static frames.
 * 5. When creating a placeholder APNG file for testing image pipelines that handle animated PNGs, ensuring the file has a valid frame structure.
 */

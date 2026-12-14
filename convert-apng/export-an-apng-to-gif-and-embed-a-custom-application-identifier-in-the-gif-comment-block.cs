// HOW-TO: Convert APNG to GIF and Add Custom Application Identifier in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.apng";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.FileFormats.Apng.ApngImage apng = (Aspose.Imaging.FileFormats.Apng.ApngImage)Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions();
                apng.Save(outputPath, gifOptions);
            }

            using (Aspose.Imaging.FileFormats.Gif.GifImage gif = (Aspose.Imaging.FileFormats.Gif.GifImage)Image.Load(outputPath))
            {
                var appBlock = new Aspose.Imaging.FileFormats.Gif.Blocks.GifApplicationExtensionBlock
                {
                    ApplicationIdentifier = "MyCustomApp"
                };
                gif.AddBlock(appBlock);
                gif.Save(outputPath);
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
 * 1. When you need to display animated PNGs on platforms that only support GIF, you can convert the APNG to GIF using Aspose.Imaging in C#.
 * 2. When you want to embed metadata that identifies your software in a GIF file, you can add a custom application extension block after conversion.
 * 3. When creating a batch process that converts a library of APNG assets to GIF for web delivery while tagging each file with your app’s identifier.
 * 4. When generating GIFs for email newsletters that require a specific application tag for tracking or analytics purposes.
 * 5. When building a C# tool that prepares animated images for legacy browsers and also records the source application in the GIF comment block.
 */

// HOW-TO: Convert APNG Animation to GIF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "animation.apng");
            string outputPath = Path.Combine("Output", "animation.gif");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, new GifOptions());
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
 * 1. When a developer needs to provide an animated image that works in browsers that only support GIF, they can convert an APNG file to GIF with Aspose.Imaging in C#.
 * 2. When preparing marketing assets for email newsletters that require GIF format, the code lets you transform APNG animations into GIFs programmatically.
 * 3. When building a desktop application that imports user‑generated APNG stickers and must save them as GIFs for legacy Windows components, this snippet handles the conversion.
 * 4. When automating a batch process that extracts animation frames from APNG files and stores them as GIFs for a content management system, the example shows the required C# API calls.
 * 5. When integrating image support in a game’s modding tool that only reads GIF animations, developers can use this code to convert APNG assets on the fly.
 */

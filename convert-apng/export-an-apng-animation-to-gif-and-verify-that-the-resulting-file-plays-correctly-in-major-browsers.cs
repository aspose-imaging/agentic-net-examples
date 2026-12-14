// HOW-TO: Convert APNG Animation to GIF in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\animation.apng";
            string outputPath = "Output\\animation.gif";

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
 * 1. When you need to display an animated PNG on browsers that only support GIF, you can convert the APNG to GIF using C# and Aspose.Imaging.
 * 2. When preparing assets for email newsletters that require GIF format, you can transform APNG animations into GIFs programmatically.
 * 3. When creating a fallback for mobile apps that cannot render APNG, you can generate a GIF version of the animation with this code.
 * 4. When automating a batch process to migrate legacy APNG files to a universally supported GIF format for a content management system.
 * 5. When testing cross‑browser compatibility, you can convert an APNG to GIF and verify that the resulting file plays correctly in major browsers.
 */

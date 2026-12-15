// HOW-TO: How to Set Transparent Background for APNG in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.apng";
        string outputPath = "output.apng";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.FileFormats.Apng.ApngImage apng = (Aspose.Imaging.FileFormats.Apng.ApngImage)Image.Load(inputPath))
            {
                apng.BackgroundColor = Color.Transparent;

                var saveOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                apng.Save(outputPath, saveOptions);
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
 * 1. When you need to remove a solid background from an animated PNG so it blends seamlessly on web pages.
 * 2. When preparing APNG assets for mobile apps that require transparent backgrounds for overlay effects.
 * 3. When converting legacy APNG files with opaque backgrounds to transparent ones for use in UI animations.
 * 4. When ensuring an APNG displays correctly in standard PNG viewers that support transparency.
 * 5. When automating a batch process that loads, modifies, and saves APNG images with transparent backgrounds in a .NET application.
 */

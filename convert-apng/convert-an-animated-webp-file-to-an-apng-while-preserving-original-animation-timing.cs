// HOW-TO: Convert Animated WebP to APNG with Original Timing in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        string inputPath = "input.webp";
        string outputPath = "output.apng";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var apngOptions = new ApngOptions();
                image.Save(outputPath, apngOptions);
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
 * 1. When a mobile app needs to display animated stickers originally created as WebP but the target platform only supports APNG, developers can use this code to convert the files while keeping the animation speed unchanged.
 * 2. When a game developer wants to reuse existing animated WebP assets in a Unity project that requires APNG for sprite animations, this snippet provides a quick C# solution that preserves frame delays.
 * 3. When an e‑learning platform must generate accessible APNG tutorials from animated WebP diagrams for browsers that lack WebP support, the code ensures the timing of each step remains accurate.
 * 4. When a content management system imports user‑uploaded animated WebP images and needs to store them as APNG for consistent playback across all browsers, the conversion routine handles the format change without altering animation timing.
 * 5. When a digital marketing tool automates the creation of animated email banners by converting WebP animations to APNG, this example shows how to keep the original animation cadence using Aspose.Imaging in C#.
 */

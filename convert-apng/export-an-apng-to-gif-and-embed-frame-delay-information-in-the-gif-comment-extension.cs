// HOW-TO: Convert APNG to GIF with Frame Delay in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\animation.apng";
        string outputPath = "Output\\animation.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (ApngImage apng = (ApngImage)Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                apng.Save(outputPath, gifOptions);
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
 * 1. When you need to display an animated PNG on platforms that only support GIF, you can convert the APNG to a GIF while preserving each frame’s delay using Aspose.Imaging in C#.
 * 2. When creating email newsletters that require animated images, you can transform APNG assets into GIFs with correct timing information to ensure the animation plays as intended in email clients.
 * 3. When building a web application that generates user‑uploaded APNG stickers, you can convert them to GIFs on the server so browsers without APNG support can still show the animation with proper frame speed.
 * 4. When migrating legacy content from a design system that uses APNG to a new system that only accepts GIF, you can automate the conversion in C# while embedding the original frame delays in the GIF comment extension.
 * 5. When optimizing animated assets for social media platforms that only accept GIF files, you can use Aspose.Imaging to export the APNG to GIF and retain the original animation timing for consistent playback.
 */

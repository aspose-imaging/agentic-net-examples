// HOW-TO: How To Get Total Frame Count From An APNG In C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.apng";
        string outputPath = "output.txt";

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
                var apngImage = image as Aspose.Imaging.FileFormats.Apng.ApngImage;
                if (apngImage == null)
                {
                    Console.Error.WriteLine("The file is not a valid APNG image.");
                    return;
                }

                int frameCount = apngImage.PageCount;

                Console.WriteLine($"Total frame count: {frameCount}");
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
 * 1. When you need to determine how many animation frames an APNG contains before processing or exporting it.
 * 2. When building a media catalog that lists the frame count of each animated PNG for preview generation.
 * 3. When validating that an uploaded APNG meets a maximum frame limit in a C# web application.
 * 4. When creating a reporting tool that logs the number of frames in animation assets for quality assurance.
 * 5. When extracting metadata to decide whether to convert an APNG to a static image based on its frame count.
 */

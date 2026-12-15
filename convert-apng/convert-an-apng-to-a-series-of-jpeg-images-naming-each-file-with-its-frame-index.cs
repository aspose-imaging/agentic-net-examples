// HOW-TO: Extract Frames from APNG and Save as JPEG Images in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Apng;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.apng";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            using (ApngImage apng = (ApngImage)Image.Load(inputPath))
            {
                int frameCount = apng.PageCount;
                for (int i = 0; i < frameCount; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"frame_{i}.jpg");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    using (Image frame = apng.Pages[i])
                    {
                        frame.Save(outputPath, new JpegOptions());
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
 * 1. When you need to break an animated PNG into individual JPEG frames for use in a web gallery that only supports static images.
 * 2. When you want to generate thumbnail previews of each frame in an APNG for a video editing tool built with C#.
 * 3. When a game developer must convert APNG sprite animations into separate JPEG assets for a legacy engine that cannot read APNG.
 * 4. When an e‑learning platform requires each animation step saved as a high‑quality JPEG to embed in PowerPoint slides.
 * 5. When a batch‑processing service must archive every frame of an APNG as JPEG files with indexed filenames for easy retrieval.
 */

// HOW-TO: Extract APNG Frames to BMP Images Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (ApngImage apng = (ApngImage)Image.Load(inputPath))
            {
                int frameCount = apng.PageCount;
                for (int i = 0; i < frameCount; i++)
                {
                    var frame = apng.Pages[i];
                    string outputPath = Path.Combine(outputDirectory, $"frame_{i}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    using (BmpOptions bmpOptions = new BmpOptions())
                    {
                        frame.Save(outputPath, bmpOptions);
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
 * 1. When a developer needs to break an animated PNG into individual BMP files for a legacy system that only supports static BMP images.
 * 2. When migrating game assets stored as APNG animations to a Windows application that requires BMP sprites for rendering.
 * 3. When generating frame‑by‑frame documentation of an APNG animation by saving each frame as a high‑compatibility BMP file.
 * 4. When processing APNG files on a server that must output BMP thumbnails for each animation frame to be used in older reporting tools.
 * 5. When converting APNG animations into BMP sequences for batch printing on printers that only accept BMP format.
 */

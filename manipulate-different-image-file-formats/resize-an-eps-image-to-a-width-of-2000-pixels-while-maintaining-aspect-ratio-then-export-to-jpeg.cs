// HOW-TO: Resize EPS to 2000px Width and Convert to JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = 2000;
                int newHeight = (int)Math.Round((double)image.Height * newWidth / image.Width);
                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);
                var jpegOptions = new JpegOptions();
                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate web‑ready thumbnails from high‑resolution EPS artwork by scaling them to a fixed width while preserving the original aspect ratio.
 * 2. When a printing workflow requires converting vector EPS files to compressed JPEG images for preview in a browser or email.
 * 3. When an automated batch process must downsize large EPS logos to a 2000‑pixel width before uploading to a content‑management system.
 * 4. When a desktop application needs to display EPS diagrams on screens with limited resolution by resizing and converting them to JPEG on the fly.
 * 5. When you want to integrate Aspose.Imaging in a C# service that transforms EPS files into JPEGs with consistent dimensions for downstream image analysis.
 */

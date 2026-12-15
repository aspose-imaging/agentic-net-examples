// HOW-TO: Resize JPEG to Maximum Width 1200 Pixels While Preserving Aspect Ratio in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main()
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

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
                int originalWidth = image.Width;
                int originalHeight = image.Height;

                if (originalWidth <= 1200)
                {
                    image.Save(outputPath);
                    return;
                }

                double aspectRatio = (double)originalHeight / originalWidth;
                int newWidth = 1200;
                int newHeight = (int)Math.Round(newWidth * aspectRatio);

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);
                image.Save(outputPath);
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
 * 1. When you need to generate web‑optimized JPEG thumbnails that never exceed 1200 px wide.
 * 2. When preparing product photos for an e‑commerce site to ensure consistent display across devices.
 * 3. When reducing the file size of high‑resolution camera images before uploading to a cloud storage service.
 * 4. When creating a batch process that automatically scales user‑uploaded JPEGs to fit a responsive layout.
 * 5. When converting large scanned JPEG documents to a manageable width for faster PDF generation.
 */

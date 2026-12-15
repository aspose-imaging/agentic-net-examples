// HOW-TO: Convert BMP to WebP with Quality 80 and Verify Size Reduction in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.bmp";
            string outputPath = "output.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var options = new WebPOptions
                {
                    Quality = 80
                };
                image.Save(outputPath, options);
            }

            long originalSize = new FileInfo(inputPath).Length;
            long newSize = new FileInfo(outputPath).Length;

            if (newSize < originalSize)
            {
                Console.WriteLine($"Success: WebP file size reduced from {originalSize} to {newSize} bytes.");
            }
            else
            {
                Console.WriteLine($"Warning: WebP file size ({newSize} bytes) is not smaller than original ({originalSize} bytes).");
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
 * 1. When you need to shrink large BMP assets for faster web page loading by converting them to WebP with a specific quality setting.
 * 2. When you want to automate batch processing of legacy BMP files into modern WebP format while ensuring the new files are smaller.
 * 3. When you must compare original and compressed file sizes to confirm that WebP conversion actually reduces storage usage.
 * 4. When integrating image optimization into a C# backend service that serves thumbnails, and you require a quality‑controlled WebP output.
 * 5. When preparing images for mobile apps where bandwidth is limited, and you need to programmatically convert BMPs to WebP and validate the size benefit.
 */

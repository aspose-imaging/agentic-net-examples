// HOW-TO: Set JPEG Compression to Baseline Mode in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                JpegOptions options = new JpegOptions();
                options.CompressionType = JpegCompressionMode.Baseline;
                image.Save(outputPath, options);
            }

            Console.WriteLine($"Image saved with Baseline compression to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to ensure a JPEG file can be opened by legacy browsers or older photo viewers, you can re‑save it with Baseline compression using Aspose.Imaging in C#.
 * 2. When an automated image pipeline must standardize all JPEGs to a universally supported compression type before uploading to a content delivery network, this code provides the conversion.
 * 3. When a desktop application generates thumbnails and must guarantee that the resulting JPEGs display correctly on devices that only support Baseline JPEG, you can apply the Baseline mode during save.
 * 4. When migrating a large collection of photos from various sources and you want to avoid compatibility warnings in email clients that reject progressive JPEGs, you can rewrite them with Baseline compression via C#.
 * 5. When performing batch processing to reduce file size while keeping maximum compatibility with older image editors, setting the JpegCompressionMode to Baseline ensures the saved images meet that requirement.
 */

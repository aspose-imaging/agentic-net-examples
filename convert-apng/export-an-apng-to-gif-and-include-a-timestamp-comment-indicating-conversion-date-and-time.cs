// HOW-TO: Convert APNG to GIF with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "Input\\sample.apng";
            string outputPath = "Output\\sample_converted.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions();
                image.Save(outputPath, gifOptions);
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
 * 1. When you need to serve animated images on browsers that only support GIF, you can convert APNG files to GIF using Aspose.Imaging in C#.
 * 2. When an e‑learning platform stores lessons as APNG but the mobile app requires GIF for compatibility, this code automates the conversion.
 * 3. When generating email newsletters that embed animated graphics, converting APNG to GIF ensures the animation displays correctly in most email clients.
 * 4. When a game developer wants to reuse existing APNG assets in a legacy engine that only reads GIF frames, the snippet provides a quick C# conversion.
 * 5. When a content‑management system needs to archive user‑uploaded APNGs as smaller GIF files for faster loading, this approach handles the batch conversion.
 */

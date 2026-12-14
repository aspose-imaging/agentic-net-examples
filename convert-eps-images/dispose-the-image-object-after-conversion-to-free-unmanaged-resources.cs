// HOW-TO: Convert PNG to JPEG in C# with Aspose.Imaging and Dispose (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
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
            string inputPath = "input/input.png";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new JpegOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to convert user‑uploaded PNG images to JPEG for faster web page loading while ensuring the Image object is properly disposed.
 * 2. When a desktop application must batch‑process PNG files into JPEG format and release unmanaged memory after each conversion.
 * 3. When an automated service generates thumbnails by saving PNG source images as JPEG to reduce file size and avoid memory leaks.
 * 4. When integrating Aspose.Imaging into a C# API that receives PNG data and returns JPEG output, requiring explicit disposal of the Image resource.
 * 5. When migrating legacy PNG assets to JPEG for compatibility with older systems and you want to guarantee resource cleanup in .NET.
 */

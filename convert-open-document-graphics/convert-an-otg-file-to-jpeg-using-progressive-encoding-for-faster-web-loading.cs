// HOW-TO: Convert OTG to Progressive JPEG for Faster Web Loading in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "Input", "input.otg");
            string outputPath = Path.Combine(baseDir, "Output", "output.jpg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.CompressionType = JpegCompressionMode.Progressive;
                    image.Save(outputPath, jpegOptions);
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
 * 1. When you need to display high‑resolution OTG graphics on a website and want the images to load progressively for a better user experience.
 * 2. When migrating legacy OTG assets to JPEG format to reduce file size while preserving quality for mobile browsers.
 * 3. When automating a batch process that converts design files (OTG) into web‑ready progressive JPEGs using C# and Aspose.Imaging.
 * 4. When integrating an image‑conversion service into a CMS that must serve JPEGs with progressive encoding to improve perceived loading speed.
 * 5. When building a .NET application that prepares product catalog images by converting OTG files to progressive JPEGs for faster e‑commerce page rendering.
 */

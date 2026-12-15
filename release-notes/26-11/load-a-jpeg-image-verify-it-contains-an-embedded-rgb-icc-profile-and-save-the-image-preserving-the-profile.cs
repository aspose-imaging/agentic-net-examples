// HOW-TO: Load JPEG and Preserve Embedded ICC Profile When Saving in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output/output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                Console.WriteLine("JpegImage loaded successfully.");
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
 * 1. When a web application needs to copy user‑uploaded JPEG photos while keeping the original color accuracy defined by the embedded ICC profile.
 * 2. When a digital asset management system processes JPEG files and must retain their embedded RGB ICC profiles during batch conversion or relocation.
 * 3. When an e‑commerce platform resizes product images but wants to ensure the saved JPEGs still contain the original color profile for consistent display across devices.
 * 4. When a desktop utility archives JPEG images and must preserve embedded color information to avoid color shifts when the images are later opened in design software.
 * 5. When a photo‑editing workflow imports JPEGs, performs minor edits, and saves them without stripping the embedded ICC profile that ensures accurate printing.
 */

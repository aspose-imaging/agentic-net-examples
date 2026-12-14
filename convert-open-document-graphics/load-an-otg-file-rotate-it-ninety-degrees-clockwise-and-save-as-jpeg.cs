// HOW-TO: Rotate OTG Image 90 Degrees Clockwise and Save as JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        string inputPath = "input.otg";
        string outputPath = "output/output.jpg";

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
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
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
 * 1. When you need to display an OTG vector graphic in a web gallery that only supports JPEG, you can rotate it to the correct orientation and convert it to JPEG using C#.
 * 2. When a printing workflow requires all images to be portrait and in JPEG format, you can programmatically rotate OTG files 90° clockwise before saving them.
 * 3. When integrating legacy OTG assets into a mobile app that expects JPEG thumbnails, you can use Aspose.Imaging to rotate and convert each file in C#.
 * 4. When automating a document conversion pipeline that receives OTG diagrams and must store them as JPEGs with a standardized orientation, this code handles the transformation.
 * 5. When preparing OTG drawings for email attachment where JPEG is the only supported format and the image must be rotated to match the original layout, the snippet provides a quick solution.
 */

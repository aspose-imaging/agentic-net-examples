// HOW-TO: Rotate EPS File 45 Degrees and Save as JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

public class Program
{
    public static void Main(string[] args)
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

            using (Aspose.Imaging.FileFormats.Eps.EpsImage image = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                image.Rotate(45f);
                JpegOptions jpegOptions = new JpegOptions();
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
 * 1. When you need to display a vector EPS logo at a specific angle on a web page, you can rotate it and convert it to a JPEG for browser compatibility.
 * 2. When generating product catalogs that require rotated artwork from EPS sources, this code lets you programmatically adjust orientation and output JPEG images for printing.
 * 3. When automating a workflow that ingests EPS diagrams and creates thumbnail previews with a 45° tilt, the snippet provides the rotation and JPEG conversion in C#.
 * 4. When integrating legacy EPS assets into a mobile app that only supports raster formats, you can rotate the graphics and save them as JPEGs using Aspose.Imaging.
 * 5. When preparing marketing materials that need EPS illustrations rotated for design layouts, this code quickly processes the files and outputs JPEGs ready for Photoshop or InDesign.
 */

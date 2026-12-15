// HOW-TO: Convert TIFF to PNG and Get Byte Array in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.tiff";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            byte[] pngBytes = ConvertTiffToPngBytes(inputPath);
            File.WriteAllBytes(outputPath, pngBytes);
            Console.WriteLine($"Converted image size: {pngBytes.Length} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static byte[] ConvertTiffToPngBytes(string inputPath)
    {
        using (Image image = Image.Load(inputPath))
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PngOptions options = new PngOptions();
                image.Save(ms, options);
                return ms.ToArray();
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to read a multi‑page TIFF from disk, convert each page to PNG and send the image data over a web API without writing temporary files.
 * 2. When an ASP.NET application must store uploaded TIFF images as compressed PNG blobs in a database, you can use this code to obtain the PNG byte array for insertion.
 * 3. When a background service processes scanned documents and needs the PNG representation as a byte array to embed in an email attachment.
 * 4. When you want to generate thumbnails from TIFF files in memory for a UI preview, converting to PNG bytes avoids extra I/O.
 * 5. When integrating with a third‑party library that accepts PNG byte streams, this approach lets you convert the source TIFF on the fly using Aspose.Imaging.
 */

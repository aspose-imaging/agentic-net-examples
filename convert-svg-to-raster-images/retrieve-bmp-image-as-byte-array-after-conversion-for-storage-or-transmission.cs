// HOW-TO: Convert BMP to PNG and Get Byte Array in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace ImageConversionApp
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.bmp";
            string outputPath = "output\\converted.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            try
            {
                using (Image image = Image.Load(inputPath))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        var pngOptions = new PngOptions();
                        image.Save(memoryStream, pngOptions);
                        byte[] pngBytes = memoryStream.ToArray();

                        File.WriteAllBytes(outputPath, pngBytes);
                        Console.WriteLine($"Conversion successful. Byte array length: {pngBytes.Length}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert a BMP file to a PNG format and store the resulting image as a byte array for saving in a database or sending over a network.
 * 2. When an ASP.NET web API must accept BMP uploads, transform them to PNG, and return the image data as a byte array to the client.
 * 3. When a background service processes scanned BMP documents, compresses them to PNG, and writes the byte array to a cloud storage blob.
 * 4. When you want to embed a PNG image in a JSON payload by converting a local BMP file to a byte array without creating intermediate files.
 * 5. When a desktop application needs to display a PNG preview of a BMP image while also keeping the raw byte array for later manipulation or caching.
 */

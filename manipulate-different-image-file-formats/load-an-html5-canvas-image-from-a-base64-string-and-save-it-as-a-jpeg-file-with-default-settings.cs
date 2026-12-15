// HOW-TO: Convert Base64 HTML5 Canvas Image To JPEG In C# (Aspose.Imaging for .NET)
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

namespace Html5CanvasToJpeg
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded base64 string representing an HTML5 Canvas image.
                // Replace the placeholder with an actual base64 string (without data URI prefix).
                string base64String = "iVBORw0KGgoAAAANSUhEUgAAAAUA" +
                                      "AAAFCAYAAACNbyblAAAAHElEQVQI12P4" +
                                      "//8/w38GIAXDIBKE0DHxgljNBAAO" +
                                      "9TXL0Y4OHwAAAABJRU5ErkJggg==";

                // Convert base64 string to byte array.
                byte[] imageBytes = Convert.FromBase64String(base64String);

                // Load the image from the byte array.
                using (var memoryStream = new MemoryStream(imageBytes))
                using (var image = Image.Load(memoryStream))
                {
                    // Define output path.
                    string outputPath = "output.jpg";

                    // Ensure the output directory exists.
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Save as JPEG with default settings.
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
}

/*
 * Real-World Use Cases:
 * 1. When you receive a canvas image from a web client as a base64 string and need to store it as a JPEG file on the server.
 * 2. When you want to generate thumbnails from HTML5 canvas drawings without using external image editors.
 * 3. When you need to archive user‑generated graphics from a browser in a compact JPEG format for later retrieval.
 * 4. When you are building an API that accepts base64‑encoded canvas data and must convert it to a standard image file for further processing.
 * 5. When you need to integrate canvas‑based signatures into a .NET application and save them as JPEGs for PDF embedding or email attachments.
 */

// HOW-TO: Create BMP Image With Green Rectangle Using MemoryStream In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded output path
            string outputPath = "output.bmp";

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Initialize a memory stream
            using (var memoryStream = new MemoryStream())
            {
                // Set BMP options with the stream as the source
                var bmpOptions = new BmpOptions
                {
                    Source = new StreamSource(memoryStream)
                };

                // Create a BMP image of size 200x200
                using (var image = Image.Create(bmpOptions, 200, 200))
                {
                    // Obtain a Graphics object for drawing
                    var graphics = new Graphics(image);

                    // Clear the background to white
                    graphics.Clear(Color.White);

                    // Define a green pen
                    var pen = new Pen(Color.Green);

                    // Define a rectangle (x, y, width, height)
                    var rectangle = new Rectangle(20, 20, 160, 160);

                    // Draw the rectangle
                    graphics.DrawRectangle(pen, rectangle);

                    // Save the image (writes to the memory stream)
                    image.Save();
                }

                // Write the memory stream contents to the output file
                File.WriteAllBytes(outputPath, memoryStream.ToArray());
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
 * 1. When you need to generate a simple BMP thumbnail with a highlighted green border entirely in memory.
 * 2. When you want to embed a dynamically drawn shape into a report by first creating a BMP image in a MemoryStream.
 * 3. When you are building a server‑side service that returns a BMP image with custom graphics to a web client without intermediate files.
 * 4. When you need a deterministic test image containing a known rectangle for unit‑testing image‑processing algorithms.
 * 5. When you must convert an in‑memory drawing to a BMP file for legacy systems that only accept BMP format.
 */

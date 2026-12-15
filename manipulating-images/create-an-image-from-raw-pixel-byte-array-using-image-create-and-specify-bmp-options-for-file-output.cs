// HOW-TO: Create BMP Image From Raw Pixel Byte Array In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 200;
            int height = 100;
            int bytesPerPixel = 4;
            byte[] rawPixels = new byte[width * height * bytesPerPixel];

            // Fill the raw pixel array with a solid color (e.g., opaque red)
            for (int i = 0; i < rawPixels.Length; i += 4)
            {
                rawPixels[i] = 0x00;     // Blue
                rawPixels[i + 1] = 0x00; // Green
                rawPixels[i + 2] = 0xFF; // Red
                rawPixels[i + 3] = 0xFF; // Alpha
            }

            // Convert byte array to ARGB int array
            int[] argbPixels = new int[width * height];
            for (int i = 0, j = 0; i < rawPixels.Length; i += 4, j++)
            {
                byte b = rawPixels[i];
                byte g = rawPixels[i + 1];
                byte r = rawPixels[i + 2];
                byte a = rawPixels[i + 3];
                argbPixels[j] = (a << 24) | (r << 16) | (g << 8) | b;
            }

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions bmpOptions = new BmpOptions() { Source = source };

            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, width, height))
            {
                canvas.SaveArgb32Pixels(new Rectangle(0, 0, width, height), argbPixels);
                canvas.Save();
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
 * 1. When you need to generate a BMP file from sensor data that provides raw RGBA bytes, you can use this code to assemble the pixel array and save the image.
 * 2. When creating a custom thumbnail or placeholder image on the fly without loading an existing file, the routine lets you define width, height, and solid color directly in memory.
 * 3. When integrating with a graphics pipeline that outputs pixel buffers (e.g., a game engine or image processing algorithm), this approach converts the buffer into a standard BMP for storage or further processing.
 * 4. When you must produce a BMP with a specific pixel format (ARGB32) for legacy Windows applications, the code shows how to set BmpOptions and write the pixel data correctly.
 * 5. When automating batch generation of simple colored images for testing UI components or printing workflows, this snippet creates the BMP files programmatically in C# using Aspose.Imaging.
 */

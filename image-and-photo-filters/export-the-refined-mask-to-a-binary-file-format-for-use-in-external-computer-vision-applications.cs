// HOW-TO: Export PNG Mask to Raw Binary File Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "mask.png");
            string outputPath = Path.Combine("Output", "mask.bin");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                int[] pixels = raster.LoadArgb32Pixels(new Rectangle(0, 0, raster.Width, raster.Height));
                byte[] bytes = new byte[pixels.Length * 4];
                for (int i = 0; i < pixels.Length; i++)
                {
                    int pixel = pixels[i];
                    bytes[i * 4] = (byte)(pixel & 0xFF);               // B
                    bytes[i * 4 + 1] = (byte)((pixel >> 8) & 0xFF);    // G
                    bytes[i * 4 + 2] = (byte)((pixel >> 16) & 0xFF);   // R
                    bytes[i * 4 + 3] = (byte)((pixel >> 24) & 0xFF);   // A
                }
                File.WriteAllBytes(outputPath, bytes);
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
 * 1. When you need to feed a segmentation mask from a PNG into a custom computer‑vision algorithm that expects raw byte arrays.
 * 2. When you want to convert a mask image to a binary format for fast loading in embedded systems or GPU pipelines.
 * 3. When you have to export ARGB pixel data from a mask for interoperability with third‑party image analysis tools that read .bin files.
 * 4. When you are building a data‑preprocessing step that stores mask channels as a compact binary file to reduce disk I/O in C# batch jobs.
 * 5. When you need to generate a binary representation of a mask to transmit over a network to a remote AI service that processes raw pixel buffers.
 */

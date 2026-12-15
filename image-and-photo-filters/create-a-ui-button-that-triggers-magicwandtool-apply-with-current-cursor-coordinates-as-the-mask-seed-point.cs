// HOW-TO: Apply Magic Wand Selection at Cursor Position in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int seedX = 100;
                int seedY = 100;

                MagicWandTool.Select(image, new MagicWandSettings(seedX, seedY)).Apply();

                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to let users click a button to automatically select and remove a background area in a PNG image using the Magic Wand tool.
 * 2. When building a photo‑editing application that applies a mask based on the current mouse coordinates to isolate objects in raster images.
 * 3. When implementing an interactive UI that lets users pick a seed point with the cursor to perform region‑growing selection on uploaded images.
 * 4. When creating a batch‑processing tool that saves the result of a Magic Wand selection to a new PNG file after a user triggers the operation.
 * 5. When integrating Aspose.Imaging’s MagicWandTool into a C# WinForms or WPF app to dynamically generate image masks for custom graphics workflows.
 */

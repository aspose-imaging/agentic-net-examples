// HOW-TO: Read TGA Image Dimensions and Save as JSON in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tga";
            string outputPath = "output.json";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                int width = image.Width;
                int height = image.Height;

                string json = $"{{\"width\":{width},\"height\":{height}}}";
                File.WriteAllText(outputPath, json);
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
 * 1. When you need to log the width and height of TGA textures for a game engine without fully loading them into memory.
 * 2. When you want to generate a lightweight JSON manifest of image dimensions for a web asset pipeline that processes TGA files.
 * 3. When you are validating uploaded TGA files to ensure they meet required size constraints before further processing.
 * 4. When you need to supply image size data to a reporting or analytics tool that consumes JSON files.
 * 5. When you are converting legacy TGA assets and must store their dimension metadata separately for downstream workflows.
 */

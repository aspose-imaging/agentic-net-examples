// HOW-TO: Adjust Stroke Width of All Lines in a CMX Drawing Using C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        string inputPath = "input.cmx";
        string outputPath = "output.cmx";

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
                // Ensure we are working with a CMX image; otherwise, exit gracefully.
                var imageType = image.GetType().Name;
                if (imageType != "CmxImage")
                {
                    Console.Error.WriteLine("Unsupported image format. Expected a CMX file.");
                    return;
                }

                // Use dynamic to access VectorObjects without compile‑time type knowledge.
                dynamic cmxImage = image;
                var vectorObjects = cmxImage.VectorObjects as System.Collections.IEnumerable;
                if (vectorObjects == null)
                {
                    Console.Error.WriteLine("No vector objects found in the CMX image.");
                    return;
                }

                const float newStrokeWidth = 2.0f;

                foreach (var obj in vectorObjects)
                {
                    // Identify line objects by type name.
                    var objType = obj.GetType().Name;
                    if (objType == "CmxLine")
                    {
                        var strokeProp = obj.GetType().GetProperty("StrokeWidth");
                        if (strokeProp != null && strokeProp.CanWrite)
                        {
                            strokeProp.SetValue(obj, newStrokeWidth);
                        }
                    }
                }

                cmxImage.Save(outputPath);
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
 * 1. When you need to standardize the visual weight of line objects in a legacy CMX CAD file before publishing.
 * 2. When converting a batch of CMX drawings to ensure consistent line thickness for printing on technical documents.
 * 3. When preparing a CMX illustration for overlay on a map and you must make all lines uniformly visible.
 * 4. When updating an existing CMX diagram to match a new corporate style guide that specifies a 2‑pixel stroke.
 * 5. When automating a workflow that modifies line attributes in CMX files without manually opening each drawing.
 */

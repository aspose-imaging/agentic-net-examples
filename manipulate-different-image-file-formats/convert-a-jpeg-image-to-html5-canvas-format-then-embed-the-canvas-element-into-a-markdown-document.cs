// HOW-TO: Convert JPEG to HTML5 Canvas and Embed in Markdown with C# (Aspose.Imaging for .NET)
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

namespace ImageToHtml5Canvas
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded paths
                string inputPath = "input.jpg";
                string canvasOutputPath = "output.html";
                string markdownOutputPath = "output.md";

                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directories exist
                string canvasDir = Path.GetDirectoryName(canvasOutputPath) ?? ".";
                Directory.CreateDirectory(canvasDir);
                string markdownDir = Path.GetDirectoryName(markdownOutputPath) ?? ".";
                Directory.CreateDirectory(markdownDir);

                // Load JPEG image
                using (Image image = Image.Load(inputPath))
                {
                    // Save as HTML5 Canvas
                    var options = new Html5CanvasOptions();
                    image.Save(canvasOutputPath, options);
                }

                // Read generated HTML (contains <canvas> element) and embed into Markdown
                string htmlContent = File.ReadAllText(canvasOutputPath);
                File.WriteAllText(markdownOutputPath, htmlContent);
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
 * 1. When you need to display a JPEG image as an interactive canvas in a Markdown‑based technical blog, this code converts the image to an HTML5 <canvas> element and inserts it directly into the Markdown file.
 * 2. When generating automated documentation that combines images with code snippets, you can use this snippet to transform JPEG diagrams into canvas markup and embed them in Markdown pages without manual editing.
 * 3. When building a C# tool that prepares product screenshots for a static site generator, the code converts the JPEG screenshots to HTML5 canvas and saves them in Markdown so the site can render them natively.
 * 4. When creating a CI pipeline that converts design assets into web‑ready canvas elements for README files, this example shows how to automate the JPEG‑to‑canvas conversion and Markdown insertion using Aspose.Imaging.
 * 5. When you want to embed high‑resolution JPEG graphics into a Markdown report while preserving vector‑like rendering via canvas, this program performs the conversion and embeds the result in a single step.
 */

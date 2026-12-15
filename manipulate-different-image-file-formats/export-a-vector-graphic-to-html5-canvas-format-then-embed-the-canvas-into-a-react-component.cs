// HOW-TO: Export SVG to HTML5 Canvas and Generate React Component in C# (Aspose.Imaging for .NET)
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
            // Hardcoded paths
            string inputPath = "input.svg";
            string outputHtmlPath = "output/output.html";
            string reactComponentPath = "output/CanvasComponent.jsx";

            // Validate input file
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(outputHtmlPath));
            Directory.CreateDirectory(Path.GetDirectoryName(reactComponentPath));

            // Load vector image and export to HTML5 Canvas
            using (Image image = Image.Load(inputPath))
            {
                var options = new Html5CanvasOptions();
                image.Save(outputHtmlPath, options);
            }

            // Read generated HTML content
            string htmlContent = File.ReadAllText(outputHtmlPath);

            // Escape backticks and backslashes for JavaScript template literal
            string escapedHtml = htmlContent
                .Replace("\\", "\\\\")
                .Replace("`", "\\`");

            // Create React component source
            string componentCode = $@"import React from 'react';

const CanvasComponent = () => (
  <div dangerouslySetInnerHTML={{{{ __html: `{escapedHtml}` }}}} />
);

export default CanvasComponent;
";

            // Write React component file
            File.WriteAllText(reactComponentPath, componentCode);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert server‑side SVG assets into an HTML5 canvas script that can be rendered directly in a React front‑end.
 * 2. When a web application must embed vector illustrations into a React component without loading external image files.
 * 3. When you want to automate the generation of reusable React components from SVG logos for a branding portal.
 * 4. When a .NET backend has to produce HTML5 canvas markup for interactive diagrams that will be displayed in a React UI.
 * 5. When you are building a build pipeline that transforms design‑team SVG files into ready‑to‑use React components for a single‑page application.
 */

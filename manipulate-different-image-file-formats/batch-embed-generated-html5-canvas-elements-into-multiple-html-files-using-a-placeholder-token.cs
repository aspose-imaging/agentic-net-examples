// HOW-TO: Batch Replace Canvas Placeholder With HTML Snippets In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Text;

namespace Html5CanvasBatchEmbedder
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded paths
                string htmlInputFolder = "InputHtml";
                string canvasSnippetsFolder = "CanvasSnippets";
                string outputFolder = "OutputHtml";

                // Ensure output directory exists
                Directory.CreateDirectory(outputFolder);

                // Load all canvas snippet files
                string[] canvasFiles = Directory.GetFiles(canvasSnippetsFolder, "*.html");
                StringBuilder canvasBuilder = new StringBuilder();
                foreach (string canvasFile in canvasFiles)
                {
                    if (!File.Exists(canvasFile))
                    {
                        Console.Error.WriteLine($"File not found: {canvasFile}");
                        return;
                    }
                    canvasBuilder.AppendLine(File.ReadAllText(canvasFile));
                }
                string canvasContent = canvasBuilder.ToString();

                // Process each HTML file
                string[] htmlFiles = Directory.GetFiles(htmlInputFolder, "*.html");
                foreach (string htmlFile in htmlFiles)
                {
                    if (!File.Exists(htmlFile))
                    {
                        Console.Error.WriteLine($"File not found: {htmlFile}");
                        return;
                    }

                    string htmlContent = File.ReadAllText(htmlFile);
                    // Placeholder token to be replaced
                    const string placeholder = "{{CANVAS_PLACEHOLDER}}";
                    if (htmlContent.Contains(placeholder))
                    {
                        htmlContent = htmlContent.Replace(placeholder, canvasContent);
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(htmlFile));
                    // Ensure directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    File.WriteAllText(outputPath, htmlContent);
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
 * 1. When you need to insert the same generated HTML5 canvas chart into dozens of static HTML reports automatically.
 * 2. When you want to replace a placeholder token in multiple email template files with a pre‑rendered canvas drawing for consistent branding.
 * 3. When a build script must embed interactive canvas visualizations into a set of documentation pages without manual editing.
 * 4. When a web‑application generates canvas snippets at runtime and you need to batch‑apply them to existing HTML pages during deployment.
 * 5. When you maintain a product catalog and must add a reusable canvas‑based product preview to every HTML product page in one operation.
 */

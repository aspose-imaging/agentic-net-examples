// HOW-TO: Batch Convert JPEGs to HTML5 Canvas and Create Gallery Page in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace BatchJpegToHtml5Canvas
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded paths
                string inputFolder = "input";
                string outputFolder = "output";
                string masterHtmlPath = Path.Combine(outputFolder, "index.html");

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(masterHtmlPath));

                // Get JPEG files
                string[] jpegFiles = Directory.GetFiles(inputFolder, "*.jpg");
                string[] jpegFilesUpper = Directory.GetFiles(inputFolder, "*.jpeg");
                string[] allFiles = new string[jpegFiles.Length + jpegFilesUpper.Length];
                jpegFiles.CopyTo(allFiles, 0);
                jpegFilesUpper.CopyTo(allFiles, jpegFiles.Length);

                // StringBuilder for the final HTML page
                StringBuilder htmlBuilder = new StringBuilder();
                htmlBuilder.AppendLine("<!DOCTYPE html>");
                htmlBuilder.AppendLine("<html>");
                htmlBuilder.AppendLine("<head>");
                htmlBuilder.AppendLine("<meta charset=\"UTF-8\">");
                htmlBuilder.AppendLine("<title>Canvas Gallery</title>");
                htmlBuilder.AppendLine("</head>");
                htmlBuilder.AppendLine("<body>");

                foreach (string inputPath in allFiles)
                {
                    // Validate input file existence
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Prepare output HTML file path for this image
                    string outputHtmlPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".html");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputHtmlPath));

                    // Convert JPEG to HTML5 Canvas using Aspose.Imaging
                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new Html5CanvasOptions();
                        image.Save(outputHtmlPath, options);
                    }

                    // Read generated HTML and extract body content
                    string generatedContent = File.ReadAllText(outputHtmlPath);
                    int bodyStart = generatedContent.IndexOf("<body>", StringComparison.OrdinalIgnoreCase);
                    int bodyEnd = generatedContent.IndexOf("</body>", StringComparison.OrdinalIgnoreCase);
                    string bodyContent;
                    if (bodyStart >= 0 && bodyEnd > bodyStart)
                    {
                        bodyContent = generatedContent.Substring(bodyStart + 6, bodyEnd - (bodyStart + 6));
                    }
                    else
                    {
                        // Fallback to whole content if tags not found
                        bodyContent = generatedContent;
                    }

                    // Append to master HTML
                    htmlBuilder.AppendLine(bodyContent);
                }

                // Close master HTML
                htmlBuilder.AppendLine("</body>");
                htmlBuilder.AppendLine("</html>");

                // Write the combined HTML page
                File.WriteAllText(masterHtmlPath, htmlBuilder.ToString());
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
 * 1. When you need to display a collection of JPEG photos on a web page without loading separate image files, you can convert them to canvas elements and embed them in a single HTML file.
 * 2. When building an offline product catalog that must work in browsers without external image resources, this code creates a self‑contained HTML page with all images rendered on canvas.
 * 3. When optimizing page load time by embedding images as canvas data instead of separate JPEG requests, you can batch convert the images and generate a combined HTML page.
 * 4. When generating a printable preview of a photo gallery where each image is drawn on an HTML5 canvas for further manipulation, this approach automates the conversion.
 * 5. When creating a lightweight documentation or report that includes many JPEG screenshots and you want them rendered directly in the browser via canvas, this code produces the required HTML automatically.
 */

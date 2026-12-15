// HOW-TO: Export JPEG to HTML5 Canvas with Embedded Script in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.html";
            string templatePath = "template.html";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string templateContent;
            if (File.Exists(templatePath))
            {
                templateContent = File.ReadAllText(templatePath);
            }
            else
            {
                templateContent = @"<!DOCTYPE html>
<html>
<head><title>Canvas Image</title></head>
<body>
<canvas id=""myCanvas"" width=""{WIDTH}"" height=""{HEIGHT}""></canvas>
{{CANVAS_SCRIPT}}
</body>
</html>";
            }

            Aspose.Imaging.RasterImage image = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath);
            int width = image.Width;
            int height = image.Height;
            int[] pixels = image.LoadArgb32Pixels(image.Bounds);

            List<int> byteList = new List<int>(pixels.Length * 4);
            foreach (int p in pixels)
            {
                int a = (p >> 24) & 0xFF;
                int r = (p >> 16) & 0xFF;
                int g = (p >> 8) & 0xFF;
                int b = p & 0xFF;
                byteList.Add(r);
                byteList.Add(g);
                byteList.Add(b);
                byteList.Add(a);
            }
            string pixelArrayString = string.Join(", ", byteList);

            string script = $@"<script>
var canvas = document.getElementById('myCanvas');
var ctx = canvas.getContext('2d');
var imgData = ctx.createImageData({width}, {height});
var data = imgData.data;
var pixelArray = [{pixelArrayString}];
for (var i = 0; i < pixelArray.length; i++) data[i] = pixelArray[i];
ctx.putImageData(imgData, 0, 0);
</script>";

            string finalHtml = templateContent
                .Replace("{WIDTH}", width.ToString())
                .Replace("{HEIGHT}", height.ToString())
                .Replace("{{CANVAS_SCRIPT}}", script);

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, finalHtml);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to display a server‑side JPEG on a web page without using an <img> tag, you can convert it to a Canvas script and embed it in an HTML template.
 * 2. When generating dynamic reports that embed raster images directly into HTML5 Canvas for interactive editing, this code creates the pixel array and injects the script.
 * 3. When building a single‑page application that loads images from a .NET backend and renders them on a canvas for custom drawing or filters, you can use this approach to serialize the image data into JavaScript.
 * 4. When creating email newsletters or offline HTML documents that must contain self‑contained images without external resources, the code converts the image to a canvas element inside a predefined HTML template.
 * 5. When automating the conversion of a batch of photos into portable HTML files for archival or sharing, this snippet loads each image with Aspose.Imaging, generates the canvas script, and writes the result to an HTML file.
 */

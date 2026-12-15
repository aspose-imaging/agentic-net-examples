---
name: convert-apng
description: C# examples for Convert APNG using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Convert APNG

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Convert APNG** category.
This folder contains standalone C# examples for Convert APNG operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using Aspose.Imaging;` (52/51 files) ← category-specific
- `using System;` (51/51 files)
- `using System.IO;` (51/51 files)
- `using Aspose.Imaging.ImageOptions;` (50/51 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Apng;` (31/51 files) ← category-specific
- `using Aspose.Imaging.Sources;` (29/51 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (11/51 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Webp;` (7/51 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff;` (6/51 files) ← category-specific
- `using System.Collections.Generic;` (4/51 files)
- `using Aspose.Imaging.FileFormats.Svg;` (4/51 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (3/51 files) ← category-specific
- `using System.Linq;` (2/51 files)
- `using Aspose.Imaging.FileFormats.Bmp;` (2/51 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Gif;` (2/51 files) ← category-specific
- `using System.Diagnostics;` (1/51 files)
- `using Aspose.Imaging.FileFormats.Svg.Graphics;` (1/51 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-png-image-and-create-an-animated-apng-with-custom-frame-delays.cs](./load-a-png-image-and-create-an-animated-apng-with-custom-frame-delays.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Load a PNG image and create an animated APNG with custom frame delays. |
| [generate-an-apng-from-a-single-page-png-specifying-a-100-ms-delay-for-each-frame.cs](./generate-an-apng-from-a-single-page-png-specifying-a-100-ms-delay-for-each-frame.cs) | `ApngOptions`, `RasterImage` | Generate an APNG from a single‑page PNG, specifying a 100 ms delay for each fram... |
| [load-multiple-png-images-and-assemble-them-into-a-single-apng-animation-with-custom-loop-count.cs](./load-multiple-png-images-and-assemble-them-into-a-single-apng-animation-with-custom-loop-count.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Load multiple PNG images and assemble them into a single APNG animation with cus... |
| [create-an-apng-from-a-png-sequence-stored-in-a-directory-using-alphabetical-file-naming.cs](./create-an-apng-from-a-png-sequence-stored-in-a-directory-using-alphabetical-file-naming.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Create an APNG from a PNG sequence stored in a directory, using alphabetical fil... |
| [create-an-apng-from-a-series-of-pngs-assigning-each-frame-a-random-delay-between-50-and-150-ms.cs](./create-an-apng-from-a-series-of-pngs-assigning-each-frame-a-random-delay-between-50-and-150-ms.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Create an APNG from a series of PNGs, assigning each frame a random delay betwee... |
| [set-apng-background-color-to-transparent-and-verify-compatibility-with-standard-png-viewers.cs](./set-apng-background-color-to-transparent-and-verify-compatibility-with-standard-png-viewers.cs) | `ApngOptions` | Set APNG background color to transparent and verify compatibility with standard ... |
| [preserve-backward-compatibility-when-saving-apng-files-that-contain-only-a-single-static-frame.cs](./preserve-backward-compatibility-when-saving-apng-files-that-contain-only-a-single-static-frame.cs) | `ApngOptions`, `RasterImage` | Preserve backward compatibility when saving APNG files that contain only a singl... |
| [set-apng-loop-count-to-zero-to-indicate-infinite-looping-for-continuous-animation-playback.cs](./set-apng-loop-count-to-zero-to-indicate-infinite-looping-for-continuous-animation-playback.cs) | `ApngImage` | Set APNG loop count to zero to indicate infinite looping for continuous animatio... |
| [set-apng-loop-count-to-5-and-test-playback-speed-consistency-across-different-image-viewers.cs](./set-apng-loop-count-to-5-and-test-playback-speed-consistency-across-different-image-viewers.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Set APNG loop count to 5 and test playback speed consistency across different im... |
| [set-custom-loop-count-and-frame-delay-for-an-apng-using-a-configuration-object-before-saving.cs](./set-custom-loop-count-and-frame-delay-for-an-apng-using-a-configuration-object-before-saving.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Set custom loop count and frame delay for an APNG using a configuration object b... |
| [adjust-apng-frame-delays-based-on-external-timing-data-stored-in-a-json-configuration-file.cs](./adjust-apng-frame-delays-based-on-external-timing-data-stored-in-a-json-configuration-file.cs) | `ApngFrame`, `ApngImage` | Adjust APNG frame delays based on external timing data stored in a JSON configur... |
| [set-apng-metadata-software-field-to-indicate-processing-library-version-before-saving.cs](./set-apng-metadata-software-field-to-indicate-processing-library-version-before-saving.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Set APNG metadata “Software” field to indicate processing library version before... |
| [set-custom-apng-metadata-fields-for-author-description-and-creation-date-before-saving.cs](./set-custom-apng-metadata-fields-for-author-description-and-creation-date-before-saving.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Set custom APNG metadata fields for author, description, and creation date befor... |
| [save-an-apng-image-to-disk-with-lossless-compression-and-embed-color-profile-information.cs](./save-an-apng-image-to-disk-with-lossless-compression-and-embed-color-profile-information.cs) | `ApngOptions`, `RasterImage` | Save an APNG image to disk with lossless compression and embed color profile inf... |
| [convert-an-animated-webp-file-to-an-apng-while-preserving-original-animation-timing.cs](./convert-an-animated-webp-file-to-an-apng-while-preserving-original-animation-timing.cs) | `ApngOptions` | Convert an animated WEBP file to an APNG while preserving original animation tim... |
| [load-an-animated-webp-modify-frame-order-and-save-as-a-new-apng-file.cs](./load-an-animated-webp-modify-frame-order-and-save-as-a-new-apng-file.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Load an animated WEBP, modify frame order, and save as a new APNG file. |
| [load-an-animated-webp-change-its-color-palette-and-save-the-modified-animation-as-apng.cs](./load-an-animated-webp-change-its-color-palette-and-save-the-modified-animation-as-apng.cs) | `ApngOptions` | Load an animated WEBP, change its color palette, and save the modified animation... |
| [load-an-animated-webp-reduce-its-dimensions-by-half-and-save-the-resized-animation-as-apng.cs](./load-an-animated-webp-reduce-its-dimensions-by-half-and-save-the-resized-animation-as-apng.cs) | `ApngOptions`, `WebPImage` | Load an animated WEBP, reduce its dimensions by half, and save the resized anima... |
| [load-an-animated-webp-convert-it-to-apng-and-verify-that-frame-delays-match-the-original.cs](./load-an-animated-webp-convert-it-to-apng-and-verify-that-frame-delays-match-the-original.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Load an animated WEBP, convert it to APNG, and verify that frame delays match th... |
| [batch-convert-a-folder-of-webp-files-to-apng-format-applying-uniform-frame-delay.cs](./batch-convert-a-folder-of-webp-files-to-apng-format-applying-uniform-frame-delay.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Batch convert a folder of WEBP files to APNG format, applying uniform frame dela... |
| [batch-convert-animated-webp-files-to-apng-preserving-original-frame-order-and-timing-metadata.cs](./batch-convert-animated-webp-files-to-apng-preserving-original-frame-order-and-timing-metadata.cs) | `ApngImage`, `ApngOptions`, `RasterImage` | Batch convert animated WEBP files to APNG, preserving original frame order and t... |
| [batch-convert-a-set-of-animated-webp-files-to-apng-generating-a-summary-csv-of-conversion-times.cs](./batch-convert-a-set-of-animated-webp-files-to-apng-generating-a-summary-csv-of-conversion-times.cs) | `ApngOptions`, `WebPImage` | Batch convert a set of animated WEBP files to APNG, generating a summary CSV of ... |
| [load-a-vector-svg-animate-its-elements-over-time-and-save-the-result-as-an-apng-file.cs](./load-a-vector-svg-animate-its-elements-over-time-and-save-the-result-as-an-apng-file.cs) | `ApngImage`, `ApngOptions`, `Graphics` | Load a vector SVG, animate its elements over time, and save the result as an APN... |
| [create-an-animated-apng-using-an-svg-vector-graphic-defining-frame-dimensions-and-background-color.cs](./create-an-animated-apng-using-an-svg-vector-graphic-defining-frame-dimensions-and-background-color.cs) | `ApngImage`, `ApngOptions`, `Graphics` | Create an animated APNG using an SVG vector graphic, defining frame dimensions a... |
| [load-an-svg-rasterize-it-at-different-resolutions-for-each-frame-and-compile-into-an-apng.cs](./load-an-svg-rasterize-it-at-different-resolutions-for-each-frame-and-compile-into-an-apng.cs) | `ApngImage`, `ApngOptions`, `PngOptions` | Load an SVG, rasterize it at different resolutions for each frame, and compile i... |
| [load-a-vector-svg-animate-its-fill-color-gradient-and-export-the-animation-as-an-apng-file.cs](./load-a-vector-svg-animate-its-fill-color-gradient-and-export-the-animation-as-an-apng-file.cs) | `ApngImage`, `ApngOptions`, `PngOptions` | Load a vector SVG, animate its fill color gradient, and export the animation as ... |
| [load-a-vector-svg-animate-its-rotation-over-time-and-save-the-animation-as-an-apng.cs](./load-a-vector-svg-animate-its-rotation-over-time-and-save-the-animation-as-an-apng.cs) | `ApngImage`, `ApngOptions`, `PngOptions` | Load a vector SVG, animate its rotation over time, and save the animation as an ... |
| [convert-a-batch-of-svg-files-into-individual-apng-animations-each-with-default-frame-delay.cs](./convert-a-batch-of-svg-files-into-individual-apng-animations-each-with-default-frame-delay.cs) | `ApngOptions` | Convert a batch of SVG files into individual APNG animations, each with default ... |
| [batch-convert-a-collection-of-svg-files-to-apng-assigning-each-svg-a-random-frame-delay.cs](./batch-convert-a-collection-of-svg-files-to-apng-assigning-each-svg-a-random-frame-delay.cs) | `ApngImage`, `ApngOptions`, `BmpOptions` | Batch convert a collection of SVG files to APNG, assigning each SVG a random fra... |
| [load-a-tiff-image-with-multiple-pages-and-specify-frame-duration-based-on-page-resolution.cs](./load-a-tiff-image-with-multiple-pages-and-specify-frame-duration-based-on-page-resolution.cs) | `TiffImage`, `TiffOptions` | Load a TIFF image with multiple pages and specify frame duration based on page r... |
| *...and 21 more files* | | [View all](https://github.com/aspose-imaging/agentic-net-examples/tree/26.11.0/convert-apng) |

## Category Statistics
- Total examples: 51
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `ApngFrame`
- `ApngImage`
- `ApngOptions`
- `BmpOptions`
- `ColorPalette`
- `GifImage`
- `GifOptions`
- `Graphics`
- `IMultipageImage`
- `Image`
- `ImageComparisonOptions`
- `JpegOptions`
- `PngImage`
- `PngOptions`
- `RasterImage`
- `SolidBrush`
- `SvgImage`
- `SvgRasterizationOptions`
- `TiffFrame`
- `TiffImage`
- `TiffOptions`
- `VectorRasterizationOptions`
- `WebPImage`

## Failed Tasks

All tasks passed ✅



## Use Cases  

- A web developer needs to **create APNG dotnet** files from a collection of PNG layers to deliver smooth, loss‑less animations on a product showcase page.  
- An e‑learning platform converts legacy GIF tutorials into **animated PNG C#** assets to reduce file size while keeping frame‑by‑frame fidelity.  
- A mobile game studio extracts individual frames from an **APNG animation** to apply custom filters before re‑packaging the sequence.  
- A UI designer overlays dynamic watermarks on each frame of an **animated PNG C#** file, then saves the result as a new APNG for branding purposes.  
- A performance‑focused app resizes and reduces the color palette of an existing APNG animation to optimize load times on low‑bandwidth devices.

## Related Categories  

The Convert APNG examples share many of the same image‑processing fundamentals found in the Convert PNG and Convert GIF sections, such as handling pixel formats and managing streams. If you need to work with lossless compression or transparency, the PNG optimization category offers complementary techniques. For scenarios that involve converting video clips or sprite sheets into animated formats, the Convert WebP and Convert Video groups provide useful reference implementations that can be combined with APNG workflows. Together, these categories give a full picture of how Aspose.Imaging can handle static and animated image transformations across the .NET ecosystem.


## Operations Covered
- Adjust APNG frame delays using JSON data  
- Batch convert animated WebP to APNG  
- Generate CSV summary of conversion times  
- Batch convert PNG sequences to APNG with status report  
- Convert multi‑page TIFF to lossless APNG  
- Extract first frame from APNG as PNG  
- Export APNG frames to sequential JPEG files  
- Create APNG from alphabetically ordered PNG sequence

## Supported Formats
- **APNG** – animated PNG used for both input and output  
- **PNG** – static PNG files used as source images and for extracted frames  
- **JPEG** – output format for individual APNG frames  
- **WebP** – source format for animated WebP files being converted  
- **TIFF** – source format for multi‑page TIFF files being converted  
- **JSON** – configuration file that stores external timing data for frame delays  
- **CSV** – generated report summarising conversion times and status results

## API Classes Used
- `Image` — base class for loading, manipulating, and saving images.  
- `ApngImage` — represents an animated PNG and provides access to its frames.  
- `ApngOptions` — options for saving an image as APNG, including compression and frame‑delay settings.  
- `PngOptions` — options for saving a static PNG image.  
- `JpegOptions` — options for saving images as JPEG files.  
- `WebpImage` — represents a WebP image (including animated WebP) for loading and conversion.  
- `TiffImage` — represents a multi‑page TIFF image for loading and frame extraction.  
- `ApngFrame` — represents a single frame within an APNG.  
- `ApngFrameDelay` — specifies the delay time for an individual APNG frame.  
- `ApngFrameCollection` — collection that holds all frames of an APNG image.


## Get Started

Ready to try Convert Apng conversions on your own files with Aspose.Imaging for .NET?

```bash
dotnet add package Aspose.Imaging
```

| Resource | Link |
|----------|------|
| 📖 Documentation | [docs.aspose.com/imaging/net](https://docs.aspose.com/imaging/net/) |
| 📦 NuGet Package | [www.nuget.org/packages/aspose.imaging](https://www.nuget.org/packages/aspose.imaging) |
| 🚀 Release Notes | [releases.aspose.com/imaging/net](https://releases.aspose.com/imaging/net/) |
| 🌐 Online Apps | [products.aspose.app/imaging/family](https://products.aspose.app/imaging/family/) |
| 🔑 Free Temporary License | [purchase.aspose.com/temporary-license](https://purchase.aspose.com/temporary-license) |
| 🤝 Consulting (paid implementation help) | [consulting.aspose.com](https://consulting.aspose.com/) |


## Developer Q&A

### Q: How can I adjust APNG frame delays based on timing data stored in a JSON file using Aspose.Imaging in C#?  
Load the JSON, parse the delay values, set each frame’s `Delay` property on the `ApngImage`, and then save the image. → See: [adjust-apng-frame-delays-based-on-external-timing-data-stored-in-a-json-configuration-file.cs](./adjust-apng-frame-delays-based-on-external-timing-data-stored-in-a-json-configuration-file.cs)

### Q: What exception is caught if a source WebP file is missing while batch converting animated WebP files to APNG with Aspose.Imaging?  
The code catches a generic `Exception`, so any file‑not‑found or I/O error will be captured and can be inspected via `ex.Message`. → See: [batch-convert-animated-webp-files-to-apng-preserving-original-frame-order-and-timing-metadata.cs](./batch-convert-animated-webp-files-to-apng-preserving-original-frame-order-and-timing-metadata.cs)

### Q: How do I extract the first frame of an animated APNG and save it as a static PNG using Aspose.Imaging in C#?  
Load the APNG with `Image.Load`, access `image.Frames[0]`, and call `Save` on that frame specifying the PNG format. → See: [convert-an-animated-apng-to-a-static-png-by-extracting-the-first-frame-and-saving-it.cs](./convert-an-animated-apng-to-a-static-png-by-extracting-the-first-frame-and-saving-it.cs)

### Q: How can I set a transparent background for an APNG and ensure it remains viewable in standard PNG viewers using Aspose.Imaging?  
Assign `apngImage.BackgroundColor = Color.Transparent` before saving; most PNG viewers will correctly display the transparency. → See: [set-apng-background-color-to-transparent-and-verify-compatibility-with-standard-png-viewers.cs](./set-apng-background-color-to-transparent-and-verify-compatibility-with-standard-png-viewers.cs)

### Q: How do I specify a custom loop count for an APNG created from multiple PNG images with Aspose.Imaging in C#?  
After assembling the frames into an `ApngImage`, set `apngImage.LoopCount` to the desired number before calling `Save`. → See: [load-multiple-png-images-and-assemble-them-into-a-single-apng-animation-with-custom-loop-count.cs](./load-multiple-png-images-and-assemble-them-into-a-single-apng-animation-with-custom-loop-count.cs)

<!-- AUTOGENERATED:START -->
Updated: 2026-12-14 | Run: `20261214_023749` | Examples: 51
<!-- AUTOGENERATED:END -->
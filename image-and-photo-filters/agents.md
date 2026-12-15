---
name: image-and-photo-filters
description: C# examples for Image and Photo Filters using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Image and Photo Filters

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Image and Photo Filters** category.
This folder contains standalone C# examples for Image and Photo Filters operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (72/148 files)
- `using System.IO;` (72/148 files)
- `using Aspose.Imaging;` (72/148 files) ← category-specific
- `using Aspose.Imaging.ImageOptions;` (67/148 files) ← category-specific
- `using Aspose.Imaging.MagicWand;` (37/148 files) ← category-specific
- `using Aspose.Imaging.MagicWand.ImageMasks;` (27/148 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (26/148 files) ← category-specific
- `using Aspose.Imaging.Sources;` (23/148 files) ← category-specific
- `using Aspose.Imaging.Shapes;` (20/148 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (9/148 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff;` (6/148 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (6/148 files) ← category-specific
- `using Aspose.Imaging.Watermark;` (6/148 files) ← category-specific
- `using Aspose.Imaging.Watermark.Options;` (6/148 files) ← category-specific
- `using System.Linq;` (6/148 files)
- `using Aspose.Imaging.FileFormats.Gif;` (5/148 files) ← category-specific
- `using Aspose.Imaging.Brushes;` (4/148 files) ← category-specific
- `using System.Collections.Generic;` (2/148 files)
- `using Aspose.Imaging.FileFormats.Bmp;` (2/148 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Gif.Blocks;` (1/148 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Webp;` (1/148 files) ← category-specific
- `using System.Diagnostics;` (1/148 files)
- `using Aspose.Imaging.Masking;` (1/148 files) ← category-specific
- `using Aspose.Imaging.Masking.Options;` (1/148 files) ← category-specific
- `using Aspose.Imaging.Masking.Result;` (1/148 files) ← category-specific
- `using Aspose.Imaging.ImageFilters.FilterOptions;` (1/148 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-jpeg-image-apply-alpha-blending-with-127-opacity-and-save-as-png.cs](./load-a-jpeg-image-apply-alpha-blending-with-127-opacity-and-save-as-png.cs) | `PngOptions`, `RasterImage` | Load a JPEG image, apply alpha blending with 127 opacity, and save as PNG. |
| [calculate-center-coordinates-of-a-bmp-background-blend-a-png-overlay-and-export-to-tiff.cs](./calculate-center-coordinates-of-a-bmp-background-blend-a-png-overlay-and-export-to-tiff.cs) | `RasterImage`, `TiffOptions` | Calculate center coordinates of a BMP background, blend a PNG overlay, and expor... |
| [batch-process-a-folder-of-png-images-applying-64-alpha-overlay-and-saving-results-as-jpeg-files.cs](./batch-process-a-folder-of-png-images-applying-64-alpha-overlay-and-saving-results-as-jpeg-files.cs) | `Graphics`, `JpegOptions`, `RasterImage` | Batch process a folder of PNG images, applying 64‑alpha overlay and saving resul... |
| [create-a-point-object-at-100-200-to-position-overlay-on-a-tiff-image.cs](./create-a-point-object-at-100-200-to-position-overlay-on-a-tiff-image.cs) | `RasterImage`, `TiffOptions` | Create a Point object at (100,200) to position overlay on a TIFF image. |
| [define-a-custom-overlay-rectangle-of-200x150-pixels-and-blend-it-onto-a-gif-background.cs](./define-a-custom-overlay-rectangle-of-200x150-pixels-and-blend-it-onto-a-gif-background.cs) | `GifOptions`, `PngOptions`, `RasterImage` | Define a custom overlay rectangle of 200x150 pixels and blend it onto a GIF back... |
| [apply-alpha-blending-with-full-opacity-255-to-a-png-overlay-and-verify-no-transparency-loss.cs](./apply-alpha-blending-with-full-opacity-255-to-a-png-overlay-and-verify-no-transparency-loss.cs) | `PngOptions`, `RasterImage` | Apply alpha blending with full opacity (255) to a PNG overlay and verify no tran... |
| [use-magic-wand-tool-with-threshold-30-to-select-red-region-in-a-jpeg-image.cs](./use-magic-wand-tool-with-threshold-30-to-select-red-region-in-a-jpeg-image.cs) | `JpegOptions`, `RasterImage` | Use Magic Wand tool with threshold 30 to select red region in a JPEG image. |
| [combine-two-magic-wand-selections-using-union-operation-and-save-the-combined-mask-as-png.cs](./combine-two-magic-wand-selections-using-union-operation-and-save-the-combined-mask-as-png.cs) | `PngOptions`, `RasterImage` | Combine two Magic Wand selections using union operation and save the combined ma... |
| [subtract-a-green-magic-wand-selection-from-a-blue-selection-and-export-the-result-to-bmp.cs](./subtract-a-green-magic-wand-selection-from-a-blue-selection-and-export-the-result-to-bmp.cs) | `BmpOptions`, `RasterImage` | Subtract a green Magic Wand selection from a blue selection and export the resul... |
| [invert-a-magic-wand-selection-on-a-tiff-image-and-fill-the-inverted-area-with-white.cs](./invert-a-magic-wand-selection-on-a-tiff-image-and-fill-the-inverted-area-with-white.cs) | `RasterImage`, `TiffOptions` | Invert a Magic Wand selection on a TIFF image and fill the inverted area with wh... |
| [apply-feathering-of-radius-5-pixels-to-a-magic-wand-selection-before-saving-as-png.cs](./apply-feathering-of-radius-5-pixels-to-a-magic-wand-selection-before-saving-as-png.cs) | `PngOptions`, `RasterImage` | Apply feathering of radius 5 pixels to a Magic Wand selection before saving as P... |
| [remove-watermark-from-a-jpeg-using-content-aware-fill-algorithm-with-three-removal-attempts.cs](./remove-watermark-from-a-jpeg-using-content-aware-fill-algorithm-with-three-removal-attempts.cs) | `ContentAwareFillWatermarkOptions`, `JpegOptions`, `RasterImage` | Remove watermark from a JPEG using content‑aware fill algorithm with three remov... |
| [remove-watermark-from-a-png-using-telea-algorithm-and-set-removal-attempts-to-five.cs](./remove-watermark-from-a-png-using-telea-algorithm-and-set-removal-attempts-to-five.cs) | `PngOptions`, `RasterImage`, `TeleaWatermarkOptions` | Remove watermark from a PNG using Telea algorithm and set removal attempts to fi... |
| [define-watermark-region-coordinates-50-50-200-100-and-apply-removal-filter-on-a-bmp-image.cs](./define-watermark-region-coordinates-50-50-200-100-and-apply-removal-filter-on-a-bmp-image.cs) | `BmpOptions`, `RasterImage` | Define watermark region coordinates (50,50,200,100) and apply removal filter on ... |
| [batch-remove-watermarks-from-a-folder-of-tiff-files-using-content-aware-fill-and-save-results.cs](./batch-remove-watermarks-from-a-folder-of-tiff-files-using-content-aware-fill-and-save-results.cs) | `ContentAwareFillWatermarkOptions`, `RasterImage`, `TiffImage` | Batch remove watermarks from a folder of TIFF files using content‑aware fill and... |
| [load-an-image-from-a-memory-stream-apply-alpha-blending-and-write-output-to-another-stream.cs](./load-an-image-from-a-memory-stream-apply-alpha-blending-and-write-output-to-another-stream.cs) | `JpegOptions`, `RasterImage` | Load an image from a memory stream, apply alpha blending, and write output to an... |
| [resize-a-jpeg-to-800x600-before-applying-magic-wand-selection-with-threshold-40.cs](./resize-a-jpeg-to-800x600-before-applying-magic-wand-selection-with-threshold-40.cs) | `RasterImage` | Resize a JPEG to 800x600 before applying Magic Wand selection with threshold 40. |
| [rotate-a-png-by-90-degrees-then-blend-a-semi-transparent-overlay-and-save-as-gif.cs](./rotate-a-png-by-90-degrees-then-blend-a-semi-transparent-overlay-and-save-as-gif.cs) | `GifOptions`, `RasterImage` | Rotate a PNG by 90 degrees, then blend a semi‑transparent overlay and save as GI... |
| [crop-a-bmp-to-central-400x400-area-apply-feathered-magic-wand-selection-and-export-to-png.cs](./crop-a-bmp-to-central-400x400-area-apply-feathered-magic-wand-selection-and-export-to-png.cs) | `PngOptions`, `RasterImage` | Crop a BMP to central 400x400 area, apply feathered Magic Wand selection, and ex... |
| [process-each-page-of-a-multi-page-tiff-applying-alpha-blending-with-200-opacity-and-save.cs](./process-each-page-of-a-multi-page-tiff-applying-alpha-blending-with-200-opacity-and-save.cs) | `BmpOptions`, `RasterImage`, `TiffImage` | Process each page of a multi‑page TIFF, applying alpha blending with 200 opacity... |
| [convert-a-pdf-page-to-image-apply-watermark-removal-and-save-the-cleaned-image-as-jpeg.cs](./convert-a-pdf-page-to-image-apply-watermark-removal-and-save-the-cleaned-image-as-jpeg.cs) | `EmfRasterizationOptions`, `JpegOptions`, `RasterImage` | Convert a PDF page to image, apply watermark removal, and save the cleaned image... |
| [load-a-gif-animation-apply-magic-wand-selection-on-first-frame-and-reassemble-animation.cs](./load-a-gif-animation-apply-magic-wand-selection-on-first-frame-and-reassemble-animation.cs) | `GifImage`, `RasterImage` | Load a GIF animation, apply Magic Wand selection on first frame, and reassemble ... |
| [apply-alpha-blending-with-0-opacity-to-verify-that-background-image-remains-unchanged-after-operation.cs](./apply-alpha-blending-with-0-opacity-to-verify-that-background-image-remains-unchanged-after-operation.cs) | `PngOptions`, `RasterImage` | Apply alpha blending with 0 opacity to verify that background image remains unch... |
| [set-overlay-alpha-to-192-and-blend-a-png-logo-onto-a-jpeg-banner-at-bottom-right-corner.cs](./set-overlay-alpha-to-192-and-blend-a-png-logo-onto-a-jpeg-banner-at-bottom-right-corner.cs) | `JpegOptions`, `RasterImage` | Set overlay alpha to 192 and blend a PNG logo onto a JPEG banner at bottom‑right... |
| [use-magic-wand-threshold-70-to-select-sky-region-in-a-landscape-png-and-invert-selection.cs](./use-magic-wand-threshold-70-to-select-sky-region-in-a-landscape-png-and-invert-selection.cs) | `PngOptions`, `RasterImage` | Use Magic Wand threshold 70 to select sky region in a landscape PNG and invert s... |
| [combine-three-magic-wand-selections-using-union-then-apply-feathering-of-radius-8-before-saving.cs](./combine-three-magic-wand-selections-using-union-then-apply-feathering-of-radius-8-before-saving.cs) | `PngOptions`, `RasterImage` | Combine three Magic Wand selections using union, then apply feathering of radius... |
| [subtract-a-text-watermark-selection-from-a-scanned-document-image-and-export-as-high-resolution-tiff.cs](./subtract-a-text-watermark-selection-from-a-scanned-document-image-and-export-as-high-resolution-tiff.cs) | `RasterImage`, `TiffOptions` | Subtract a text watermark selection from a scanned document image and export as ... |
| [apply-content-aware-fill-removal-on-a-jpeg-with-two-attempts-then-compare-result-with-telea-algorithm.cs](./apply-content-aware-fill-removal-on-a-jpeg-with-two-attempts-then-compare-result-with-telea-algorithm.cs) | `JpegOptions`, `RasterImage` | Apply content‑aware fill removal on a JPEG with two attempts, then compare resul... |
| [load-images-from-a-zip-archive-apply-alpha-blending-to-each-and-write-outputs-to-another-zip.cs](./load-images-from-a-zip-archive-apply-alpha-blending-to-each-and-write-outputs-to-another-zip.cs) | `BmpOptions`, `GifOptions`, `JpegOptions` | Load images from a ZIP archive, apply alpha blending to each, and write outputs ... |
| [create-a-custom-selection-by-combining-magic-wand-union-and-subtraction-then-fill-with-solid-color.cs](./create-a-custom-selection-by-combining-magic-wand-union-and-subtraction-then-fill-with-solid-color.cs) | `Graphics`, `PngOptions`, `RasterImage` | Create a custom selection by combining Magic Wand union and subtraction, then fi... |
| *...and 118 more files* | | [View all](https://github.com/aspose-imaging/agentic-net-examples/tree/26.11.0/image-and-photo-filters) |

## Category Statistics
- Total examples: 148
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `ApngFrame`
- `ApngImage`
- `ApngOptions`
- `AutoMaskingGraphCutOptions`
- `BigTiffImage`
- `BilateralSmoothingFilterOptions`
- `BmpImage`
- `BmpOptions`
- `ContentAwareFillWatermarkOptions`
- `EmfRasterizationOptions`
- `GaussWienerFilterOptions`
- `GaussianBlurFilterOptions`
- `GifImage`
- `GifOptions`
- `GraphCutMaskingOptions`
- `Graphics`
- `ImageBlendingFilterOptions`
- `JpegImage`
- `JpegOptions`
- `MaskingOptions`
- `MedianFilterOptions`
- `MotionWienerFilterOptions`
- `PngImage`
- `PngOptions`
- `RasterCachedImage`
- `RasterImage`
- `SharpenFilterOptions`
- `SolidBrush`
- `TeleaWatermarkOptions`
- `TiffImage`
- `TiffOptions`
- `VectorRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- When you need to verify that an **ImageGrayscaleMask** correctly flips white and black masks, you can run the unit‑test example that loads a PNG, applies the mask inversion, and checks both fully‑white and fully‑black inputs.  
- If you have an animated APNG and must **apply a filter to each frame of an APNG image**, the sample that iterates through `ApngImage.Frames` lets you modify pixel data while keeping the original frame order.  
- To keep the original timing, loop count, and disposal methods while adding a visual effect, use the example that **preserves animation properties while applying an image filter to APNG** and then saves the result back to an APNG file.  
- When adjusting brightness or contrast across an animation, the **gamma adjustment on APNG frames using Aspose.Imaging** demo shows how to apply a gamma correction to every frame without breaking the animation sequence.  
- For selective region editing, the **use MagicWand filter to process a specified image in C#** snippet demonstrates loading a raster image, creating a wand selection, and applying the mask to produce a cleaned‑up PNG output.

## Related Categories
If you need to change the format of an APNG after filtering, the [Convert Apng](../convert-apng/) category provides examples for converting APNGs to other raster formats.  
When your filter work involves more complex convolution kernels, the [Kernel Filters](../kernel-filters/) section shows how to combine custom kernels with the same image loading techniques used here.  
For broader image manipulation tasks—such as resizing, rotating, or compositing multiple frames—see the [Manipulating Images](../manipulating-images/) category, which builds on the same `Aspose.Imaging` APIs demonstrated in these filter examples.


## Operations Covered
- Load PNG image as a raster image  
- Load APNG animation and iterate its frames  
- Apply a Magic Wand filter with a custom mask  
- Invert a PNG mask (white ↔ black)  
- Combine two Magic Wand selections using a union operation  
- Save a mask as a PNG file  
- Perform elliptical Telea inpainting on PNG images (batch)  
- Adjust gamma of each frame in an APNG animation  
- Preserve original animation properties while applying filters  
- Batch‑process a folder of PNG files with the same mask

## Supported Formats
- **PNG** – used for input images, masks, and output results  
- **JPEG** – used as an input source image for conversion to PNG  
- **APNG** – animated PNG files loaded, filtered, and saved

## API Classes Used
- `Image` — static class that loads any supported image file (`Image.Load`) and provides a base for saving.  
- `RasterImage` — represents a single‑frame raster image; used for pixel‑level operations.  
- `ApngImage` — represents an animated PNG; gives access to frames and animation settings.  
- `PngOptions` (from `Aspose.Imaging.ImageOptions`) — holds options for saving PNG files, such as compression level.  
- `MagicWandFilter` — applies the Magic Wand selection algorithm to an image based on color tolerance.  
- `ImageMask` (under `Aspose.Imaging.MagicWand.ImageMasks`) — stores a binary mask generated by Magic Wand for further processing.  
- `Ellipse` (from `Aspose.Imaging.Shapes`) — defines an elliptical shape used as a mask for inpainting or other operations.  
- `TeleaInpainting` (implied via Telea algorithm usage) — performs image inpainting within a specified mask region.  
- `ImageOptions` — base class for format‑specific save options; provides common settings for image export.  
- `FileFormats.Png` / `FileFormats.Apng` namespaces — contain format‑specific classes and helpers for PNG and APNG handling.


## Get Started

Ready to try Image And Photo Filters conversions on your own files with Aspose.Imaging for .NET?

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

### Q: What does Aspose.Imaging do in C# when the input APNG file path is missing or incorrect?
If the file does not exist, the sample checks `File.Exists` and writes an error message to `Console.Error` before exiting, preventing an exception from being thrown. → See: [apply-a-specified-image-filter-to-each-raster-frame-within-an-apng-image-while-maintaining-animation-integrity.cs](./apply-a-specified-image-filter-to-each-raster-frame-within-an-apng-image-while-maintaining-animation-integrity.cs)

### Q: How can I specify the watermark color and threshold when using the RemoveWatermark filter in Aspose.Imaging for .NET (C#)?
Create a `WatermarkRemoverOptions` object, set its `Color` property to the watermark’s `Color` and adjust the `Threshold` to control sensitivity, then pass the options to `image.RemoveWatermark`. → See: [configure-the-remove-watermark-filter-by-defining-watermark-color-and-appropriate-threshold-parameters-clearly.cs](./configure-the-remove-watermark-filter-by-defining-watermark-color-and-appropriate-threshold-parameters-clearly.cs)

### Q: What exception should I expect if the graphic path supplied to WatermarkRemover does not intersect any watermark in Aspose.Imaging C#?
The operation throws a generic `Exception`, which the sample catches and logs; you can handle it with a `try‑catch` block around `image.RemoveWatermark`. → See: [implement-error-handling-for-watermarkremover-when-the-provided-graphicspath-does-not-intersect-any-watermark.cs](./implement-error-handling-for-watermarkremover-when-the-provided-graphicspath-does-not-intersect-any-watermark.cs)

### Q: How do I blend two images with 50 % opacity using memory streams in Aspose.Imaging for .NET (C#)?
Load each image from a `MemoryStream` with `Image.Load`, create an `ImageBlendOptions` setting `Opacity = 0.5f`, call `image1.Blend(image2, blendOptions)`, and save the result to another stream. → See: [load-an-image-from-a-memory-stream-apply-alpha-blending-and-write-output-to-another-stream.cs](./load-an-image-from-a-memory-stream-apply-alpha-blending-and-write-output-to-another-stream.cs)

### Q: How can I remove a text watermark from a scanned document and export the result as a high‑resolution TIFF using Aspose.Imaging in C#?
Use `WatermarkRemover` with appropriate `WatermarkRemoverOptions` to delete the text watermark, then save the image with `TiffOptions` specifying the desired DPI for high resolution. → See: [subtract-a-text-watermark-selection-from-a-scanned-document-image-and-export-as-high-resolution-tiff.cs](./subtract-a-text-watermark-selection-from-a-scanned-document-image-and-export-as-high-resolution-tiff.cs)

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261215_040927` | Examples: 148
<!-- AUTOGENERATED:END -->
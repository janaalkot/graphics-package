# CG Graphics Package — C# Source

## Files
```
CGPackage.sln              ← Open this in Visual Studio
CGPackage/
  CGPackage.csproj         ← Project file (.NET 4.7.2 WinForms)
  Program.cs               ← Entry point
  MainForm.cs              ← Main window & UI
  CanvasPanel.cs           ← Custom drawing canvas (math coords, Y-up)
  Algorithms.cs            ← DDA Line, Bresenham Line, Circle, Ellipse
  Transforms.cs            ← Translation, Rotation, Scaling, Reflection, Shearing
```

## How to Build & Run

### Option A — Visual Studio (recommended)
1. Open `CGPackage.sln` in **Visual Studio 2019 or 2022**
2. Press **F5** or click ▶ Run
3. It will compile and launch the `.exe`

### Option B — Command Line (.NET SDK)
```
cd CGPackage
dotnet build
dotnet run
```
Or for a standalone `.exe`:
```
dotnet publish -c Release -r win-x64 --self-contained true
```
The `.exe` will be in `bin\Release\net472\` or `bin\Release\net472\publish\`

## Requirements
- Windows OS (WinForms)
- .NET Framework 4.7.2 **or** .NET 6/7/8 SDK (the csproj targets net472)
- Visual Studio 2019+ **or** .NET SDK with `dotnet` CLI

## Features

### Line Drawing
- **DDA Line** — float increments, logs x/y per step
- **Bresenham Line** — integer decision parameter, all octants

### Curves
- **Circle** — Midpoint algorithm, 8-way symmetry, logs p each step
- **Ellipse** — Midpoint algorithm, 2-region, logs p1/p2

### 2D Transformations (applied to your loaded photo)
- **Translation** — T(tx, ty)
- **Rotation** — R(θ), CCW about origin
- **Scaling** — S(sx, sy)
- **Reflection** — axis: x / y / origin
- **Shearing** — SH(shx, shy)

All transforms use 3×3 homogeneous matrices with inverse pixel mapping.
The faded image shows the original; the full-color image is transformed.

## Notes
- Canvas coordinate system: **origin at center, Y-axis pointing up**
- No built-in drawing functions — every pixel is plotted via `SetPixel()`
- The computation log shows every pixel coordinate and decision parameter value

namespace WpfGfxShape.Core;

internal readonly record struct GradientBrushValues(
    double Opacity,
    MilPoint2D Start,
    MilPoint2D End,
    MilPoint2D Origin,
    double RadiusX,
    double RadiusY,
    MilColorInterpolationMode ColorMode,
    MilBrushMappingMode MappingMode,
    MilGradientSpreadMethod Spread,
    GeneratedImageTransform Transform = default,
    GeneratedImageTransform RelativeTransform = default);

internal readonly record struct RealizedGradientStop(float Position, MilColorF Color);

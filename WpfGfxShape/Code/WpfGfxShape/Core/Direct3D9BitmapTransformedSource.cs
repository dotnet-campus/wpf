using WpfGfxShape.Abi;

namespace WpfGfxShape.Core;

internal static unsafe class Direct3D9BitmapTransformedSource
{
    internal static int Create(nint bitmap, Direct3D9BitmapRealizationProperties properties, out nint source)
    {
        source = 0;
        nint wic = 0, scaler = 0, converter = 0;
        try
        {
            int hr = MilBitmapSourceAdapter.Create(bitmap, out wic);
            if (hr < 0) return hr;
            nint input = wic;
            if (properties.Width != properties.BitmapWidth || properties.Height != properties.BitmapHeight)
            {
                hr = BitmapFormatConverter.CreateScaler(input, properties.Width, properties.Height, out scaler);
                if (hr < 0) return hr;
                input = scaler;
            }

            Guid inputFormat;
            var getFormat = (delegate* unmanaged[Stdcall]<nint, Guid*, int>)(*(void***)input)[4];
            hr = getFormat(input, &inputFormat);
            if (hr < 0) return hr;
            if (SoftwareBitmap.FormatCode(inputFormat) != (int)properties.TextureFormat)
            {
                Guid outputFormat = properties.TextureFormat == MilPixelFormat.Bgr32Bpp
                    ? new("6fddc324-4e03-4bfe-b185-3d77768dc90e")
                    : new("6fddc324-4e03-4bfe-b185-3d77768dc910");
                hr = BitmapFormatConverter.Create(input, outputFormat, out converter);
                if (hr < 0) return hr;
                input = converter;
            }

            Direct3D9Factory.AddRef(input);
            source = input;
            return 0;
        }
        finally
        {
            Direct3D9Factory.Release(converter);
            Direct3D9Factory.Release(scaler);
            Direct3D9Factory.Release(wic);
        }
    }
}

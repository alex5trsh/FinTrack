using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public static class ChartColorService
    {
        private static readonly SKColor[] Colors = new SKColor[]
        {       
            new SKColor(150,0,24), 
            new SKColor(255,127,73), 
            new SKColor(255,207,72),
            new SKColor(109,174,129),
            new SKColor(102,153,204),
            new SKColor(128,62,117),
            new SKColor(246,118,142),
            new SKColor(95,158,160),
            new SKColor( 117,93,154),
            new SKColor( 59,89,152)
        };

        public static SolidColorPaint GetColor(int index)
        {
            var color = Colors[index % Colors.Length];
            return new SolidColorPaint(color);
        }
    }
}

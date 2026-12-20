using OpenCvSharp;
using System;
using System.Collections.Generic;
using SampleBase;
using SampleBase.Console;
using SampleBase.Interfaces;

namespace SamplesCore;

[SampleCategory(SampleCategory.ImgProc)]
public class PerspectiveTransformSample : ConsoleTestBase
{
    private readonly List<Point2f> point2Fs = [];

    private Point2f[] srcPoints = [new(0, 0), new(0, 0), new(0, 0), new(0, 0)];

    private readonly Point2f[] dstPoints = [new(0, 0), new(0, 480), new(640, 480), new(640, 0)];

    public override void RunTest(DisplayHelper display)
    {
        if (display.IsHeadless)
        {
            PrintWarning("Skipping: this sample requires interactively clicking 4 corner points with the mouse and cannot be meaningfully verified headlessly.");
            return;
        }

        using var originalImage = new Mat(ImagePath.SurfBoxinscene, ImreadModes.AnyColor);
        using var Window = new Window("result", originalImage);

        Cv2.SetMouseCallback(Window.Name, CallbackOpenCVAnnotate);
        Window.WaitKey();

        void CallbackOpenCVAnnotate(MouseEventTypes e, int x, int y, MouseEventFlags flags, IntPtr userdata)
        {
            if (e == MouseEventTypes.LButtonDown)
            {
                point2Fs.Add(new Point2f(x, y));
                if (point2Fs.Count == 4)
                {
                    srcPoints = point2Fs.ToArray();
                    using var matrix = Cv2.GetPerspectiveTransform(srcPoints, dstPoints);
                    using var dst = new Mat(new Size(640, 480), MatType.CV_8UC3);
                    Cv2.WarpPerspective(originalImage, dst, matrix, dst.Size());
                    using var dsts = new Window("dst", dst);
                    point2Fs.Clear();
                    Window.WaitKey();
                }
            }
        }
    }
}

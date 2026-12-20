using System;
using System.Collections.Generic;
using OpenCvSharp;
using SampleBase.Console;
using SampleBase.Interfaces;

namespace SamplesCore;

/// <summary>
///
/// </summary>
[SampleCategory(SampleCategory.Core)]
sealed class SolveEquationSample : ConsoleTestBase
{
    public override void RunTest(DisplayHelper display)
    {
        ByMat();
        ByNormalArray();
    }

    /// <summary>
    /// Solve equation AX = Y
    /// </summary>
    private static void ByMat()
    {
        // x + y = 10
        // 2x + 3y = 26
        // (x=4, y=6)

        double[,] av = {{1, 1},
                          {2, 3}};
        double[] yv = [10, 26];

        using var a = Mat.WrapPixelData(2, 2, MatType.CV_64FC1, av);
        using var y = Mat.WrapPixelData(2, 1, MatType.CV_64FC1, yv);
        using var x = new Mat();

        Cv2.Solve(a, y, x, DecompTypes.LU);

        Console.WriteLine("ByMat:");
        Console.WriteLine($"X1 = {x.At<double>(0)}, X2 = {x.At<double>(1)}");
    }

    /// <summary>
    /// Solve equation AX = Y
    /// </summary>
    private static void ByNormalArray()
    {
        // x + y = 10
        // 2x + 3y = 26
        // (x=4, y=6)

        double[,] a = {{1, 1},
                          {2, 3}};

        double[] y = [10, 26];

        using var x = new Mat();

        Cv2.Solve(
            InputArray.Create(a), InputArray.Create(y),
            x,
            DecompTypes.LU);
        x.GetArray(out double[] xArr);

        Console.WriteLine("ByNormalArray:");
        Console.WriteLine($"X1 = {xArr[0]}, X2 = {xArr[1]}");
    }
}

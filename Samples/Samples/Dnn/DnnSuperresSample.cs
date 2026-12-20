using OpenCvSharp;
using OpenCvSharp.DnnSuperres;
using SampleBase;
using SampleBase.Console;
using SampleBase.Interfaces;

namespace SamplesCore;

[SampleCategory(SampleCategory.Dnn)]
sealed class DnnSuperresSample : ConsoleTestBase
{
    // https://github.com/opencv/opencv_extra/blob/5.1.0/testdata/cv/dnn_superres/FSRCNN_x3.onnx
    private const string ModelFileName = "Data/Model/FSRCNN_x3.onnx";

    public override void RunTest(DisplayHelper display)
    {
        using var dnn = new DnnSuperResImpl("fsrcnn", 3);
        dnn.ReadModel(ModelFileName);

        using var src = new Mat(ImagePath.Mandrill, ImreadModes.Color);
        using var dst = new Mat();
        dnn.Upsample(src, dst);

        display.Show(("src", src), ("dst0", dst));
    }
}

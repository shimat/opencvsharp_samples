using System.ComponentModel;
using System.Threading;

using OpenCvSharp;
using OpenCvSharp.WpfExtensions;

namespace VideoCaptureWPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object? sender, System.Windows.RoutedEventArgs e)
    {
        Loaded -= MainWindow_Loaded;
        var worker = new BackgroundWorker { WorkerSupportsCancellation = true };
        void CancelCapture(object? sender, System.EventArgs args) => worker.CancelAsync();

        Closed += CancelCapture;
        worker.DoWork += Worker_DoWork;
        worker.RunWorkerCompleted += (_, args) =>
        {
            Closed -= CancelCapture;
            worker.Dispose();
            if (args.Error != null && IsVisible)
                Close();
        };
        worker.RunWorkerAsync();
    }

    private void Worker_DoWork(object? sender, DoWorkEventArgs e)
    {
        if (sender is not BackgroundWorker worker)
            return;

        using var capture = new VideoCapture(0, VideoCaptureAPIs.ANY);
        if (!capture.IsOpened())
        {
            Dispatcher.Invoke(Close);
            return;
        }

        using var cascadeClassifier = new CascadeClassifier("haarcascade_frontalface_default.xml");
        while (!worker.CancellationPending)
        {
            using var frameMat = capture.RetrieveMat();
            if (frameMat.Empty())
                break;

            var rects = cascadeClassifier.DetectMultiScale(frameMat, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(30, 30));

            foreach (var rect in rects)
            {
                Cv2.Rectangle(frameMat, rect, Scalar.Red);
            }

            // Must create and use WriteableBitmap in the same thread(UI Thread).
            Dispatcher.Invoke(() =>
            {
                FrameImage.Source = frameMat.ToWriteableBitmap();
            });

            Thread.Sleep(30);
        }
    }
}

using System;

namespace Samples.Windows;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var sample = new MatToWriteableBitmap();

        sample.Run();
    }
}

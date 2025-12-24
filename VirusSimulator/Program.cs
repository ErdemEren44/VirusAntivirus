// Bu proje eğitim amaçlıdır.
// Gerçek zararlı yazılım içermez.
// CPU ve RAM kullanımı simülasyon olarak modellenmiştir.
using System;
using System.Windows.Forms;

namespace VirusSimulator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}


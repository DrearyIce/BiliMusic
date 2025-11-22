using LibAudioVisualizer;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiliMusic.Models.MiniMode
{

    class AudioCapture
    {
        WasapiCapture _capture;
        Visualizer _visualizer;
        ArrayPool<double> _doubleArrayPool;
        ArrayPool<Point> _pointArrayPool;

        public void init()
        {
            _capture = new WasapiLoopbackCapture();
            _visualizer = new Visualizer(512);
            _doubleArrayPool = ArrayPool<double>.Create();
            _pointArrayPool = ArrayPool<Point>.Create();

            _capture.WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(8192, 1);
            _capture.DataAvailable += CaptureDataAvailable;
            _capture.StartRecording();
        }

        private void CaptureDataAvailable(object? sender, WaveInEventArgs e)
        {
            int len = e.BytesRecorded / 4;
            double[] result = _doubleArrayPool.Rent(len);

            for (int i = 0; i < len; i++)
                result[i] = BitConverter.ToSingle(e.Buffer, i * 4);

            _visualizer.PushSampleData(result, len);

            _doubleArrayPool.Return(result);
        }

        public double GetAu()
        {
            var spectrumData = _visualizer.GetSpectrumData();
            if (spectrumData == null)
                return 0;

            double[] AuArea = Visualizer.TakeSpectrumOfFrequency(spectrumData, _capture.WaveFormat.SampleRate, 25000);
            double au = AuArea.Average() * 100;
                return au;
        }
    }
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForbiddenWords.Models;

namespace ForbiddenWords
{
    public class ScannerService
    {
        public ConcurrentBag<ScanResult> Results = new();

        private CancellationTokenSource? _cts;
        private ManualResetEventSlim _pauseEvent = new(true);

        public async Task StartAsync(string[] words, string output, Action<int> progress)
        {
            _cts = new CancellationTokenSource();

            var drives = DriveInfo.GetDrives().Where(d => d.IsReady);

            await Task.Run(() =>
            {
                Parallel.ForEach(drives, new ParallelOptions
                {
                    CancellationToken = _cts.Token,
                    MaxDegreeOfParallelism = Environment.ProcessorCount
                },
                drive =>
                {
                    ScanDirectory(drive.RootDirectory.FullName, words, output, progress);
                });
            });
        }

        private void ScanDirectory(string path, string[] words, string output, Action<int> progress)
        {
            try
            {
                foreach (var file in Directory.GetFiles(path))
                {
                    _pauseEvent.Wait();

                    var result = FileProcessor.Process(file, words, output);
                    if (result != null)
                    {
                        Results.Add(result);
                        progress?.Invoke(1);
                    }
                }

                foreach (var dir in Directory.GetDirectories(path))
                    ScanDirectory(dir, words, output, progress!);
            }
            catch { }
        }

        public void Pause() => _pauseEvent.Reset();
        public void Resume() => _pauseEvent.Set();
        public void Stop() => _cts?.Cancel();
    }
}

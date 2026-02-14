using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForbiddenWords.Models;

namespace ForbiddenWords
{
    public class ReportBuilder
    {
        public static void Build(IEnumerable<ScanResult> results, string path)
        {
            using var writer = new StreamWriter(path);
            writer.WriteLine("SCAN REPORT");
            writer.WriteLine("===================");

            foreach (var r in results)
            {
                writer.WriteLine(r.FilePath);
                writer.WriteLine($"Size: {r.Size}");
                writer.WriteLine($"Replacements: {r.Replacements}");
                writer.WriteLine();
            }

            var top = results.OrderByDescending(r => r.Replacements).Take(10);

            writer.WriteLine("TOP 10 FILES:");
            foreach (var t in top)
                writer.WriteLine(t.FilePath);
        }
    }
}

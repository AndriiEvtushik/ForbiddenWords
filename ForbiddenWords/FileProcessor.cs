using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ForbiddenWords.Models;

namespace ForbiddenWords
{
    public class FileProcessor
    {
        static readonly string[] AllowedExtensions =
        {
            ".txt", ".log", ".csv", ".xml", ".json"
        };

        public static ScanResult? Process(string file, string[] forbiddenWords, string outputFolder)
        {
            if (!AllowedExtensions.Contains(Path.GetExtension(file),
                System.StringComparer.OrdinalIgnoreCase))
                return null;

            string content;
            try
            {
                using var reader = new StreamReader(file);
                content = reader.ReadToEnd();
            }
            catch
            {
                return null;
            }

            int total = 0;
            string modified = content;

            foreach (var word in forbiddenWords)
            {
                var matches = Regex.Matches(modified, Regex.Escape(word),
                    RegexOptions.IgnoreCase);

                total += matches.Count;

                modified = Regex.Replace(modified, Regex.Escape(word),
                    "*******", RegexOptions.IgnoreCase);
            }

            if (total == 0) return null;

            Directory.CreateDirectory(outputFolder);

            string destOriginal = Path.Combine(outputFolder, Path.GetFileName(file));
            File.Copy(file, destOriginal, true);

            string cleaned = Path.Combine(outputFolder,
                Path.GetFileNameWithoutExtension(file) + "_cleaned.txt");

            File.WriteAllText(cleaned, modified);

            return new ScanResult
            {
                FilePath = file,
                Size = new FileInfo(file).Length,
                Replacements = total
            };
        }
    }
}

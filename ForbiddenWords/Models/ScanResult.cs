using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForbiddenWords.Models
{
    public class ScanResult
    {
        public string? FilePath { get; set; }
        public long Size { get; set; }
        public int Replacements { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ypotify
{
    public class Track
    {
        public string Path { get; set; }
        public string Title { get; set; }
        public string Duration { get; set; }
        public int TotalSeconds { get; set; }
        public override string ToString()
        {
            return $"{Title}";
        }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AdventTests
{
    internal static class FileHelpers
    {
        public static string[] ReadFile(string path)
        {
            return File.ReadAllLines(path, Encoding.UTF8);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static unCHK.Module.DataStruct;

namespace unCHK.Module
{
    internal static class FileHandDataBase
    {
        public static readonly string UNKnowFile = "[UNKnowFile]";
        public static List<DataStruct.FileHand> fileHands = [];

        public static void Load(string path)
        {
            foreach (string line in File.ReadLines(path,Encoding.UTF8))
            {
                fileHands.Add(ParseLine(line));
            }
        }
        private static FileHand ParseLine(string line)
        {
            FileHand result;
            string[] parts = line.Split(',');
            if (parts.Length < 4)
                throw new FormatException($"格式错误：{line}");

            parts[2] = parts[2].Replace(" ", string.Empty);
            parts[3] = parts[3].Replace(" ", string.Empty);
            if (parts[2]==string.Empty)
            {
                parts[2] = new string('F', parts[3].Length);
            }

            result = new FileHand(
                parts[0],
                int.Parse(parts[1]),
                [.. Enumerable.Range(0, parts[2].Length / 2).Select(i => Convert.ToByte(parts[2].Substring(i * 2, 2), 16))],
                [.. Enumerable.Range(0, parts[3].Length / 2).Select(i => Convert.ToByte(parts[3].Substring(i * 2, 2), 16))]
            );
            return result;
        }
        public static string GetExtensionName(string file)
        {
            using FileStream fs = new(file, FileMode.Open, FileAccess.Read);
            foreach (var hand in fileHands)
            {
                fs.Seek(fs.Position, SeekOrigin.Begin);
                if (hand.Check(fs))
                {
                    return hand.extensionName;
                }
            }
            return FileHandDataBase.UNKnowFile;
        }
    }
}

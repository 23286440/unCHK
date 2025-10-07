using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unCHK.Module
{
    internal static class XOfficeFileTypeCheck
    {
        internal static string IsXOfficeFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return string.Empty;

            string[] entries = UnZip(filePath);
            if (!entries.Any(entry => entry.Equals("[Content_Types].xml",StringComparison.OrdinalIgnoreCase)))
                return string.Empty;

            if (entries.Any(entry => entry.StartsWith("word/",StringComparison.OrdinalIgnoreCase)))
                return "docx";
            else if (entries.Any(entry => entry.StartsWith("ppt/", StringComparison.OrdinalIgnoreCase)))
                return "pptx";
            else if (entries.Any(entry => entry.StartsWith("xl/", StringComparison.OrdinalIgnoreCase)))
                return "xlsx";
            else
                return string.Empty;
        }
        private static string[] UnZip(string filePath)
        {
            using ZipArchive zip = ZipFile.OpenRead(filePath);
            return [.. zip.Entries.Select(entry => entry.FullName)];
        }
    }
    internal static class OfficeFileTypeCheck
    {
        readonly static byte[] docFileFlag = Encoding.Unicode.GetBytes("WordDocument");
        readonly static byte[] pptFileFlag = Encoding.Unicode.GetBytes("PowerPoint Document");
        readonly static byte[] xlsFileFlag_1 = Encoding.Unicode.GetBytes("Workbook");
        readonly static byte[] xlsFileFlag_2 = Encoding.Unicode.GetBytes("Book");

        internal static string GetOfficeFileType(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return string.Empty;

            byte [] buffer = File.ReadAllBytes(filePath);
            if (buffer.Length < 512)
                return string.Empty;

            if (ContainsPattern(buffer.AsSpan(), docFileFlag))
                return "doc";
            else if (ContainsPattern(buffer.AsSpan(), pptFileFlag))
                return "ppt";
            else if (ContainsPattern(buffer.AsSpan(), xlsFileFlag_2) || ContainsPattern(buffer.AsSpan(), xlsFileFlag_1))
                return "xls";
            else
                return string.Empty;
        }

        private static bool ContainsPattern(Span<byte> data, ReadOnlySpan<byte> pattern)
        {
            if (data.Length < pattern.Length)
                return false;

            int end = data.Length - pattern.Length;
            for (int i = 0; i <= end; i++)
            {
                bool match = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (data[i + j] != pattern[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match)
                    return true;
            }
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unCHK.Module
{
    public static class DataStruct
    {
        internal readonly struct FileHand
        {
            public readonly string extensionName;
            private readonly int offset;
            private readonly byte[] control;
            private readonly byte[] hand;

            public FileHand(string extensionName, int offset, byte[] control, byte[] hand)
            {
                if (hand.Length > control.Length)
                    throw new ArgumentException("hand长度不能大于control长度");

                this.control = new byte[control.Length];
                this.hand = new byte[control.Length];
                this.offset = offset;

                control.CopyTo(this.control, 0);
                hand.CopyTo(this.hand, 0);
                this.extensionName = extensionName;
            }
            public bool Check(FileStream fs)
            {
                byte[] buffer = new byte[control.Length];

                fs.Seek(offset, SeekOrigin.Begin);
                if (fs.Read(buffer, 0, buffer.Length) < buffer.Length)
                    return false;

                for (int i = 0; i < control.Length; i++)
                {
                    if (hand[i] != (byte)(control[i] & buffer[i]))
                    {
                        return false;
                    }
                }
                return true;
            }
        }
    }
}

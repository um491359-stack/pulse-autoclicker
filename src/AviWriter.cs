// language: C#, file: AviWriter.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Minimal MJPEG AVI writer: RIFF/hdrl/avih/strh/strf + movi chunks + idx1 index.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Pulse
{
    public sealed class AviWriter : IDisposable
    {
        private FileStream fs;
        private BinaryWriter bw;
        private readonly List<long> offsets = new List<long>();
        private readonly List<int> sizes = new List<int>();
        private long riffPos, moviListPos, moviSizePos, avihFramesPos, strhLenPos, strhBufPos;
        private int fps;
        private long suggestedBuf;
        private bool closed;
        public string PathOut { get; private set; }
        public int FrameCount { get { return sizes.Count; } }

        public AviWriter(string path, int width, int height, int fps)
        {
            this.fps = fps; PathOut = path;
            fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
            bw = new BinaryWriter(fs, Encoding.ASCII);

            bw.Write(CC("RIFF")); riffPos = fs.Position; bw.Write((uint)0); bw.Write(CC("AVI "));
            bw.Write(CC("LIST")); moviSizePos = fs.Position; bw.Write((uint)0); bw.Write(CC("hdrl"));
            bw.Write(CC("avih")); bw.Write((uint)56);
            bw.Write((uint)(1000000 / fps));
            bw.Write((uint)(width * height * 3 / fps));
            bw.Write((uint)0);
            bw.Write((uint)0x110);
            avihFramesPos = fs.Position; bw.Write((uint)0);
            bw.Write((uint)0);
            bw.Write((uint)1);
            bw.Write((uint)0);
            bw.Write((uint)width); bw.Write((uint)height);
            bw.Write((uint)0); bw.Write((uint)0); bw.Write((uint)0); bw.Write((uint)0);

            bw.Write(CC("LIST")); long strlSizePos = fs.Position; bw.Write((uint)0); bw.Write(CC("strl"));
            bw.Write(CC("strh")); bw.Write((uint)56);
            bw.Write(CC("vids")); bw.Write(CC("MJPG"));
            bw.Write((uint)0); bw.Write((ushort)0); bw.Write((ushort)0);
            bw.Write((uint)0);
            bw.Write((uint)1);
            bw.Write((uint)fps);
            bw.Write((uint)0);
            strhLenPos = fs.Position; bw.Write((uint)0);
            strhBufPos = fs.Position; bw.Write((uint)0);
            bw.Write((uint)0xFFFFFFFF);
            bw.Write((uint)0);
            bw.Write((short)0); bw.Write((short)0); bw.Write((short)width); bw.Write((short)height);
            bw.Write(CC("strf")); bw.Write((uint)40);
            bw.Write((uint)40); bw.Write((int)width); bw.Write((int)height);
            bw.Write((short)1); bw.Write((short)24);
            bw.Write(CC("MJPG"));
            bw.Write((uint)(width * height * 3));
            bw.Write((int)0); bw.Write((int)0); bw.Write((uint)0); bw.Write((uint)0);
            long endStrl = fs.Position;
            fs.Position = strlSizePos; bw.Write((uint)(endStrl - strlSizePos - 4));
            fs.Position = endStrl;

            bw.Write(CC("LIST")); moviListPos = fs.Position; bw.Write((uint)0); bw.Write(CC("movi"));
        }

        public void AddFrame(byte[] jpeg)
        {
            if (closed) return;
            // idx1 offsets are relative to the 'movi' FourCC (moviListPos + 4)
            offsets.Add(fs.Position - (moviListPos + 4));
            sizes.Add(jpeg.Length);
            bw.Write(CC("00dc"));
            bw.Write((uint)jpeg.Length);
            bw.Write(jpeg);
            if ((jpeg.Length & 1) == 1) bw.Write((byte)0);
            if (jpeg.Length > suggestedBuf) suggestedBuf = jpeg.Length;
        }

        public void Close()
        {
            if (closed) return;
            closed = true;
            long moviEnd = fs.Position;
            uint moviSize = (uint)(moviEnd - (moviListPos + 4));
            fs.Position = moviListPos; bw.Write(moviSize);
            fs.Position = moviEnd;

            bw.Write(CC("idx1"));
            bw.Write((uint)(sizes.Count * 16));
            for (int i = 0; i < sizes.Count; i++)
            {
                bw.Write(CC("00dc"));
                bw.Write((uint)0x10);
                bw.Write((uint)offsets[i]);
                bw.Write((uint)sizes[i]);
            }
            long fileEnd = fs.Position;
            fs.Position = riffPos; bw.Write((uint)(fileEnd - riffPos - 8));
            fs.Position = moviSizePos; bw.Write(moviSize);
            fs.Position = avihFramesPos; bw.Write((uint)sizes.Count);
            fs.Position = strhLenPos; bw.Write((uint)sizes.Count);
            fs.Position = strhBufPos; bw.Write((uint)suggestedBuf);
            bw.Flush();
            fs.Close();
        }

        private static byte[] CC(string s)
        {
            byte[] b = new byte[4];
            for (int i = 0; i < 4; i++) b[i] = (byte)(i < s.Length ? s[i] : ' ');
            return b;
        }

        public void Dispose()
        {
            if (!closed) Close();
        }
    }
}

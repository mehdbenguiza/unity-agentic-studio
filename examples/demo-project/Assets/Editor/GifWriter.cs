using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AgenticDemo
{
    /// <summary>Minimal animated GIF89a encoder (global 256-colour popularity palette, LZW).</summary>
    public static class GifWriter
    {
        public static void Write(string path, List<Color32[]> frames, int w, int h, List<int> delaysCs)
        {
            // Palette: popularity of 5-bit-per-channel colours over all frames.
            var counts = new int[32768];
            foreach (var f in frames)
                foreach (var c in f) counts[(c.r >> 3) << 10 | (c.g >> 3) << 5 | (c.b >> 3)]++;
            var idx = new List<int>();
            for (int i = 0; i < counts.Length; i++) if (counts[i] > 0) idx.Add(i);
            idx.Sort((a, b) => counts[b].CompareTo(counts[a]));
            int n = Mathf.Min(256, idx.Count);
            var pal = new Color32[256];
            for (int i = 0; i < n; i++)
            {
                int k = idx[i];
                pal[i] = new Color32((byte)(((k >> 10) & 31) * 255 / 31), (byte)(((k >> 5) & 31) * 255 / 31), (byte)((k & 31) * 255 / 31), 255);
            }
            // 15-bit lookup to nearest palette entry.
            var lut = new byte[32768];
            for (int k = 0; k < 32768; k++)
            {
                int r = ((k >> 10) & 31) * 255 / 31, g = ((k >> 5) & 31) * 255 / 31, b = (k & 31) * 255 / 31;
                int best = 0, bd = int.MaxValue;
                for (int i = 0; i < n; i++)
                {
                    int dr = r - pal[i].r, dg = g - pal[i].g, db = b - pal[i].b;
                    int d = dr * dr * 3 + dg * dg * 4 + db * db * 2;
                    if (d < bd) { bd = d; best = i; }
                }
                lut[k] = (byte)best;
            }

            using var fs = new FileStream(path, FileMode.Create);
            using var bw = new BinaryWriter(fs);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));
            bw.Write((ushort)w); bw.Write((ushort)h);
            bw.Write((byte)0xF7); bw.Write((byte)0); bw.Write((byte)0);   // global table, 8 bpp
            for (int i = 0; i < 256; i++) { bw.Write(pal[i].r); bw.Write(pal[i].g); bw.Write(pal[i].b); }
            // Loop forever.
            bw.Write(new byte[] { 0x21, 0xFF, 0x0B });
            bw.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));
            bw.Write(new byte[] { 0x03, 0x01, 0x00, 0x00, 0x00 });

            var pix = new byte[w * h];
            for (int fi = 0; fi < frames.Count; fi++)
            {
                var f = frames[fi];
                // Unity rows are bottom-up; GIF rows are top-down.
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        var c = f[(h - 1 - y) * w + x];
                        pix[y * w + x] = lut[(c.r >> 3) << 10 | (c.g >> 3) << 5 | (c.b >> 3)];
                    }
                bw.Write(new byte[] { 0x21, 0xF9, 0x04, 0x04 });            // GCE, dispose: none
                bw.Write((ushort)delaysCs[fi]); bw.Write((byte)0); bw.Write((byte)0);
                bw.Write((byte)0x2C); bw.Write((ushort)0); bw.Write((ushort)0);
                bw.Write((ushort)w); bw.Write((ushort)h); bw.Write((byte)0);
                Lzw(bw, pix, 8);
            }
            bw.Write((byte)0x3B);
        }


        private static void Lzw(BinaryWriter bw, byte[] data, int minCode)
        {
            bw.Write((byte)minCode);
            int clear = 1 << minCode, eoi = clear + 1;
            var dict = new Dictionary<int, int>(8192);
            int codeSize = minCode + 1, next = eoi + 1;
            var block = new List<byte>(255);
            int bitBuf = 0, bitCount = 0;

            void Emit(int code)
            {
                bitBuf |= code << bitCount; bitCount += codeSize;
                while (bitCount >= 8)
                {
                    block.Add((byte)(bitBuf & 0xFF)); bitBuf >>= 8; bitCount -= 8;
                    if (block.Count == 255) { bw.Write((byte)255); bw.Write(block.ToArray()); block.Clear(); }
                }
            }

            Emit(clear);
            int prefix = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                int k = data[i];
                int key = (prefix << 8) | k;
                if (dict.TryGetValue(key, out int code)) { prefix = code; continue; }
                Emit(prefix);
                if (next < 4096)
                {
                    dict[key] = next++;
                    if (next > (1 << codeSize) && codeSize < 12) codeSize++;
                }
                else
                {
                    Emit(clear);
                    dict.Clear(); codeSize = minCode + 1; next = eoi + 1;
                }
                prefix = k;
            }
            Emit(prefix);
            Emit(eoi);
            if (bitCount > 0) block.Add((byte)(bitBuf & 0xFF));
            if (block.Count > 0) { bw.Write((byte)block.Count); bw.Write(block.ToArray()); }
            bw.Write((byte)0);
        }
    }
}

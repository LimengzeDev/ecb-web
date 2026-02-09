using System;

namespace System.IO.Compression
{
	// Token: 0x0200042F RID: 1071
	internal class GZipFormatter : IFileFormatWriter
	{
		// Token: 0x06002822 RID: 10274 RVA: 0x000B81E3 File Offset: 0x000B63E3
		internal GZipFormatter() : this(3)
		{
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x000B81EC File Offset: 0x000B63EC
		internal GZipFormatter(int compressionLevel)
		{
			if (compressionLevel == 10)
			{
				this.headerBytes[8] = 2;
			}
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x000B821A File Offset: 0x000B641A
		public byte[] GetHeader()
		{
			return this.headerBytes;
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x000B8224 File Offset: 0x000B6424
		public void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy)
		{
			this._crc32 = Crc32Helper.UpdateCrc32(this._crc32, buffer, offset, bytesToCopy);
			long num = this._inputStreamSizeModulo + (long)((ulong)bytesToCopy);
			if (num >= 4294967296L)
			{
				num %= 4294967296L;
			}
			this._inputStreamSizeModulo = num;
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x000B8270 File Offset: 0x000B6470
		public byte[] GetFooter()
		{
			byte[] array = new byte[8];
			this.WriteUInt32(array, this._crc32, 0);
			this.WriteUInt32(array, (uint)this._inputStreamSizeModulo, 4);
			return array;
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x000B82A2 File Offset: 0x000B64A2
		internal void WriteUInt32(byte[] b, uint value, int startIndex)
		{
			b[startIndex] = (byte)value;
			b[startIndex + 1] = (byte)(value >> 8);
			b[startIndex + 2] = (byte)(value >> 16);
			b[startIndex + 3] = (byte)(value >> 24);
		}

		// Token: 0x040021C8 RID: 8648
		private byte[] headerBytes = new byte[]
		{
			31,
			139,
			8,
			0,
			0,
			0,
			0,
			0,
			4,
			0
		};

		// Token: 0x040021C9 RID: 8649
		private uint _crc32;

		// Token: 0x040021CA RID: 8650
		private long _inputStreamSizeModulo;
	}
}

using System;
using System.IO;
using System.Security.Cryptography;

namespace ICSharpCode.SharpZipLib.Zip.Compression.Streams
{
	// Token: 0x02000039 RID: 57
	public class InflaterInputBuffer
	{
		// Token: 0x06000241 RID: 577 RVA: 0x0000D06C File Offset: 0x0000C06C
		public InflaterInputBuffer(Stream stream) : this(stream, 4096)
		{
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000D088 File Offset: 0x0000C088
		public InflaterInputBuffer(Stream stream, int bufferSize)
		{
			this.inputStream = stream;
			if (bufferSize < 1024)
			{
				bufferSize = 1024;
			}
			this.rawData = new byte[bufferSize];
			this.clearText = this.rawData;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000D0CC File Offset: 0x0000C0CC
		public int RawLength
		{
			get
			{
				return this.rawLength;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000D0E0 File Offset: 0x0000C0E0
		public byte[] RawData
		{
			get
			{
				return this.rawData;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000D0F4 File Offset: 0x0000C0F4
		public int ClearTextLength
		{
			get
			{
				return this.clearTextLength;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000D108 File Offset: 0x0000C108
		public byte[] ClearText
		{
			get
			{
				return this.clearText;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000D11C File Offset: 0x0000C11C
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000D130 File Offset: 0x0000C130
		public int Available
		{
			get
			{
				return this.available;
			}
			set
			{
				this.available = value;
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000D144 File Offset: 0x0000C144
		public void SetInflaterInput(Inflater inflater)
		{
			if (this.available > 0)
			{
				inflater.SetInput(this.clearText, this.clearTextLength - this.available, this.available);
				this.available = 0;
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000D180 File Offset: 0x0000C180
		public void Fill()
		{
			this.rawLength = 0;
			int num;
			for (int i = this.rawData.Length; i > 0; i -= num)
			{
				num = this.inputStream.Read(this.rawData, this.rawLength, i);
				if (num <= 0)
				{
					break;
				}
				this.rawLength += num;
			}
			if (this.cryptoTransform != null)
			{
				this.clearTextLength = this.cryptoTransform.TransformBlock(this.rawData, 0, this.rawLength, this.clearText, 0);
			}
			else
			{
				this.clearTextLength = this.rawLength;
			}
			this.available = this.clearTextLength;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000D21C File Offset: 0x0000C21C
		public int ReadRawBuffer(byte[] buffer)
		{
			return this.ReadRawBuffer(buffer, 0, buffer.Length);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000D234 File Offset: 0x0000C234
		public int ReadRawBuffer(byte[] outBuffer, int offset, int length)
		{
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			int num = offset;
			int i = length;
			while (i > 0)
			{
				if (this.available <= 0)
				{
					this.Fill();
					if (this.available <= 0)
					{
						return 0;
					}
				}
				int num2 = Math.Min(i, this.available);
				Array.Copy(this.rawData, this.rawLength - this.available, outBuffer, num, num2);
				num += num2;
				i -= num2;
				this.available -= num2;
			}
			return length;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000D2B4 File Offset: 0x0000C2B4
		public int ReadClearTextBuffer(byte[] outBuffer, int offset, int length)
		{
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			int num = offset;
			int i = length;
			while (i > 0)
			{
				if (this.available <= 0)
				{
					this.Fill();
					if (this.available <= 0)
					{
						return 0;
					}
				}
				int num2 = Math.Min(i, this.available);
				Array.Copy(this.clearText, this.clearTextLength - this.available, outBuffer, num, num2);
				num += num2;
				i -= num2;
				this.available -= num2;
			}
			return length;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000D334 File Offset: 0x0000C334
		public int ReadLeByte()
		{
			if (this.available <= 0)
			{
				this.Fill();
				if (this.available <= 0)
				{
					throw new ZipException("EOF in header");
				}
			}
			byte result = this.rawData[this.rawLength - this.available];
			this.available--;
			return (int)result;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000D388 File Offset: 0x0000C388
		public int ReadLeShort()
		{
			return this.ReadLeByte() | this.ReadLeByte() << 8;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000D3A4 File Offset: 0x0000C3A4
		public int ReadLeInt()
		{
			return this.ReadLeShort() | this.ReadLeShort() << 16;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000D3C4 File Offset: 0x0000C3C4
		public long ReadLeLong()
		{
			return (long)((ulong)this.ReadLeInt() | (ulong)((ulong)((long)this.ReadLeInt()) << 32));
		}

		// Token: 0x17000083 RID: 131
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000D3E4 File Offset: 0x0000C3E4
		public ICryptoTransform CryptoTransform
		{
			set
			{
				this.cryptoTransform = value;
				if (this.cryptoTransform != null)
				{
					if (this.rawData == this.clearText)
					{
						if (this.internalClearText == null)
						{
							this.internalClearText = new byte[this.rawData.Length];
						}
						this.clearText = this.internalClearText;
					}
					this.clearTextLength = this.rawLength;
					if (this.available > 0)
					{
						this.cryptoTransform.TransformBlock(this.rawData, this.rawLength - this.available, this.available, this.clearText, this.rawLength - this.available);
						return;
					}
				}
				else
				{
					this.clearText = this.rawData;
					this.clearTextLength = this.rawLength;
				}
			}
		}

		// Token: 0x04000133 RID: 307
		private int rawLength;

		// Token: 0x04000134 RID: 308
		private byte[] rawData;

		// Token: 0x04000135 RID: 309
		private int clearTextLength;

		// Token: 0x04000136 RID: 310
		private byte[] clearText;

		// Token: 0x04000137 RID: 311
		private byte[] internalClearText;

		// Token: 0x04000138 RID: 312
		private int available;

		// Token: 0x04000139 RID: 313
		private ICryptoTransform cryptoTransform;

		// Token: 0x0400013A RID: 314
		private Stream inputStream;
	}
}

using System;
using System.IO;
using zlib;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000015 RID: 21
	internal class CompressedStream : Stream
	{
		// Token: 0x060000BC RID: 188 RVA: 0x000052D9 File Offset: 0x000042D9
		public CompressedStream(Stream baseStream)
		{
			this.baseStream = baseStream;
			this.localByte = new byte[1];
			this.cache = new MemoryStream();
			this.inBufferRef = new WeakReference(this.inBuffer, false);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005311 File Offset: 0x00004311
		public override bool CanRead
		{
			get
			{
				return this.baseStream.CanRead;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000531E File Offset: 0x0000431E
		public override bool CanWrite
		{
			get
			{
				return this.baseStream.CanWrite;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000532B File Offset: 0x0000432B
		public override bool CanSeek
		{
			get
			{
				return this.baseStream.CanSeek;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00005338 File Offset: 0x00004338
		public override long Length
		{
			get
			{
				return this.baseStream.Length;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005345 File Offset: 0x00004345
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00005352 File Offset: 0x00004352
		public override long Position
		{
			get
			{
				return this.baseStream.Position;
			}
			set
			{
				this.baseStream.Position = value;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005360 File Offset: 0x00004360
		public override void Close()
		{
			this.baseStream.Close();
			base.Close();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005373 File Offset: 0x00004373
		public override void SetLength(long value)
		{
			throw new NotSupportedException(Resources.CSNoSetLength);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000537F File Offset: 0x0000437F
		public override int ReadByte()
		{
			this.Read(this.localByte, 0, 1);
			return (int)this.localByte[0];
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005398 File Offset: 0x00004398
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Resources.BufferCannotBeNull);
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset", Resources.OffsetMustBeValid);
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException(Resources.BufferNotLargeEnough, "buffer");
			}
			if (this.inPos == this.maxInPos)
			{
				this.PrepareNextPacket();
			}
			int num = Math.Min(count, this.maxInPos - this.inPos);
			int num2;
			if (this.zInStream != null)
			{
				num2 = this.zInStream.read(buffer, offset, num);
			}
			else
			{
				num2 = this.baseStream.Read(buffer, offset, num);
			}
			this.inPos += num2;
			if (this.inPos == this.maxInPos)
			{
				this.zInStream = null;
				this.inBufferRef.Target = this.inBuffer;
				this.inBuffer = null;
			}
			return num2;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005478 File Offset: 0x00004478
		private void PrepareNextPacket()
		{
			byte b = (byte)this.baseStream.ReadByte();
			byte b2 = (byte)this.baseStream.ReadByte();
			byte b3 = (byte)this.baseStream.ReadByte();
			int num = (int)b + ((int)b2 << 8) + ((int)b3 << 16);
			this.baseStream.ReadByte();
			int num2 = this.baseStream.ReadByte() + (this.baseStream.ReadByte() << 8) + (this.baseStream.ReadByte() << 16);
			if (num2 == 0)
			{
				num2 = num;
				this.zInStream = null;
			}
			else
			{
				this.ReadNextPacket(num);
				MemoryStream in_Renamed = new MemoryStream(this.inBuffer);
				this.zInStream = new ZInputStream(in_Renamed);
				this.zInStream.maxInput = (long)num;
			}
			this.inPos = 0;
			this.maxInPos = num2;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000553C File Offset: 0x0000453C
		private void ReadNextPacket(int len)
		{
			this.inBuffer = (byte[])this.inBufferRef.Target;
			if (this.inBuffer == null || this.inBuffer.Length < len)
			{
				this.inBuffer = new byte[len];
			}
			int num = 0;
			int num2;
			for (int i = len; i > 0; i -= num2)
			{
				num2 = this.baseStream.Read(this.inBuffer, num, i);
				num += num2;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000055A4 File Offset: 0x000045A4
		private MemoryStream CompressCache()
		{
			if (this.cache.Length < 50L)
			{
				return null;
			}
			byte[] buffer = this.cache.GetBuffer();
			MemoryStream memoryStream = new MemoryStream();
			ZOutputStream zoutputStream = new ZOutputStream(memoryStream, -1);
			zoutputStream.Write(buffer, 0, (int)this.cache.Length);
			zoutputStream.finish();
			if (memoryStream.Length >= this.cache.Length)
			{
				return null;
			}
			return memoryStream;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005610 File Offset: 0x00004610
		private void CompressAndSendCache()
		{
			byte[] buffer = this.cache.GetBuffer();
			byte value = buffer[3];
			buffer[3] = 0;
			MemoryStream memoryStream = this.CompressCache();
			long length;
			long num;
			if (memoryStream == null)
			{
				length = this.cache.Length;
				num = 0L;
			}
			else
			{
				length = memoryStream.Length;
				num = this.cache.Length;
			}
			this.baseStream.WriteByte((byte)(length & 255L));
			this.baseStream.WriteByte((byte)(length >> 8 & 255L));
			this.baseStream.WriteByte((byte)(length >> 16 & 255L));
			this.baseStream.WriteByte(value);
			this.baseStream.WriteByte((byte)(num & 255L));
			this.baseStream.WriteByte((byte)(num >> 8 & 255L));
			this.baseStream.WriteByte((byte)(num >> 16 & 255L));
			if (memoryStream == null)
			{
				this.baseStream.Write(buffer, 0, (int)this.cache.Length);
			}
			else
			{
				byte[] buffer2 = memoryStream.GetBuffer();
				this.baseStream.Write(buffer2, 0, (int)memoryStream.Length);
			}
			this.baseStream.Flush();
			this.cache.SetLength(0L);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005746 File Offset: 0x00004746
		public override void Flush()
		{
			if (!this.InputDone())
			{
				return;
			}
			this.CompressAndSendCache();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005758 File Offset: 0x00004758
		private bool InputDone()
		{
			if (this.cache.Length < 4L)
			{
				return false;
			}
			byte[] buffer = this.cache.GetBuffer();
			int num = (int)buffer[0] + ((int)buffer[1] << 8) + ((int)buffer[2] << 16);
			return this.cache.Length >= (long)(num + 4);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000057A7 File Offset: 0x000047A7
		public override void WriteByte(byte value)
		{
			this.cache.WriteByte(value);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000057B5 File Offset: 0x000047B5
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.cache.Write(buffer, offset, count);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000057C5 File Offset: 0x000047C5
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.baseStream.Seek(offset, origin);
		}

		// Token: 0x040000E3 RID: 227
		private Stream baseStream;

		// Token: 0x040000E4 RID: 228
		private MemoryStream cache;

		// Token: 0x040000E5 RID: 229
		private byte[] localByte;

		// Token: 0x040000E6 RID: 230
		private byte[] inBuffer;

		// Token: 0x040000E7 RID: 231
		private WeakReference inBufferRef;

		// Token: 0x040000E8 RID: 232
		private int inPos;

		// Token: 0x040000E9 RID: 233
		private int maxInPos;

		// Token: 0x040000EA RID: 234
		private ZInputStream zInStream;
	}
}

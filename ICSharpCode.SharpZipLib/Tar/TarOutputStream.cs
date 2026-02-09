using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x02000038 RID: 56
	public class TarOutputStream : Stream
	{
		// Token: 0x06000228 RID: 552 RVA: 0x0000CA10 File Offset: 0x0000BA10
		public TarOutputStream(Stream outputStream) : this(outputStream, 20)
		{
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000CA28 File Offset: 0x0000BA28
		public TarOutputStream(Stream outputStream, int blockFactor)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			this.outputStream = outputStream;
			this.buffer = TarBuffer.CreateOutputTarBuffer(outputStream, blockFactor);
			this.assemblyBuffer = new byte[512];
			this.blockBuffer = new byte[512];
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000CA80 File Offset: 0x0000BA80
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000CA98 File Offset: 0x0000BA98
		public bool IsStreamOwner
		{
			get
			{
				return this.buffer.IsStreamOwner;
			}
			set
			{
				this.buffer.IsStreamOwner = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000CAB4 File Offset: 0x0000BAB4
		public override bool CanRead
		{
			get
			{
				return this.outputStream.CanRead;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000CACC File Offset: 0x0000BACC
		public override bool CanSeek
		{
			get
			{
				return this.outputStream.CanSeek;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000CAE4 File Offset: 0x0000BAE4
		public override bool CanWrite
		{
			get
			{
				return this.outputStream.CanWrite;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000CAFC File Offset: 0x0000BAFC
		public override long Length
		{
			get
			{
				return this.outputStream.Length;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000CB14 File Offset: 0x0000BB14
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000CB2C File Offset: 0x0000BB2C
		public override long Position
		{
			get
			{
				return this.outputStream.Position;
			}
			set
			{
				this.outputStream.Position = value;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000CB48 File Offset: 0x0000BB48
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.outputStream.Seek(offset, origin);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000CB64 File Offset: 0x0000BB64
		public override void SetLength(long value)
		{
			this.outputStream.SetLength(value);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000CB80 File Offset: 0x0000BB80
		public override int ReadByte()
		{
			return this.outputStream.ReadByte();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000CB98 File Offset: 0x0000BB98
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.outputStream.Read(buffer, offset, count);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000CBB4 File Offset: 0x0000BBB4
		public override void Flush()
		{
			this.outputStream.Flush();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000CBCC File Offset: 0x0000BBCC
		public void Finish()
		{
			if (this.IsEntryOpen)
			{
				this.CloseEntry();
			}
			this.WriteEofBlock();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000CBF0 File Offset: 0x0000BBF0
		public override void Close()
		{
			if (!this.isClosed)
			{
				this.isClosed = true;
				this.Finish();
				this.buffer.Close();
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000CC20 File Offset: 0x0000BC20
		public int RecordSize
		{
			get
			{
				return this.buffer.RecordSize;
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000CC38 File Offset: 0x0000BC38
		[Obsolete("Use RecordSize property instead")]
		public int GetRecordSize()
		{
			return this.buffer.RecordSize;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000CC50 File Offset: 0x0000BC50
		private bool IsEntryOpen
		{
			get
			{
				return this.currBytes < this.currSize;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000CC6C File Offset: 0x0000BC6C
		public void PutNextEntry(TarEntry entry)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			if (entry.TarHeader.Name.Length >= 100)
			{
				TarHeader tarHeader = new TarHeader();
				tarHeader.TypeFlag = 76;
				tarHeader.Name += "././@LongLink";
				tarHeader.UserId = 0;
				tarHeader.GroupId = 0;
				tarHeader.GroupName = "";
				tarHeader.UserName = "";
				tarHeader.LinkName = "";
				tarHeader.Size = (long)entry.TarHeader.Name.Length;
				tarHeader.WriteHeader(this.blockBuffer);
				this.buffer.WriteBlock(this.blockBuffer);
				int i = 0;
				while (i < entry.TarHeader.Name.Length)
				{
					Array.Clear(this.blockBuffer, 0, this.blockBuffer.Length);
					TarHeader.GetAsciiBytes(entry.TarHeader.Name, i, this.blockBuffer, 0, 512);
					i += 512;
					this.buffer.WriteBlock(this.blockBuffer);
				}
			}
			entry.WriteEntryHeader(this.blockBuffer);
			this.buffer.WriteBlock(this.blockBuffer);
			this.currBytes = 0L;
			this.currSize = (entry.IsDirectory ? 0L : entry.Size);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000CDC4 File Offset: 0x0000BDC4
		public void CloseEntry()
		{
			if (this.assemblyBufferLength > 0)
			{
				Array.Clear(this.assemblyBuffer, this.assemblyBufferLength, this.assemblyBuffer.Length - this.assemblyBufferLength);
				this.buffer.WriteBlock(this.assemblyBuffer);
				this.currBytes += (long)this.assemblyBufferLength;
				this.assemblyBufferLength = 0;
			}
			if (this.currBytes < this.currSize)
			{
				string message = string.Format("Entry closed at '{0}' before the '{1}' bytes specified in the header were written", this.currBytes, this.currSize);
				throw new TarException(message);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000CE5C File Offset: 0x0000BE5C
		public override void WriteByte(byte value)
		{
			this.Write(new byte[]
			{
				value
			}, 0, 1);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000CE80 File Offset: 0x0000BE80
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Cannot be negative");
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException("offset and count combination is invalid");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "Cannot be negative");
			}
			if (this.currBytes + (long)count > this.currSize)
			{
				string message = string.Format("request to write '{0}' bytes exceeds size in header of '{1}' bytes", count, this.currSize);
				throw new ArgumentOutOfRangeException("count", message);
			}
			if (this.assemblyBufferLength > 0)
			{
				if (this.assemblyBufferLength + count >= this.blockBuffer.Length)
				{
					int num = this.blockBuffer.Length - this.assemblyBufferLength;
					Array.Copy(this.assemblyBuffer, 0, this.blockBuffer, 0, this.assemblyBufferLength);
					Array.Copy(buffer, offset, this.blockBuffer, this.assemblyBufferLength, num);
					this.buffer.WriteBlock(this.blockBuffer);
					this.currBytes += (long)this.blockBuffer.Length;
					offset += num;
					count -= num;
					this.assemblyBufferLength = 0;
				}
				else
				{
					Array.Copy(buffer, offset, this.assemblyBuffer, this.assemblyBufferLength, count);
					offset += count;
					this.assemblyBufferLength += count;
					count -= count;
				}
			}
			while (count > 0)
			{
				if (count < this.blockBuffer.Length)
				{
					Array.Copy(buffer, offset, this.assemblyBuffer, this.assemblyBufferLength, count);
					this.assemblyBufferLength += count;
					return;
				}
				this.buffer.WriteBlock(buffer, offset);
				int num2 = this.blockBuffer.Length;
				this.currBytes += (long)num2;
				count -= num2;
				offset += num2;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000D038 File Offset: 0x0000C038
		private void WriteEofBlock()
		{
			Array.Clear(this.blockBuffer, 0, this.blockBuffer.Length);
			this.buffer.WriteBlock(this.blockBuffer);
		}

		// Token: 0x0400012B RID: 299
		private long currBytes;

		// Token: 0x0400012C RID: 300
		private int assemblyBufferLength;

		// Token: 0x0400012D RID: 301
		private bool isClosed;

		// Token: 0x0400012E RID: 302
		protected long currSize;

		// Token: 0x0400012F RID: 303
		protected byte[] blockBuffer;

		// Token: 0x04000130 RID: 304
		protected byte[] assemblyBuffer;

		// Token: 0x04000131 RID: 305
		protected TarBuffer buffer;

		// Token: 0x04000132 RID: 306
		protected Stream outputStream;
	}
}

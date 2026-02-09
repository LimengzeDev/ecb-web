using System;
using System.IO;
using System.Text;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x02000035 RID: 53
	public class TarInputStream : Stream
	{
		// Token: 0x06000204 RID: 516 RVA: 0x0000C2EC File Offset: 0x0000B2EC
		public TarInputStream(Stream inputStream) : this(inputStream, 20)
		{
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000C304 File Offset: 0x0000B304
		public TarInputStream(Stream inputStream, int blockFactor)
		{
			this.inputStream = inputStream;
			this.tarBuffer = TarBuffer.CreateInputTarBuffer(inputStream, blockFactor);
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000C32C File Offset: 0x0000B32C
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000C344 File Offset: 0x0000B344
		public bool IsStreamOwner
		{
			get
			{
				return this.tarBuffer.IsStreamOwner;
			}
			set
			{
				this.tarBuffer.IsStreamOwner = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000C360 File Offset: 0x0000B360
		public override bool CanRead
		{
			get
			{
				return this.inputStream.CanRead;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000C378 File Offset: 0x0000B378
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000C388 File Offset: 0x0000B388
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000C398 File Offset: 0x0000B398
		public override long Length
		{
			get
			{
				return this.inputStream.Length;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C3B0 File Offset: 0x0000B3B0
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000C3C8 File Offset: 0x0000B3C8
		public override long Position
		{
			get
			{
				return this.inputStream.Position;
			}
			set
			{
				throw new NotSupportedException("TarInputStream Seek not supported");
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000C3E0 File Offset: 0x0000B3E0
		public override void Flush()
		{
			this.inputStream.Flush();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000C3F8 File Offset: 0x0000B3F8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("TarInputStream Seek not supported");
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000C410 File Offset: 0x0000B410
		public override void SetLength(long value)
		{
			throw new NotSupportedException("TarInputStream SetLength not supported");
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000C428 File Offset: 0x0000B428
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("TarInputStream Write not supported");
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000C440 File Offset: 0x0000B440
		public override void WriteByte(byte value)
		{
			throw new NotSupportedException("TarInputStream WriteByte not supported");
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000C458 File Offset: 0x0000B458
		public override int ReadByte()
		{
			byte[] array = new byte[1];
			int num = this.Read(array, 0, 1);
			if (num <= 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000C480 File Offset: 0x0000B480
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = 0;
			if (this.entryOffset >= this.entrySize)
			{
				return 0;
			}
			long num2 = (long)count;
			if (num2 + this.entryOffset > this.entrySize)
			{
				num2 = this.entrySize - this.entryOffset;
			}
			if (this.readBuffer != null)
			{
				int num3 = (num2 > (long)this.readBuffer.Length) ? this.readBuffer.Length : ((int)num2);
				Array.Copy(this.readBuffer, 0, buffer, offset, num3);
				if (num3 >= this.readBuffer.Length)
				{
					this.readBuffer = null;
				}
				else
				{
					int num4 = this.readBuffer.Length - num3;
					byte[] destinationArray = new byte[num4];
					Array.Copy(this.readBuffer, num3, destinationArray, 0, num4);
					this.readBuffer = destinationArray;
				}
				num += num3;
				num2 -= (long)num3;
				offset += num3;
			}
			while (num2 > 0L)
			{
				byte[] array = this.tarBuffer.ReadBlock();
				if (array == null)
				{
					throw new TarException("unexpected EOF with " + num2 + " bytes unread");
				}
				int num5 = (int)num2;
				int num6 = array.Length;
				if (num6 > num5)
				{
					Array.Copy(array, 0, buffer, offset, num5);
					this.readBuffer = new byte[num6 - num5];
					Array.Copy(array, num5, this.readBuffer, 0, num6 - num5);
				}
				else
				{
					num5 = num6;
					Array.Copy(array, 0, buffer, offset, num6);
				}
				num += num5;
				num2 -= (long)num5;
				offset += num5;
			}
			this.entryOffset += (long)num;
			return num;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000C5FC File Offset: 0x0000B5FC
		public override void Close()
		{
			this.tarBuffer.Close();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000C614 File Offset: 0x0000B614
		public void SetEntryFactory(TarInputStream.IEntryFactory factory)
		{
			this.entryFactory = factory;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000C628 File Offset: 0x0000B628
		public int RecordSize
		{
			get
			{
				return this.tarBuffer.RecordSize;
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000C640 File Offset: 0x0000B640
		[Obsolete("Use RecordSize property instead")]
		public int GetRecordSize()
		{
			return this.tarBuffer.RecordSize;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000C658 File Offset: 0x0000B658
		public long Available
		{
			get
			{
				return this.entrySize - this.entryOffset;
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000C674 File Offset: 0x0000B674
		public void Skip(long skipCount)
		{
			byte[] array = new byte[8192];
			int num2;
			for (long num = skipCount; num > 0L; num -= (long)num2)
			{
				int count = (num > (long)array.Length) ? array.Length : ((int)num);
				num2 = this.Read(array, 0, count);
				if (num2 == -1)
				{
					return;
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000C6B8 File Offset: 0x0000B6B8
		public bool IsMarkSupported
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000C6C8 File Offset: 0x0000B6C8
		public void Mark(int markLimit)
		{
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000C6D8 File Offset: 0x0000B6D8
		public void Reset()
		{
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000C6E8 File Offset: 0x0000B6E8
		public TarEntry GetNextEntry()
		{
			if (this.hasHitEOF)
			{
				return null;
			}
			if (this.currentEntry != null)
			{
				this.SkipToNextEntry();
			}
			byte[] array = this.tarBuffer.ReadBlock();
			if (array == null)
			{
				this.hasHitEOF = true;
			}
			else if (TarBuffer.IsEndOfArchiveBlock(array))
			{
				this.hasHitEOF = true;
			}
			if (this.hasHitEOF)
			{
				this.currentEntry = null;
			}
			else
			{
				try
				{
					TarHeader tarHeader = new TarHeader();
					tarHeader.ParseBuffer(array);
					if (!tarHeader.IsChecksumValid)
					{
						throw new TarException("Header checksum is invalid");
					}
					this.entryOffset = 0L;
					this.entrySize = tarHeader.Size;
					StringBuilder stringBuilder = null;
					if (tarHeader.TypeFlag == 76)
					{
						byte[] array2 = new byte[512];
						long num = this.entrySize;
						stringBuilder = new StringBuilder();
						while (num > 0L)
						{
							int num2 = this.Read(array2, 0, (num > (long)array2.Length) ? array2.Length : ((int)num));
							if (num2 == -1)
							{
								throw new InvalidHeaderException("Failed to read long name entry");
							}
							stringBuilder.Append(TarHeader.ParseName(array2, 0, num2).ToString());
							num -= (long)num2;
						}
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag == 103)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag == 120)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag == 86)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag != 48 && tarHeader.TypeFlag != 0 && tarHeader.TypeFlag != 53)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					if (this.entryFactory == null)
					{
						this.currentEntry = new TarEntry(array);
						if (stringBuilder != null)
						{
							this.currentEntry.Name = stringBuilder.ToString();
						}
					}
					else
					{
						this.currentEntry = this.entryFactory.CreateEntry(array);
					}
					this.entryOffset = 0L;
					this.entrySize = this.currentEntry.Size;
				}
				catch (InvalidHeaderException ex)
				{
					this.entrySize = 0L;
					this.entryOffset = 0L;
					this.currentEntry = null;
					string message = string.Format("Bad header in record {0} block {1} {2}", this.tarBuffer.CurrentRecord, this.tarBuffer.CurrentBlock, ex.Message);
					throw new InvalidHeaderException(message);
				}
			}
			return this.currentEntry;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000C95C File Offset: 0x0000B95C
		public void CopyEntryContents(Stream outputStream)
		{
			byte[] array = new byte[32768];
			for (;;)
			{
				int num = this.Read(array, 0, array.Length);
				if (num <= 0)
				{
					break;
				}
				outputStream.Write(array, 0, num);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000C990 File Offset: 0x0000B990
		private void SkipToNextEntry()
		{
			long num = this.entrySize - this.entryOffset;
			if (num > 0L)
			{
				this.Skip(num);
			}
			this.readBuffer = null;
		}

		// Token: 0x04000123 RID: 291
		protected bool hasHitEOF;

		// Token: 0x04000124 RID: 292
		protected long entrySize;

		// Token: 0x04000125 RID: 293
		protected long entryOffset;

		// Token: 0x04000126 RID: 294
		protected byte[] readBuffer;

		// Token: 0x04000127 RID: 295
		protected TarBuffer tarBuffer;

		// Token: 0x04000128 RID: 296
		private TarEntry currentEntry;

		// Token: 0x04000129 RID: 297
		protected TarInputStream.IEntryFactory entryFactory;

		// Token: 0x0400012A RID: 298
		private readonly Stream inputStream;

		// Token: 0x02000036 RID: 54
		public interface IEntryFactory
		{
			// Token: 0x06000221 RID: 545
			TarEntry CreateEntry(string name);

			// Token: 0x06000222 RID: 546
			TarEntry CreateEntryFromFile(string fileName);

			// Token: 0x06000223 RID: 547
			TarEntry CreateEntry(byte[] headerBuffer);
		}

		// Token: 0x02000037 RID: 55
		public class EntryFactoryAdapter : TarInputStream.IEntryFactory
		{
			// Token: 0x06000224 RID: 548 RVA: 0x0000C9C0 File Offset: 0x0000B9C0
			public TarEntry CreateEntry(string name)
			{
				return TarEntry.CreateTarEntry(name);
			}

			// Token: 0x06000225 RID: 549 RVA: 0x0000C9D4 File Offset: 0x0000B9D4
			public TarEntry CreateEntryFromFile(string fileName)
			{
				return TarEntry.CreateEntryFromFile(fileName);
			}

			// Token: 0x06000226 RID: 550 RVA: 0x0000C9E8 File Offset: 0x0000B9E8
			public TarEntry CreateEntry(byte[] headerBuffer)
			{
				return new TarEntry(headerBuffer);
			}
		}
	}
}

using System;
using System.IO;
using NPOI.HSSF.Record.Crypto;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A5 RID: 677
	public class RecordInputStream : Stream, ILittleEndianInput
	{
		// Token: 0x06001949 RID: 6473 RVA: 0x00059EBD File Offset: 0x000580BD
		public RecordInputStream(Stream in1) : this(in1, null, 0)
		{
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00059EC8 File Offset: 0x000580C8
		public RecordInputStream(Stream in1, Biff8EncryptionKey key, int initialOffset)
		{
			if (key == null)
			{
				this._dataInput = SimpleHeaderInput.GetLEI(in1);
				this._bhi = new SimpleHeaderInput(in1);
			}
			else
			{
				Biff8DecryptingStream biff8DecryptingStream = new Biff8DecryptingStream(in1, initialOffset, key);
				this._bhi = biff8DecryptingStream;
				this._dataInput = biff8DecryptingStream;
			}
			this._nextSid = this.ReadNextSid();
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00059F29 File Offset: 0x00058129
		public int Available()
		{
			return this.Remaining;
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00059F31 File Offset: 0x00058131
		public int Read()
		{
			this.CheckRecordPosition(1);
			this._currentDataOffset++;
			this.pos += 1L;
			return this._dataInput.ReadByte();
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00059F64 File Offset: 0x00058164
		private int ReadNextSid()
		{
			int num = this._bhi.Available();
			if (num < 4)
			{
				return -1;
			}
			int num2 = this._bhi.ReadRecordSID();
			if (num2 == -1)
			{
				throw new RecordFormatException("Found invalid sid (" + num2 + ")");
			}
			this._currentDataLength = -1;
			return num2;
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x00059FBA File Offset: 0x000581BA
		public short Sid
		{
			get
			{
				return (short)this._currentSid;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x00059FC3 File Offset: 0x000581C3
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x00059FCB File Offset: 0x000581CB
		public override long Position
		{
			get
			{
				return this.pos;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x00059FD2 File Offset: 0x000581D2
		public long CurrentLength
		{
			get
			{
				return (long)this._currentDataLength;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x00059FDB File Offset: 0x000581DB
		public int RecordOffset
		{
			get
			{
				return this._currentDataOffset;
			}
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00059FE3 File Offset: 0x000581E3
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x00059FEC File Offset: 0x000581EC
		public bool HasNextRecord
		{
			get
			{
				if (this._currentDataLength != -1 && this._currentDataLength != this._currentDataOffset)
				{
					throw new LeftoverDataException(this._currentSid, this.Remaining);
				}
				if (this._currentDataLength != -1)
				{
					this._nextSid = this.ReadNextSid();
				}
				return this._nextSid != -1;
			}
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0005A044 File Offset: 0x00058244
		public void NextRecord()
		{
			if (this._nextSid == -1)
			{
				throw new InvalidDataException("EOF - next record not available");
			}
			if (this._currentDataLength != -1)
			{
				throw new InvalidDataException("Cannot call nextRecord() without checking hasNextRecord() first");
			}
			this._currentSid = this._nextSid;
			this._currentDataOffset = 0;
			this._currentDataLength = this._bhi.ReadDataSize();
			this.pos += 2L;
			if (this._currentDataLength > 8224)
			{
				throw new RecordFormatException("The content of an excel record cannot exceed " + 8224 + " bytes");
			}
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0005A0D8 File Offset: 0x000582D8
		protected void CheckRecordPosition(int requiredByteCount)
		{
			int remaining = this.Remaining;
			if (remaining >= requiredByteCount)
			{
				return;
			}
			if (remaining == 0 && this.IsContinueNext)
			{
				this.NextRecord();
				return;
			}
			throw new RecordFormatException(string.Concat(new object[]
			{
				"Not enough data (",
				remaining,
				") to read requested (",
				requiredByteCount,
				") bytes"
			}));
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0005A13F File Offset: 0x0005833F
		public override int ReadByte()
		{
			this.CheckRecordPosition(1);
			this._currentDataOffset++;
			this.pos += 1L;
			return this._dataInput.ReadByte();
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0005A170 File Offset: 0x00058370
		public short ReadShort()
		{
			this.CheckRecordPosition(2);
			this._currentDataOffset += 2;
			this.pos += 2L;
			return this._dataInput.ReadShort();
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0005A1A1 File Offset: 0x000583A1
		public int ReadInt()
		{
			this.CheckRecordPosition(4);
			this._currentDataOffset += 4;
			this.pos += 4L;
			return this._dataInput.ReadInt();
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x0005A1D2 File Offset: 0x000583D2
		public long ReadLong()
		{
			this.CheckRecordPosition(8);
			this._currentDataOffset += 8;
			this.pos += 8L;
			return this._dataInput.ReadLong();
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x0005A204 File Offset: 0x00058404
		public int ReadUByte()
		{
			int num = this.ReadByte();
			if (num < 0)
			{
				num += 256;
			}
			return num;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0005A225 File Offset: 0x00058425
		public int ReadUShort()
		{
			this.CheckRecordPosition(2);
			this._currentDataOffset += 2;
			this.pos += 2L;
			return this._dataInput.ReadUShort();
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0005A258 File Offset: 0x00058458
		public double ReadDouble()
		{
			this.CheckRecordPosition(8);
			this._currentDataOffset += 8;
			long value = this._dataInput.ReadLong();
			double result = BitConverter.Int64BitsToDouble(value);
			this.pos += 8L;
			return result;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x0005A29D File Offset: 0x0005849D
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x0005A2AC File Offset: 0x000584AC
		public void ReadFully(byte[] buf, int off, int len)
		{
			int num = len;
			if (buf == null)
			{
				throw new ArgumentNullException();
			}
			if (off < 0 || len < 0 || len > buf.Length - off)
			{
				throw new IndexOutOfRangeException();
			}
			while (len > 0)
			{
				int num2 = Math.Min(this.Available(), len);
				if (num2 == 0)
				{
					if (!this.HasNextRecord)
					{
						throw new RecordFormatException(string.Concat(new object[]
						{
							"Can't read the remaining ",
							len,
							" bytes of the requested ",
							num,
							" bytes. No further record exists."
						}));
					}
					this.NextRecord();
					num2 = Math.Min(this.Available(), len);
				}
				this.CheckRecordPosition(num2);
				this._dataInput.ReadFully(buf, off, num2);
				this._currentDataOffset += num2;
				off += num2;
				len -= num2;
				this.pos += (long)num2;
			}
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0005A388 File Offset: 0x00058588
		public string ReadUnicodeLEString(int requestedLength)
		{
			return this.ReadStringCommon(requestedLength, false);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0005A392 File Offset: 0x00058592
		public string ReadCompressedUnicode(int requestedLength)
		{
			return this.ReadStringCommon(requestedLength, true);
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x0005A39C File Offset: 0x0005859C
		private string ReadStringCommon(int requestedLength, bool pIsCompressedEncoding)
		{
			if (requestedLength < 0 || requestedLength > 1048576)
			{
				throw new ArgumentException("Bad requested string length (" + requestedLength + ")");
			}
			char[] array = new char[requestedLength];
			bool flag = pIsCompressedEncoding;
			int i = 0;
			for (;;)
			{
				int j = flag ? this.Remaining : (this.Remaining / 2);
				if (requestedLength - i <= j)
				{
					break;
				}
				while (j > 0)
				{
					char c;
					if (flag)
					{
						c = (char)this.ReadUByte();
					}
					else
					{
						c = (char)this.ReadShort();
					}
					array[i] = c;
					i++;
					j--;
				}
				if (!this.IsContinueNext)
				{
					goto Block_8;
				}
				if (this.Remaining != 0)
				{
					goto Block_9;
				}
				this.NextRecord();
				byte b = (byte)this.ReadByte();
				flag = (b == 0);
			}
			while (i < requestedLength)
			{
				char c2;
				if (flag)
				{
					c2 = (char)this.ReadUByte();
				}
				else
				{
					c2 = (char)this.ReadShort();
				}
				array[i] = c2;
				i++;
			}
			return new string(array);
			Block_8:
			throw new RecordFormatException(string.Concat(new object[]
			{
				"Expected to find a ContinueRecord in order to read remaining ",
				requestedLength - i,
				" of ",
				requestedLength,
				" chars"
			}));
			Block_9:
			throw new RecordFormatException("Odd number of bytes(" + this.Remaining + ") left behind");
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0005A4DC File Offset: 0x000586DC
		public string ReadString()
		{
			int requestedLength = this.ReadUShort();
			byte b = (byte)this.ReadByte();
			return this.ReadStringCommon(requestedLength, b == 0);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0005A504 File Offset: 0x00058704
		public byte[] ReadRemainder()
		{
			int remaining = this.Remaining;
			if (remaining == 0)
			{
				return new byte[0];
			}
			byte[] array = new byte[remaining];
			this.ReadFully(array);
			return array;
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x0005A534 File Offset: 0x00058734
		public byte[] ReadAllContinuedRemainder()
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(16448))
			{
				for (;;)
				{
					byte[] array = this.ReadRemainder();
					memoryStream.Write(array, 0, array.Length);
					if (!this.IsContinueNext)
					{
						break;
					}
					this.NextRecord();
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x0005A594 File Offset: 0x00058794
		public int Remaining
		{
			get
			{
				if (this._currentDataLength == -1)
				{
					return 0;
				}
				return this._currentDataLength - this._currentDataOffset;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x0005A5AE File Offset: 0x000587AE
		public bool IsContinueNext
		{
			get
			{
				if (this._currentDataLength != -1 && this._currentDataOffset != this._currentDataLength)
				{
					throw new InvalidOperationException("Should never be called before end of current record");
				}
				return this.HasNextRecord && this._nextSid == 60;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0005A5E6 File Offset: 0x000587E6
		public override long Length
		{
			get
			{
				return (long)this._currentDataLength;
			}
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0005A5EF File Offset: 0x000587EF
		public override void SetLength(long value)
		{
			this._currentDataLength = (int)value;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0005A5F9 File Offset: 0x000587F9
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x0005A600 File Offset: 0x00058800
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x0005A603 File Offset: 0x00058803
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x0005A606 File Offset: 0x00058806
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x0005A609 File Offset: 0x00058809
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x0005A610 File Offset: 0x00058810
		public override int Read(byte[] b, int off, int len)
		{
			int num = Math.Min(len, this.Remaining);
			if (num == 0)
			{
				return 0;
			}
			this.ReadFully(b, off, num);
			return num;
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x0005A639 File Offset: 0x00058839
		public int GetNextSid()
		{
			return this._nextSid;
		}

		// Token: 0x04000EBE RID: 3774
		public const short MAX_RECORD_DATA_SIZE = 8224;

		// Token: 0x04000EBF RID: 3775
		private const int INVALID_SID_VALUE = -1;

		// Token: 0x04000EC0 RID: 3776
		private const int DATA_LEN_NEEDS_TO_BE_READ = -1;

		// Token: 0x04000EC1 RID: 3777
		protected int _currentSid;

		// Token: 0x04000EC2 RID: 3778
		protected int _currentDataLength = -1;

		// Token: 0x04000EC3 RID: 3779
		protected int _nextSid = -1;

		// Token: 0x04000EC4 RID: 3780
		private int _currentDataOffset;

		// Token: 0x04000EC5 RID: 3781
		private long pos;

		// Token: 0x04000EC6 RID: 3782
		private BiffHeaderInput _bhi;

		// Token: 0x04000EC7 RID: 3783
		private ILittleEndianInput _dataInput;
	}
}

using System;
using System.IO;
using NPOI.HSSF.Record.Crypto;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024B RID: 587
	public class RecordInputStream : Stream, LittleEndianInput
	{
		// Token: 0x06001588 RID: 5512 RVA: 0x0003A41D File Offset: 0x0003861D
		public RecordInputStream(Stream in1) : this(in1, null, 0)
		{
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0003A428 File Offset: 0x00038628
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

		// Token: 0x0600158A RID: 5514 RVA: 0x0003A499 File Offset: 0x00038699
		public int Available()
		{
			return this.Remaining;
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0003A4A1 File Offset: 0x000386A1
		public int Read()
		{
			this.CheckRecordPosition(1);
			this._currentDataOffset++;
			this.pos += 1L;
			return this._dataInput.ReadByte();
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0003A4D4 File Offset: 0x000386D4
		private int ReadNextSid()
		{
			int num = this._bhi.Available();
			if (num < EOFRecord.ENCODED_SIZE)
			{
				return RecordInputStream.INVALID_SID_VALUE;
			}
			int num2 = this._bhi.ReadRecordSID();
			if (num2 == RecordInputStream.INVALID_SID_VALUE)
			{
				throw new RecordFormatException("Found invalid sid (" + num2 + ")");
			}
			this._currentDataLength = RecordInputStream.DATA_LEN_NEEDS_TO_BE_READ;
			return num2;
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x0003A53A File Offset: 0x0003873A
		public short Sid
		{
			get
			{
				return (short)this._currentSid;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x0003A543 File Offset: 0x00038743
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x0003A54B File Offset: 0x0003874B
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

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x0003A552 File Offset: 0x00038752
		public long CurrentLength
		{
			get
			{
				return (long)this._currentDataLength;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001591 RID: 5521 RVA: 0x0003A55B File Offset: 0x0003875B
		public int RecordOffset
		{
			get
			{
				return this._currentDataOffset;
			}
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0003A563 File Offset: 0x00038763
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001593 RID: 5523 RVA: 0x0003A56C File Offset: 0x0003876C
		public bool HasNextRecord
		{
			get
			{
				if (this._currentDataLength != -1 && this._currentDataLength != this._currentDataOffset)
				{
					throw new LeftoverDataException(this._currentSid, this.Remaining);
				}
				if (this._currentDataLength != RecordInputStream.DATA_LEN_NEEDS_TO_BE_READ)
				{
					this._nextSid = this.ReadNextSid();
				}
				return this._nextSid != RecordInputStream.INVALID_SID_VALUE;
			}
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0003A5CC File Offset: 0x000387CC
		public void NextRecord()
		{
			if (this._nextSid == RecordInputStream.INVALID_SID_VALUE)
			{
				throw new InvalidDataException("EOF - next record not available");
			}
			if (this._currentDataLength != RecordInputStream.DATA_LEN_NEEDS_TO_BE_READ)
			{
				throw new InvalidDataException("Cannot call nextRecord() without checking hasNextRecord() first");
			}
			this._currentSid = this._nextSid;
			this._currentDataOffset = 0;
			this._currentDataLength = this._bhi.ReadDataSize();
			this.pos += 2L;
			if (this._currentDataLength > (int)RecordInputStream.MAX_RECORD_DATA_SIZE)
			{
				throw new RecordFormatException("The content of an excel record cannot exceed " + RecordInputStream.MAX_RECORD_DATA_SIZE + " bytes");
			}
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x0003A668 File Offset: 0x00038868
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

		// Token: 0x06001596 RID: 5526 RVA: 0x0003A6CF File Offset: 0x000388CF
		public override int ReadByte()
		{
			this.CheckRecordPosition(1);
			this._currentDataOffset++;
			this.pos += 1L;
			return this._dataInput.ReadByte();
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0003A700 File Offset: 0x00038900
		public short ReadShort()
		{
			this.CheckRecordPosition(2);
			this._currentDataOffset += 2;
			this.pos += 2L;
			return this._dataInput.ReadShort();
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0003A731 File Offset: 0x00038931
		public int ReadInt()
		{
			this.CheckRecordPosition(4);
			this._currentDataOffset += 4;
			this.pos += 4L;
			return this._dataInput.ReadInt();
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0003A762 File Offset: 0x00038962
		public long ReadLong()
		{
			this.CheckRecordPosition(8);
			this._currentDataOffset += 8;
			this.pos += 8L;
			return this._dataInput.ReadLong();
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0003A794 File Offset: 0x00038994
		public int ReadUByte()
		{
			int num = this.ReadByte();
			if (num < 0)
			{
				num += 256;
			}
			return num;
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0003A7B5 File Offset: 0x000389B5
		public int ReadUShort()
		{
			this.CheckRecordPosition(2);
			this._currentDataOffset += 2;
			this.pos += 2L;
			return this._dataInput.ReadUShort();
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0003A7E8 File Offset: 0x000389E8
		public double ReadDouble()
		{
			this.CheckRecordPosition(8);
			this._currentDataOffset += 8;
			long value = this._dataInput.ReadLong();
			double num = BitConverter.Int64BitsToDouble(value);
			if (double.IsNaN(num))
			{
				throw new Exception("Did not expect to read NaN");
			}
			this.pos += 8L;
			return num;
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0003A840 File Offset: 0x00038A40
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0003A84D File Offset: 0x00038A4D
		public void ReadFully(byte[] buf, int off, int len)
		{
			this.CheckRecordPosition(len);
			this._dataInput.ReadFully(buf, off, len);
			this._currentDataOffset += len;
			this.pos += (long)len;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0003A881 File Offset: 0x00038A81
		public string ReadUnicodeLEString(int requestedLength)
		{
			return this.ReadStringCommon(requestedLength, false);
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0003A88B File Offset: 0x00038A8B
		public string ReadCompressedUnicode(int requestedLength)
		{
			return this.ReadStringCommon(requestedLength, true);
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0003A898 File Offset: 0x00038A98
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

		// Token: 0x060015A2 RID: 5538 RVA: 0x0003A9D8 File Offset: 0x00038BD8
		public string ReadString()
		{
			int requestedLength = this.ReadUShort();
			byte b = (byte)this.ReadByte();
			return this.ReadStringCommon(requestedLength, b == 0);
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0003AA00 File Offset: 0x00038C00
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

		// Token: 0x060015A4 RID: 5540 RVA: 0x0003AA30 File Offset: 0x00038C30
		public byte[] ReadAllContinuedRemainder()
		{
			MemoryStream memoryStream = new MemoryStream((int)(2 * RecordInputStream.MAX_RECORD_DATA_SIZE));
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
			return memoryStream.ToArray();
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x0003AA72 File Offset: 0x00038C72
		public int Remaining
		{
			get
			{
				if (this._currentDataLength == RecordInputStream.DATA_LEN_NEEDS_TO_BE_READ)
				{
					return 0;
				}
				return this._currentDataLength - this._currentDataOffset;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0003AA90 File Offset: 0x00038C90
		public bool IsContinueNext
		{
			get
			{
				if (this._currentDataLength != RecordInputStream.DATA_LEN_NEEDS_TO_BE_READ && this._currentDataOffset != this._currentDataLength)
				{
					throw new InvalidOperationException("Should never be called before end of current record");
				}
				return this.HasNextRecord && this._nextSid == 60;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0003AACC File Offset: 0x00038CCC
		public override long Length
		{
			get
			{
				return (long)this._currentDataLength;
			}
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x0003AAD5 File Offset: 0x00038CD5
		public override void SetLength(long value)
		{
			this._currentDataLength = (int)value;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x0003AADF File Offset: 0x00038CDF
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x0003AAE6 File Offset: 0x00038CE6
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x0003AAE9 File Offset: 0x00038CE9
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x0003AAEC File Offset: 0x00038CEC
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0003AAEF File Offset: 0x00038CEF
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0003AAF6 File Offset: 0x00038CF6
		public override int Read(byte[] b, int off, int len)
		{
			Array.Copy(this.data, this._currentDataOffset, b, off, len);
			this._currentDataOffset += len;
			return Math.Min(this.data.Length, b.Length);
		}

		// Token: 0x04000986 RID: 2438
		public static short MAX_RECORD_DATA_SIZE = 8224;

		// Token: 0x04000987 RID: 2439
		private static int INVALID_SID_VALUE = -1;

		// Token: 0x04000988 RID: 2440
		private static int DATA_LEN_NEEDS_TO_BE_READ = -1;

		// Token: 0x04000989 RID: 2441
		protected int _currentSid;

		// Token: 0x0400098A RID: 2442
		protected int _currentDataLength = -1;

		// Token: 0x0400098B RID: 2443
		protected int _nextSid = -1;

		// Token: 0x0400098C RID: 2444
		private int _currentDataOffset;

		// Token: 0x0400098D RID: 2445
		private long _initialposition;

		// Token: 0x0400098E RID: 2446
		private long pos;

		// Token: 0x0400098F RID: 2447
		private BiffHeaderInput _bhi;

		// Token: 0x04000990 RID: 2448
		private LittleEndianInput _dataInput;

		// Token: 0x04000991 RID: 2449
		protected byte[] data = new byte[(int)RecordInputStream.MAX_RECORD_DATA_SIZE];
	}
}

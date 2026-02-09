using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x0200003C RID: 60
	public class CrcCalculatorStream : Stream, IDisposable
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0001276C File Offset: 0x0001096C
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00012790 File Offset: 0x00010990
		public CrcCalculatorStream(Stream stream) : this(true, CrcCalculatorStream.UnsetLengthLimit, stream)
		{
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000127A4 File Offset: 0x000109A4
		public CrcCalculatorStream(Stream stream, bool leaveOpen) : this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000127B8 File Offset: 0x000109B8
		public CrcCalculatorStream(Stream stream, long length) : this(true, length, stream)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x000127F0 File Offset: 0x000109F0
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen) : this(leaveOpen, length, stream)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00012828 File Offset: 0x00010A28
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream)
		{
			this._innerStream = stream;
			this._Crc32 = new CRC32();
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0001285C File Offset: 0x00010A5C
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00012880 File Offset: 0x00010A80
		// (set) Token: 0x06000321 RID: 801 RVA: 0x000128A0 File Offset: 0x00010AA0
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000128AC File Offset: 0x00010AAC
		public override int Read(byte[] buffer, int offset, int count)
		{
			int count2 = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num < (long)count)
				{
					count2 = (int)num;
				}
			}
			int num2 = this._innerStream.Read(buffer, offset, count2);
			if (num2 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num2);
			}
			return num2;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00012954 File Offset: 0x00010B54
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00012994 File Offset: 0x00010B94
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000325 RID: 805 RVA: 0x000129B8 File Offset: 0x00010BB8
		public override bool CanSeek
		{
			get
			{
				return this._innerStream.CanSeek;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000326 RID: 806 RVA: 0x000129DC File Offset: 0x00010BDC
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00012A00 File Offset: 0x00010C00
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00012A10 File Offset: 0x00010C10
		public override long Length
		{
			get
			{
				long result;
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					result = this._innerStream.Length;
				}
				else
				{
					result = this._lengthLimit;
				}
				return result;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00012A58 File Offset: 0x00010C58
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00012A7C File Offset: 0x00010C7C
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00012A84 File Offset: 0x00010C84
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00012A8C File Offset: 0x00010C8C
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00012A94 File Offset: 0x00010C94
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00012AA0 File Offset: 0x00010CA0
		public override void Close()
		{
			base.Close();
			if (!this._leaveOpen)
			{
				this._innerStream.Close();
			}
		}

		// Token: 0x04000181 RID: 385
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x04000182 RID: 386
		internal Stream _innerStream;

		// Token: 0x04000183 RID: 387
		private CRC32 _Crc32;

		// Token: 0x04000184 RID: 388
		private long _lengthLimit = -99L;

		// Token: 0x04000185 RID: 389
		private bool _leaveOpen;
	}
}

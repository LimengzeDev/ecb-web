using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;

namespace System.Data.SqlClient
{
	// Token: 0x020001FC RID: 508
	internal sealed class SqlCachedStream : Stream
	{
		// Token: 0x06001F89 RID: 8073 RVA: 0x000DAD80 File Offset: 0x000DA180
		internal SqlCachedStream(SqlCachedBuffer sqlBuf)
		{
			this._cachedBytes = sqlBuf.CachedBytes;
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x000DADA0 File Offset: 0x000DA1A0
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x000DADB0 File Offset: 0x000DA1B0
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x000DADC0 File Offset: 0x000DA1C0
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001F8D RID: 8077 RVA: 0x000DADD0 File Offset: 0x000DA1D0
		public override long Length
		{
			get
			{
				return this.TotalLength;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001F8E RID: 8078 RVA: 0x000DADE4 File Offset: 0x000DA1E4
		// (set) Token: 0x06001F8F RID: 8079 RVA: 0x000DAE2C File Offset: 0x000DA22C
		public override long Position
		{
			get
			{
				long num = 0L;
				if (this._currentArrayIndex > 0)
				{
					for (int i = 0; i < this._currentArrayIndex; i++)
					{
						num += (long)this._cachedBytes[i].Length;
					}
				}
				return num + (long)this._currentPosition;
			}
			set
			{
				if (this._cachedBytes == null)
				{
					throw ADP.StreamClosed("set_Position");
				}
				this.SetInternalPosition(value, "set_Position");
			}
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000DAE58 File Offset: 0x000DA258
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._cachedBytes != null)
				{
					this._cachedBytes.Clear();
				}
				this._cachedBytes = null;
				this._currentPosition = 0;
				this._currentArrayIndex = 0;
				this._totalLength = 0L;
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000DAEC0 File Offset: 0x000DA2C0
		public override void Flush()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x000DAED4 File Offset: 0x000DA2D4
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			if (this._cachedBytes == null)
			{
				throw ADP.StreamClosed("Read");
			}
			if (buffer == null)
			{
				throw ADP.ArgumentNull("buffer");
			}
			if (offset < 0 || count < 0)
			{
				throw ADP.ArgumentOutOfRange(string.Empty, (offset < 0) ? "offset" : "count");
			}
			if (buffer.Length - offset < count)
			{
				throw ADP.ArgumentOutOfRange("count");
			}
			if (this._cachedBytes.Count <= this._currentArrayIndex)
			{
				return 0;
			}
			while (count > 0)
			{
				if (this._cachedBytes[this._currentArrayIndex].Length <= this._currentPosition)
				{
					this._currentArrayIndex++;
					if (this._cachedBytes.Count <= this._currentArrayIndex)
					{
						break;
					}
					this._currentPosition = 0;
				}
				int num2 = this._cachedBytes[this._currentArrayIndex].Length - this._currentPosition;
				if (num2 > count)
				{
					num2 = count;
				}
				Array.Copy(this._cachedBytes[this._currentArrayIndex], this._currentPosition, buffer, offset, num2);
				this._currentPosition += num2;
				count -= num2;
				offset += num2;
				num += num2;
			}
			return num;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x000DAFFC File Offset: 0x000DA3FC
		public override long Seek(long offset, SeekOrigin origin)
		{
			long num = 0L;
			if (this._cachedBytes == null)
			{
				throw ADP.StreamClosed("Read");
			}
			switch (origin)
			{
			case SeekOrigin.Begin:
				this.SetInternalPosition(offset, "offset");
				break;
			case SeekOrigin.Current:
				num = offset + this.Position;
				this.SetInternalPosition(num, "offset");
				break;
			case SeekOrigin.End:
				num = this.TotalLength + offset;
				this.SetInternalPosition(num, "offset");
				break;
			default:
				throw ADP.InvalidSeekOrigin("offset");
			}
			return num;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x000DB07C File Offset: 0x000DA47C
		public override void SetLength(long value)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x000DB090 File Offset: 0x000DA490
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000DB0A4 File Offset: 0x000DA4A4
		private void SetInternalPosition(long lPos, string argumentName)
		{
			long num = lPos;
			if (num < 0L)
			{
				throw new ArgumentOutOfRangeException(argumentName);
			}
			for (int i = 0; i < this._cachedBytes.Count; i++)
			{
				if (num <= (long)this._cachedBytes[i].Length)
				{
					this._currentArrayIndex = i;
					this._currentPosition = (int)num;
					return;
				}
				num -= (long)this._cachedBytes[i].Length;
			}
			if (num > 0L)
			{
				throw new ArgumentOutOfRangeException(argumentName);
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x000DB118 File Offset: 0x000DA518
		private long TotalLength
		{
			get
			{
				if (this._totalLength == 0L && this._cachedBytes != null)
				{
					long num = 0L;
					for (int i = 0; i < this._cachedBytes.Count; i++)
					{
						num += (long)this._cachedBytes[i].Length;
					}
					this._totalLength = num;
				}
				return this._totalLength;
			}
		}

		// Token: 0x040011D8 RID: 4568
		private int _currentPosition;

		// Token: 0x040011D9 RID: 4569
		private int _currentArrayIndex;

		// Token: 0x040011DA RID: 4570
		private List<byte[]> _cachedBytes;

		// Token: 0x040011DB RID: 4571
		private long _totalLength;
	}
}

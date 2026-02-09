using System;
using System.Data.Common;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;

namespace System.Data.SqlClient
{
	// Token: 0x020001FB RID: 507
	internal sealed class SqlStream : Stream
	{
		// Token: 0x06001F78 RID: 8056 RVA: 0x000DA94C File Offset: 0x000D9D4C
		internal SqlStream(SqlDataReader reader, bool addByteOrderMark, bool processAllRows) : this(0, reader, addByteOrderMark, processAllRows, true)
		{
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000DA964 File Offset: 0x000D9D64
		internal SqlStream(int columnOrdinal, SqlDataReader reader, bool addByteOrderMark, bool processAllRows, bool advanceReader)
		{
			this._columnOrdinal = columnOrdinal;
			this._reader = reader;
			this._bom = (addByteOrderMark ? 65279 : 0);
			this._processAllRows = processAllRows;
			this._advanceReader = advanceReader;
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x000DA9A8 File Offset: 0x000D9DA8
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001F7B RID: 8059 RVA: 0x000DA9B8 File Offset: 0x000D9DB8
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x000DA9C8 File Offset: 0x000D9DC8
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001F7D RID: 8061 RVA: 0x000DA9D8 File Offset: 0x000D9DD8
		public override long Length
		{
			get
			{
				throw ADP.NotSupported();
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x000DA9EC File Offset: 0x000D9DEC
		// (set) Token: 0x06001F7F RID: 8063 RVA: 0x000DAA00 File Offset: 0x000D9E00
		public override long Position
		{
			get
			{
				throw ADP.NotSupported();
			}
			set
			{
				throw ADP.NotSupported();
			}
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000DAA14 File Offset: 0x000D9E14
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._advanceReader && this._reader != null && !this._reader.IsClosed)
				{
					this._reader.Close();
				}
				this._reader = null;
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000DAA7C File Offset: 0x000D9E7C
		public override void Flush()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000DAA90 File Offset: 0x000D9E90
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			int num2 = 0;
			if (this._reader == null)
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
			if (this._bom > 0)
			{
				this._bufferedData = new byte[2];
				num2 = this.ReadBytes(this._bufferedData, 0, 2);
				if (num2 < 2 || (this._bufferedData[0] == 223 && this._bufferedData[1] == 255))
				{
					this._bom = 0;
				}
				while (count > 0 && this._bom > 0)
				{
					buffer[offset] = (byte)this._bom;
					this._bom >>= 8;
					offset++;
					count--;
					num++;
				}
			}
			if (num2 > 0)
			{
				while (count > 0)
				{
					buffer[offset++] = this._bufferedData[0];
					num++;
					count--;
					if (num2 > 1 && count > 0)
					{
						buffer[offset++] = this._bufferedData[1];
						num++;
						count--;
						break;
					}
				}
				this._bufferedData = null;
			}
			return num + this.ReadBytes(buffer, offset, count);
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000DABD8 File Offset: 0x000D9FD8
		private static bool AdvanceToNextRow(SqlDataReader reader)
		{
			while (!reader.Read())
			{
				if (!reader.NextResult())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000DABF8 File Offset: 0x000D9FF8
		private int ReadBytes(byte[] buffer, int offset, int count)
		{
			bool flag = true;
			int num = 0;
			if (this._reader.IsClosed || this._endOfColumn)
			{
				return 0;
			}
			try
			{
				while (count > 0)
				{
					if (this._advanceReader && this._bytesCol == 0L)
					{
						flag = false;
						if ((!this._readFirstRow || this._processAllRows) && SqlStream.AdvanceToNextRow(this._reader))
						{
							this._readFirstRow = true;
							if (this._reader.IsDBNull(this._columnOrdinal))
							{
								continue;
							}
							flag = true;
						}
					}
					if (!flag)
					{
						break;
					}
					int num2 = (int)this._reader.GetBytesInternal(this._columnOrdinal, this._bytesCol, buffer, offset, count);
					if (num2 < count)
					{
						this._bytesCol = 0L;
						flag = false;
						if (!this._advanceReader)
						{
							this._endOfColumn = true;
						}
					}
					else
					{
						this._bytesCol += (long)num2;
					}
					count -= num2;
					offset += num2;
					num += num2;
				}
				if (!flag && this._advanceReader)
				{
					this._reader.Close();
				}
			}
			catch (Exception e)
			{
				if (this._advanceReader && ADP.IsCatchableExceptionType(e))
				{
					this._reader.Close();
				}
				throw;
			}
			return num;
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x000DAD2C File Offset: 0x000DA12C
		internal XmlReader ToXmlReader()
		{
			return SqlXml.CreateSqlXmlReader(this, true, true);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x000DAD44 File Offset: 0x000DA144
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000DAD58 File Offset: 0x000DA158
		public override void SetLength(long value)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x000DAD6C File Offset: 0x000DA16C
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x040011CF RID: 4559
		private SqlDataReader _reader;

		// Token: 0x040011D0 RID: 4560
		private int _columnOrdinal;

		// Token: 0x040011D1 RID: 4561
		private long _bytesCol;

		// Token: 0x040011D2 RID: 4562
		private int _bom;

		// Token: 0x040011D3 RID: 4563
		private byte[] _bufferedData;

		// Token: 0x040011D4 RID: 4564
		private bool _processAllRows;

		// Token: 0x040011D5 RID: 4565
		private bool _advanceReader;

		// Token: 0x040011D6 RID: 4566
		private bool _readFirstRow;

		// Token: 0x040011D7 RID: 4567
		private bool _endOfColumn;
	}
}

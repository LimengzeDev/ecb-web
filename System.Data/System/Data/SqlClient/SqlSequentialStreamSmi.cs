using System;
using System.Data.Common;
using System.IO;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x020001F6 RID: 502
	internal sealed class SqlSequentialStreamSmi : Stream
	{
		// Token: 0x06001F3D RID: 7997 RVA: 0x000D99CC File Offset: 0x000D8DCC
		internal SqlSequentialStreamSmi(SmiEventSink_Default sink, ITypedGettersV3 getters, int columnIndex, long length)
		{
			this._sink = sink;
			this._getters = getters;
			this._columnIndex = columnIndex;
			this._length = length;
			this._position = 0L;
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000D9A04 File Offset: 0x000D8E04
		public override bool CanRead
		{
			get
			{
				return this._sink != null && this._getters != null;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001F3F RID: 7999 RVA: 0x000D9A24 File Offset: 0x000D8E24
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x000D9A34 File Offset: 0x000D8E34
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000D9A44 File Offset: 0x000D8E44
		public override void Flush()
		{
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x000D9A54 File Offset: 0x000D8E54
		public override long Length
		{
			get
			{
				throw ADP.NotSupported();
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001F43 RID: 8003 RVA: 0x000D9A68 File Offset: 0x000D8E68
		// (set) Token: 0x06001F44 RID: 8004 RVA: 0x000D9A7C File Offset: 0x000D8E7C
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

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x000D9A90 File Offset: 0x000D8E90
		internal int ColumnIndex
		{
			get
			{
				return this._columnIndex;
			}
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x000D9AA4 File Offset: 0x000D8EA4
		public override int Read(byte[] buffer, int offset, int count)
		{
			SqlSequentialStream.ValidateReadParameters(buffer, offset, count);
			if (!this.CanRead)
			{
				throw ADP.ObjectDisposed(this);
			}
			int result;
			try
			{
				int num = (int)Math.Min((long)count, this._length - this._position);
				int num2 = 0;
				if (num > 0)
				{
					num2 = ValueUtilsSmi.GetBytes_Unchecked(this._sink, this._getters, this._columnIndex, this._position, buffer, offset, num);
					this._position += (long)num2;
				}
				result = num2;
			}
			catch (SqlException internalException)
			{
				throw ADP.ErrorReadingFromStream(internalException);
			}
			return result;
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x000D9B40 File Offset: 0x000D8F40
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000D9B54 File Offset: 0x000D8F54
		public override void SetLength(long value)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x000D9B68 File Offset: 0x000D8F68
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x000D9B7C File Offset: 0x000D8F7C
		internal void SetClosed()
		{
			this._sink = null;
			this._getters = null;
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000D9B98 File Offset: 0x000D8F98
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.SetClosed();
			}
			base.Dispose(disposing);
		}

		// Token: 0x040011A2 RID: 4514
		private SmiEventSink_Default _sink;

		// Token: 0x040011A3 RID: 4515
		private ITypedGettersV3 _getters;

		// Token: 0x040011A4 RID: 4516
		private int _columnIndex;

		// Token: 0x040011A5 RID: 4517
		private long _position;

		// Token: 0x040011A6 RID: 4518
		private long _length;
	}
}

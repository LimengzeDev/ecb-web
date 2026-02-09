using System;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000041 RID: 65
	internal class SmiGettersStream : Stream
	{
		// Token: 0x06000204 RID: 516 RVA: 0x0003B970 File Offset: 0x0003AD70
		internal SmiGettersStream(SmiEventSink_Default sink, ITypedGettersV3 getters, int ordinal, SmiMetaData metaData)
		{
			this._sink = sink;
			this._getters = getters;
			this._ordinal = ordinal;
			this._readPosition = 0L;
			this._metaData = metaData;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0003B9A8 File Offset: 0x0003ADA8
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0003B9B8 File Offset: 0x0003ADB8
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0003B9C8 File Offset: 0x0003ADC8
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0003B9D8 File Offset: 0x0003ADD8
		public override long Length
		{
			get
			{
				return ValueUtilsSmi.GetBytesInternal(this._sink, this._getters, this._ordinal, this._metaData, 0L, null, 0, 0, false);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0003BA08 File Offset: 0x0003AE08
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0003BA1C File Offset: 0x0003AE1C
		public override long Position
		{
			get
			{
				return this._readPosition;
			}
			set
			{
				throw SQL.StreamSeekNotSupported();
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0003BA30 File Offset: 0x0003AE30
		public override void Flush()
		{
			throw SQL.StreamWriteNotSupported();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0003BA44 File Offset: 0x0003AE44
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw SQL.StreamSeekNotSupported();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0003BA58 File Offset: 0x0003AE58
		public override void SetLength(long value)
		{
			throw SQL.StreamWriteNotSupported();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0003BA6C File Offset: 0x0003AE6C
		public override int Read(byte[] buffer, int offset, int count)
		{
			long bytesInternal = ValueUtilsSmi.GetBytesInternal(this._sink, this._getters, this._ordinal, this._metaData, this._readPosition, buffer, offset, count, false);
			this._readPosition += bytesInternal;
			return checked((int)bytesInternal);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0003BAB4 File Offset: 0x0003AEB4
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw SQL.StreamWriteNotSupported();
		}

		// Token: 0x0400010C RID: 268
		private SmiEventSink_Default _sink;

		// Token: 0x0400010D RID: 269
		private ITypedGettersV3 _getters;

		// Token: 0x0400010E RID: 270
		private int _ordinal;

		// Token: 0x0400010F RID: 271
		private long _readPosition;

		// Token: 0x04000110 RID: 272
		private SmiMetaData _metaData;
	}
}

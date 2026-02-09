using System;
using System.IO;

namespace System.Web
{
	// Token: 0x020000C8 RID: 200
	internal class HttpResponseStream : Stream
	{
		// Token: 0x06000D93 RID: 3475 RVA: 0x000260AA File Offset: 0x000242AA
		internal HttpResponseStream(HttpWriter writer)
		{
			this._writer = writer;
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x000260BC File Offset: 0x000242BC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this._writer.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x000260F4 File Offset: 0x000242F4
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00026104 File Offset: 0x00024304
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._writer.IgnoringFurtherWrites)
			{
				return;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException(SR.GetString("InvalidOffsetOrCount", new object[]
				{
					"offset",
					"count"
				}));
			}
			if (count == 0)
			{
				return;
			}
			this._writer.WriteFromStream(buffer, offset, count);
		}

		// Token: 0x04000508 RID: 1288
		private HttpWriter _writer;
	}
}

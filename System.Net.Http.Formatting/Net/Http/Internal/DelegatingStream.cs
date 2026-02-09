using System;
using System.IO;
using System.Web.Http;

namespace System.Net.Http.Internal
{
	// Token: 0x02000016 RID: 22
	internal abstract class DelegatingStream : Stream
	{
		// Token: 0x06000084 RID: 132 RVA: 0x0000445B File Offset: 0x0000265B
		protected DelegatingStream(Stream innerStream)
		{
			if (innerStream == null)
			{
				throw Error.ArgumentNull("innerStream");
			}
			this._innerStream = innerStream;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004478 File Offset: 0x00002678
		protected Stream InnerStream
		{
			get
			{
				return this._innerStream;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004480 File Offset: 0x00002680
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000448D File Offset: 0x0000268D
		public override bool CanSeek
		{
			get
			{
				return this._innerStream.CanSeek;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000449A File Offset: 0x0000269A
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000044A7 File Offset: 0x000026A7
		public override long Length
		{
			get
			{
				return this._innerStream.Length;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000044B4 File Offset: 0x000026B4
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000044C1 File Offset: 0x000026C1
		public override long Position
		{
			get
			{
				return this._innerStream.Position;
			}
			set
			{
				this._innerStream.Position = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000044CF File Offset: 0x000026CF
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000044DC File Offset: 0x000026DC
		public override int ReadTimeout
		{
			get
			{
				return this._innerStream.ReadTimeout;
			}
			set
			{
				this._innerStream.ReadTimeout = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000044EA File Offset: 0x000026EA
		public override bool CanTimeout
		{
			get
			{
				return this._innerStream.CanTimeout;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000044F7 File Offset: 0x000026F7
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004504 File Offset: 0x00002704
		public override int WriteTimeout
		{
			get
			{
				return this._innerStream.WriteTimeout;
			}
			set
			{
				this._innerStream.WriteTimeout = value;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004512 File Offset: 0x00002712
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._innerStream.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004529 File Offset: 0x00002729
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._innerStream.Seek(offset, origin);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004538 File Offset: 0x00002738
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this._innerStream.Read(buffer, offset, count);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004548 File Offset: 0x00002748
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this._innerStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000455C File Offset: 0x0000275C
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this._innerStream.EndRead(asyncResult);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000456A File Offset: 0x0000276A
		public override int ReadByte()
		{
			return this._innerStream.ReadByte();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004577 File Offset: 0x00002777
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004584 File Offset: 0x00002784
		public override void SetLength(long value)
		{
			this._innerStream.SetLength(value);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004592 File Offset: 0x00002792
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000045A2 File Offset: 0x000027A2
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this._innerStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000045B6 File Offset: 0x000027B6
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this._innerStream.EndWrite(asyncResult);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000045C4 File Offset: 0x000027C4
		public override void WriteByte(byte value)
		{
			this._innerStream.WriteByte(value);
		}

		// Token: 0x0400001F RID: 31
		private Stream _innerStream;
	}
}

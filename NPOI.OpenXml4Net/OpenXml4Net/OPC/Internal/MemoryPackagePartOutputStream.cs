using System;
using System.IO;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x02000015 RID: 21
	public class MemoryPackagePartOutputStream : Stream
	{
		// Token: 0x06000088 RID: 136 RVA: 0x000042DD File Offset: 0x000024DD
		public MemoryPackagePartOutputStream(MemoryPackagePart part)
		{
			this._part = part;
			this._part.data = new MemoryStream();
			this._buff = this._part.data;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000430D File Offset: 0x0000250D
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004314 File Offset: 0x00002514
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004317 File Offset: 0x00002517
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000431A File Offset: 0x0000251A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000431D File Offset: 0x0000251D
		public override long Length
		{
			get
			{
				return this._buff.Length;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000432A File Offset: 0x0000252A
		public void Write(int b)
		{
			this._buff.WriteByte((byte)b);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004339 File Offset: 0x00002539
		public override void SetLength(long value)
		{
			this._buff.SetLength(value);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004347 File Offset: 0x00002547
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._buff.Seek(offset, origin);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004356 File Offset: 0x00002556
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004363 File Offset: 0x00002563
		public override long Position
		{
			get
			{
				return this._buff.Position;
			}
			set
			{
				this._buff.Position = value;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004371 File Offset: 0x00002571
		public override void Close()
		{
			this.Flush();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004379 File Offset: 0x00002579
		public override void Flush()
		{
			this._buff.Flush();
			this._buff.Position = 0L;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004393 File Offset: 0x00002593
		public override void Write(byte[] b, int off, int len)
		{
			this._buff.Write(b, off, len);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000043A3 File Offset: 0x000025A3
		public void Write(byte[] b)
		{
			this._buff.Write(b, (int)this._buff.Position, b.Length);
		}

		// Token: 0x04000055 RID: 85
		private MemoryPackagePart _part;

		// Token: 0x04000056 RID: 86
		private MemoryStream _buff;
	}
}

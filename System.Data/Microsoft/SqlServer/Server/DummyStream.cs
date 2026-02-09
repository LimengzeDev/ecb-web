using System;
using System.Data;
using System.IO;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000070 RID: 112
	internal sealed class DummyStream : Stream
	{
		// Token: 0x06000540 RID: 1344 RVA: 0x00048BA0 File Offset: 0x00047FA0
		private void DontDoIt()
		{
			throw new Exception(Res.GetString("Sql_InternalError"));
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00048BBC File Offset: 0x00047FBC
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00048BCC File Offset: 0x00047FCC
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00048BDC File Offset: 0x00047FDC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00048BEC File Offset: 0x00047FEC
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00048C00 File Offset: 0x00048000
		public override long Position
		{
			get
			{
				return this.m_size;
			}
			set
			{
				this.m_size = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00048C14 File Offset: 0x00048014
		public override long Length
		{
			get
			{
				return this.m_size;
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00048C28 File Offset: 0x00048028
		public override void SetLength(long value)
		{
			this.m_size = value;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00048C3C File Offset: 0x0004803C
		public override long Seek(long value, SeekOrigin loc)
		{
			this.DontDoIt();
			return -1L;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00048C54 File Offset: 0x00048054
		public override void Flush()
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00048C64 File Offset: 0x00048064
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.DontDoIt();
			return -1;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00048C78 File Offset: 0x00048078
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.m_size += (long)count;
		}

		// Token: 0x040001ED RID: 493
		private long m_size;
	}
}

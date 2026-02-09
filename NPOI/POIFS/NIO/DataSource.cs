using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.NIO
{
	// Token: 0x0200020C RID: 524
	public abstract class DataSource
	{
		// Token: 0x0600136E RID: 4974
		public abstract ByteBuffer Read(int length, long position);

		// Token: 0x0600136F RID: 4975
		public abstract void Write(ByteBuffer src, long position);

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001370 RID: 4976
		public abstract long Size { get; }

		// Token: 0x06001371 RID: 4977
		public abstract void Close();

		// Token: 0x06001372 RID: 4978
		public abstract void CopyTo(Stream stream);
	}
}

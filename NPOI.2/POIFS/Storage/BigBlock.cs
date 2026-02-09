using System;
using System.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200006F RID: 111
	public abstract class BigBlock : BlockWritable, IDisposable
	{
		// Token: 0x06000371 RID: 881 RVA: 0x000089E2 File Offset: 0x00006BE2
		protected void WriteData(Stream stream, byte[] data)
		{
			stream.Write(data, 0, data.Length);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000089EF File Offset: 0x00006BEF
		public void WriteBlocks(Stream stream)
		{
			this.WriteData(stream);
		}

		// Token: 0x06000373 RID: 883
		internal abstract void WriteData(Stream stream);

		// Token: 0x06000374 RID: 884
		public abstract void Dispose();
	}
}

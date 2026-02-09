using System;
using System.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000015 RID: 21
	public interface BlockWritable
	{
		// Token: 0x060000C7 RID: 199
		void WriteBlocks(Stream stream);
	}
}

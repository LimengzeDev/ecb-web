using System;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x02000294 RID: 660
	public interface POIFSWriterListener
	{
		// Token: 0x060017D1 RID: 6097
		void ProcessPOIFSWriterEvent(POIFSWriterEvent evt);
	}
}

using System;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020002E0 RID: 736
	public interface POIFSReaderListener
	{
		// Token: 0x06001C4B RID: 7243
		void ProcessPOIFSReaderEvent(POIFSReaderEvent evt);
	}
}

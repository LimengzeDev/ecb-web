using System;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x02000295 RID: 661
	public interface POIFSReaderListener
	{
		// Token: 0x060017D2 RID: 6098
		void ProcessPOIFSReaderEvent(POIFSReaderEvent evt);
	}
}

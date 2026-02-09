using System;
using System.Collections;

namespace NPOI.SS.Util
{
	// Token: 0x0200056D RID: 1389
	public class SheetReferences
	{
		// Token: 0x06002E7E RID: 11902 RVA: 0x000945A3 File Offset: 0x000927A3
		public SheetReferences()
		{
			this.map = new Hashtable(5);
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000945B7 File Offset: 0x000927B7
		public void AddSheetReference(string sheetName, int number)
		{
			this.map[number] = sheetName;
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x000945CB File Offset: 0x000927CB
		public string GetSheetName(int number)
		{
			return (string)this.map[number];
		}

		// Token: 0x04001768 RID: 5992
		private Hashtable map;
	}
}

using System;
using System.Collections;

namespace NPOI.SS.Util
{
	// Token: 0x02000054 RID: 84
	public class SheetReferences
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x000078A8 File Offset: 0x00005AA8
		public SheetReferences()
		{
			this.map = new Hashtable(5);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000078BC File Offset: 0x00005ABC
		public void AddSheetReference(string sheetName, int number)
		{
			this.map[number] = sheetName;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000078D0 File Offset: 0x00005AD0
		public string GetSheetName(int number)
		{
			return (string)this.map[number];
		}

		// Token: 0x04000144 RID: 324
		private Hashtable map;
	}
}

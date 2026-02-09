using System;

namespace NPOI.SS.Util.CellWalk
{
	// Token: 0x02000559 RID: 1369
	public interface ICellWalkContext
	{
		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002DFA RID: 11770
		long OrdinalNumber { get; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06002DFB RID: 11771
		int RowNumber { get; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06002DFC RID: 11772
		int ColumnNumber { get; }
	}
}

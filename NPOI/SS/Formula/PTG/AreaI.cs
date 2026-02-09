using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000CC RID: 204
	public interface AreaI
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000474 RID: 1140
		int FirstRow { get; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000475 RID: 1141
		int LastRow { get; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000476 RID: 1142
		int FirstColumn { get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000477 RID: 1143
		int LastColumn { get; }
	}
}

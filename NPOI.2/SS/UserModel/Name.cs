using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000055 RID: 85
	public interface Name
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002A5 RID: 677
		string SheetName { get; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002A6 RID: 678
		// (set) Token: 0x060002A7 RID: 679
		string NameName { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002A8 RID: 680
		// (set) Token: 0x060002A9 RID: 681
		string RefersToFormula { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002AA RID: 682
		// (set) Token: 0x060002AB RID: 683
		bool IsFunctionName { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002AC RID: 684
		bool IsDeleted { get; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002AD RID: 685
		// (set) Token: 0x060002AE RID: 686
		int SheetIndex { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002AF RID: 687
		// (set) Token: 0x060002B0 RID: 688
		string Comment { get; set; }
	}
}

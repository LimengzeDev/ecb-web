using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000B1 RID: 177
	public interface Footer : HeaderFooter
	{
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005A8 RID: 1448
		// (set) Token: 0x060005A9 RID: 1449
		string Left { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005AA RID: 1450
		// (set) Token: 0x060005AB RID: 1451
		string Center { get; set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005AC RID: 1452
		// (set) Token: 0x060005AD RID: 1453
		string Right { get; set; }
	}
}

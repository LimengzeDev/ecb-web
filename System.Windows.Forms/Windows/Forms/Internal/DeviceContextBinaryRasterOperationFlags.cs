using System;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004EA RID: 1258
	[Flags]
	internal enum DeviceContextBinaryRasterOperationFlags
	{
		// Token: 0x04003535 RID: 13621
		Black = 1,
		// Token: 0x04003536 RID: 13622
		NotMergePen = 2,
		// Token: 0x04003537 RID: 13623
		MaskNotPen = 3,
		// Token: 0x04003538 RID: 13624
		NotCopyPen = 4,
		// Token: 0x04003539 RID: 13625
		MaskPenNot = 5,
		// Token: 0x0400353A RID: 13626
		Not = 6,
		// Token: 0x0400353B RID: 13627
		XorPen = 7,
		// Token: 0x0400353C RID: 13628
		NotMaskPen = 8,
		// Token: 0x0400353D RID: 13629
		MaskPen = 9,
		// Token: 0x0400353E RID: 13630
		NotXorPen = 10,
		// Token: 0x0400353F RID: 13631
		Nop = 11,
		// Token: 0x04003540 RID: 13632
		MergeNotPen = 12,
		// Token: 0x04003541 RID: 13633
		CopyPen = 13,
		// Token: 0x04003542 RID: 13634
		MergePenNot = 14,
		// Token: 0x04003543 RID: 13635
		MergePen = 15,
		// Token: 0x04003544 RID: 13636
		White = 16
	}
}

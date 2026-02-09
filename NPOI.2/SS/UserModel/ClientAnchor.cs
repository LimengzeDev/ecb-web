using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200005E RID: 94
	public interface ClientAnchor
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002D3 RID: 723
		// (set) Token: 0x060002D4 RID: 724
		int Col1 { get; set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002D5 RID: 725
		// (set) Token: 0x060002D6 RID: 726
		int Col2 { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002D7 RID: 727
		// (set) Token: 0x060002D8 RID: 728
		int Row1 { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002D9 RID: 729
		// (set) Token: 0x060002DA RID: 730
		int Row2 { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002DB RID: 731
		// (set) Token: 0x060002DC RID: 732
		int Dx1 { get; set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002DD RID: 733
		// (set) Token: 0x060002DE RID: 734
		int Dy1 { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002DF RID: 735
		// (set) Token: 0x060002E0 RID: 736
		int Dy2 { get; set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002E1 RID: 737
		// (set) Token: 0x060002E2 RID: 738
		int Dx2 { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002E3 RID: 739
		// (set) Token: 0x060002E4 RID: 740
		int AnchorType { get; set; }
	}
}

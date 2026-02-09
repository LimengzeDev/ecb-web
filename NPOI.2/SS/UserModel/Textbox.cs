using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000F2 RID: 242
	public interface Textbox : Shape
	{
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000845 RID: 2117
		// (set) Token: 0x06000846 RID: 2118
		RichTextString String { get; set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000847 RID: 2119
		// (set) Token: 0x06000848 RID: 2120
		int MarginLeft { get; set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000849 RID: 2121
		// (set) Token: 0x0600084A RID: 2122
		int MarginRight { get; set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600084B RID: 2123
		// (set) Token: 0x0600084C RID: 2124
		int MarginTop { get; set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600084D RID: 2125
		// (set) Token: 0x0600084E RID: 2126
		int MarginBottom { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600084F RID: 2127
		// (set) Token: 0x06000850 RID: 2128
		short HorizontalAlignment { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000851 RID: 2129
		// (set) Token: 0x06000852 RID: 2130
		short VerticalAlignment { get; set; }
	}
}

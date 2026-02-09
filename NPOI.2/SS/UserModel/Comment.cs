using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200005C RID: 92
	public interface Comment
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002C9 RID: 713
		// (set) Token: 0x060002CA RID: 714
		bool Visible { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002CB RID: 715
		// (set) Token: 0x060002CC RID: 716
		int Row { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002CD RID: 717
		// (set) Token: 0x060002CE RID: 718
		int Column { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002CF RID: 719
		// (set) Token: 0x060002D0 RID: 720
		string Author { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002D1 RID: 721
		// (set) Token: 0x060002D2 RID: 722
		RichTextString String { get; set; }
	}
}

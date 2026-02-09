using System;

namespace System.Windows.Forms
{
	// Token: 0x0200033B RID: 827
	[Flags]
	public enum RichTextBoxSelectionTypes
	{
		// Token: 0x04002029 RID: 8233
		Empty = 0,
		// Token: 0x0400202A RID: 8234
		Text = 1,
		// Token: 0x0400202B RID: 8235
		Object = 2,
		// Token: 0x0400202C RID: 8236
		MultiChar = 4,
		// Token: 0x0400202D RID: 8237
		MultiObject = 8
	}
}

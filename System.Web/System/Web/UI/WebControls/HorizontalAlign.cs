using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200042F RID: 1071
	[TypeConverter(typeof(HorizontalAlignConverter))]
	public enum HorizontalAlign
	{
		// Token: 0x04002186 RID: 8582
		NotSet,
		// Token: 0x04002187 RID: 8583
		Left,
		// Token: 0x04002188 RID: 8584
		Center,
		// Token: 0x04002189 RID: 8585
		Right,
		// Token: 0x0400218A RID: 8586
		Justify
	}
}

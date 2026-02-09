using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200050F RID: 1295
	[TypeConverter(typeof(VerticalAlignConverter))]
	public enum VerticalAlign
	{
		// Token: 0x040024FD RID: 9469
		NotSet,
		// Token: 0x040024FE RID: 9470
		Top,
		// Token: 0x040024FF RID: 9471
		Middle,
		// Token: 0x04002500 RID: 9472
		Bottom
	}
}

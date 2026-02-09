using System;

namespace System.Web.UI
{
	// Token: 0x0200032F RID: 815
	public interface IEditableTextControl : ITextControl
	{
		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060025E4 RID: 9700
		// (remove) Token: 0x060025E5 RID: 9701
		event EventHandler TextChanged;
	}
}

using System;

namespace System.Web.UI
{
	// Token: 0x0200032E RID: 814
	public interface ICheckBoxControl
	{
		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060025E0 RID: 9696
		// (set) Token: 0x060025E1 RID: 9697
		bool Checked { get; set; }

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060025E2 RID: 9698
		// (remove) Token: 0x060025E3 RID: 9699
		event EventHandler CheckedChanged;
	}
}

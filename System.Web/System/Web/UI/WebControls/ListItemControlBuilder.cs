using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000454 RID: 1108
	public class ListItemControlBuilder : ControlBuilder
	{
		// Token: 0x060035A5 RID: 13733 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		// Token: 0x060035A6 RID: 13734 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool HtmlDecodeLiterals()
		{
			return true;
		}
	}
}

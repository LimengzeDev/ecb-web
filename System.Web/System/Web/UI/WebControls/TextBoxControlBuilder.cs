using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F5 RID: 1269
	public class TextBoxControlBuilder : ControlBuilder
	{
		// Token: 0x06003F30 RID: 16176 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool HtmlDecodeLiterals()
		{
			return true;
		}
	}
}

using System;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000345 RID: 837
	public sealed class HtmlEmptyTagControlBuilder : ControlBuilder
	{
		// Token: 0x0600269F RID: 9887 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool HasBody()
		{
			return false;
		}
	}
}

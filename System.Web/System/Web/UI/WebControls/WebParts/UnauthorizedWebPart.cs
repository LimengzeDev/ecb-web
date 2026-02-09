using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000571 RID: 1393
	[ToolboxItem(false)]
	public sealed class UnauthorizedWebPart : ProxyWebPart
	{
		// Token: 0x060046BB RID: 18107 RVA: 0x000E9DB4 File Offset: 0x000E7FB4
		public UnauthorizedWebPart(WebPart webPart) : base(webPart)
		{
		}

		// Token: 0x060046BC RID: 18108 RVA: 0x000E2ED4 File Offset: 0x000E10D4
		public UnauthorizedWebPart(string originalID, string originalTypeName, string originalPath, string genericWebPartID) : base(originalID, originalTypeName, originalPath, genericWebPartID)
		{
		}
	}
}

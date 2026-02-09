using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200056D RID: 1389
	public sealed class TitleStyle : TableItemStyle
	{
		// Token: 0x0600467C RID: 18044 RVA: 0x000E90A6 File Offset: 0x000E72A6
		public TitleStyle()
		{
			this.Wrap = false;
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x000E90B5 File Offset: 0x000E72B5
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x000E90BD File Offset: 0x000E72BD
		[DefaultValue(false)]
		public override bool Wrap
		{
			get
			{
				return base.Wrap;
			}
			set
			{
				base.Wrap = value;
			}
		}
	}
}

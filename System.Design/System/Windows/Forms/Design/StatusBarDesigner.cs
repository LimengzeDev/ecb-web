using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000337 RID: 823
	internal class StatusBarDesigner : ControlDesigner
	{
		// Token: 0x06002079 RID: 8313 RVA: 0x00093DFB File Offset: 0x00091FFB
		public StatusBarDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x000C5740 File Offset: 0x000C3940
		public override ICollection AssociatedComponents
		{
			get
			{
				StatusBar statusBar = this.Control as StatusBar;
				if (statusBar != null)
				{
					return statusBar.Panels;
				}
				return base.AssociatedComponents;
			}
		}
	}
}

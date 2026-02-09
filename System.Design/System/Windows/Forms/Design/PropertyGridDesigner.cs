using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000322 RID: 802
	internal class PropertyGridDesigner : ControlDesigner
	{
		// Token: 0x06001FCF RID: 8143 RVA: 0x00093DFB File Offset: 0x00091FFB
		public PropertyGridDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x000C0D67 File Offset: 0x000BEF67
		protected override void PreFilterProperties(IDictionary properties)
		{
			properties.Remove("AutoScroll");
			properties.Remove("AutoScrollMargin");
			properties.Remove("DockPadding");
			properties.Remove("AutoScrollMinSize");
			base.PreFilterProperties(properties);
		}
	}
}

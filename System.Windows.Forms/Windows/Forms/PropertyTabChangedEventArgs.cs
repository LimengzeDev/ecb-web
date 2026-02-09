using System;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	// Token: 0x02000322 RID: 802
	[ComVisible(true)]
	public class PropertyTabChangedEventArgs : EventArgs
	{
		// Token: 0x060031FD RID: 12797 RVA: 0x000EA173 File Offset: 0x000E8373
		public PropertyTabChangedEventArgs(PropertyTab oldTab, PropertyTab newTab)
		{
			this.oldTab = oldTab;
			this.newTab = newTab;
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060031FE RID: 12798 RVA: 0x000EA189 File Offset: 0x000E8389
		public PropertyTab OldTab
		{
			get
			{
				return this.oldTab;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060031FF RID: 12799 RVA: 0x000EA191 File Offset: 0x000E8391
		public PropertyTab NewTab
		{
			get
			{
				return this.newTab;
			}
		}

		// Token: 0x04001E2F RID: 7727
		private PropertyTab oldTab;

		// Token: 0x04001E30 RID: 7728
		private PropertyTab newTab;
	}
}

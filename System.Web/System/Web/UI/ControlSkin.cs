using System;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x02000264 RID: 612
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ControlSkin
	{
		// Token: 0x06001D3A RID: 7482 RVA: 0x0005F034 File Offset: 0x0005D234
		public ControlSkin(Type controlType, ControlSkinDelegate themeDelegate)
		{
			this._controlType = controlType;
			this._controlSkinDelegate = themeDelegate;
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0005F04A File Offset: 0x0005D24A
		public Type ControlType
		{
			get
			{
				return this._controlType;
			}
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x0005F052 File Offset: 0x0005D252
		public void ApplySkin(Control control)
		{
			this._controlSkinDelegate(control);
		}

		// Token: 0x04001943 RID: 6467
		private Type _controlType;

		// Token: 0x04001944 RID: 6468
		private ControlSkinDelegate _controlSkinDelegate;
	}
}

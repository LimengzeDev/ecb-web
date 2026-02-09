using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A0 RID: 1184
	[ControlBuilder(typeof(PlaceHolderControlBuilder))]
	public class PlaceHolder : Control
	{
		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06003B73 RID: 15219 RVA: 0x00075C59 File Offset: 0x00073E59
		// (set) Token: 0x06003B74 RID: 15220 RVA: 0x00075C61 File Offset: 0x00073E61
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}
	}
}

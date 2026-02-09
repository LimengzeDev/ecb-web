using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004EE RID: 1262
	public class TableSectionStyle : Style
	{
		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x000CA370 File Offset: 0x000C8570
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x000CA399 File Offset: 0x000C8599
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("TableSectionStyle_Visible")]
		[NotifyParentProperty(true)]
		public bool Visible
		{
			get
			{
				object obj = base.ViewState["Visible"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["Visible"] = value;
			}
		}
	}
}

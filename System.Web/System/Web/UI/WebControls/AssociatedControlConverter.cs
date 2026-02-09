using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000374 RID: 884
	public class AssociatedControlConverter : ControlIDConverter
	{
		// Token: 0x060028D7 RID: 10455 RVA: 0x000841D6 File Offset: 0x000823D6
		protected override bool FilterControl(Control control)
		{
			return control is WebControl;
		}
	}
}

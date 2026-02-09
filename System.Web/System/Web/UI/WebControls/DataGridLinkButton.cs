using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C2 RID: 962
	[SupportsEventValidation]
	internal sealed class DataGridLinkButton : LinkButton
	{
		// Token: 0x06002E71 RID: 11889 RVA: 0x00098108 File Offset: 0x00096308
		internal DataGridLinkButton()
		{
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x00098110 File Offset: 0x00096310
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetForeColor();
			base.Render(writer);
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x00098120 File Offset: 0x00096320
		private void SetForeColor()
		{
			if (!base.ControlStyle.IsSet(4))
			{
				Control control = this;
				for (int i = 0; i < 3; i++)
				{
					control = control.Parent;
					Color foreColor = ((WebControl)control).ForeColor;
					if (foreColor != Color.Empty)
					{
						this.ForeColor = foreColor;
						return;
					}
				}
			}
		}
	}
}

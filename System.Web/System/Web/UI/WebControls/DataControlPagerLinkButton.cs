using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B8 RID: 952
	[SupportsEventValidation]
	internal class DataControlPagerLinkButton : DataControlLinkButton
	{
		// Token: 0x06002DFB RID: 11771 RVA: 0x0009606D File Offset: 0x0009426D
		internal DataControlPagerLinkButton(IPostBackContainer container) : base(container)
		{
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06002DFD RID: 11773 RVA: 0x00096076 File Offset: 0x00094276
		public override bool CausesValidation
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("CannotSetValidationOnPagerButtons"));
			}
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x00096088 File Offset: 0x00094288
		protected override void SetForeColor()
		{
			if (!base.ControlStyle.IsSet(4))
			{
				Control control = this;
				for (int i = 0; i < 6; i++)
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

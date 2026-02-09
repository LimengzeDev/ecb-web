using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000015 RID: 21
	public class ecb_modules_list : AdminCommonJC
	{
		// Token: 0x06000086 RID: 134 RVA: 0x000094A0 File Offset: 0x000076A0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (this.Area_Basic1.CurrentIsSchool > 0)
			{
				this.hid_ColumnId.Value = this.Area_Basic1.CurrentColumnId.ToString();
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00009501 File Offset: 0x00007701
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000950C File Offset: 0x0000770C
		protected void btnQuery_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040000EE RID: 238
		protected HtmlForm form1;

		// Token: 0x040000EF RID: 239
		protected Panel pnlButtons;

		// Token: 0x040000F0 RID: 240
		protected Area_Basic Area_Basic1;

		// Token: 0x040000F1 RID: 241
		protected HiddenField hidIsUpdate;

		// Token: 0x040000F2 RID: 242
		protected Button btnQuery;

		// Token: 0x040000F3 RID: 243
		protected HiddenField hid_ColumnId;
	}
}

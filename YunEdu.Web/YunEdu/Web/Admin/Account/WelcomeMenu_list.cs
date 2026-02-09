using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000026 RID: 38
	public class WelcomeMenu_list : AdminCommonJC
	{
		// Token: 0x060000CF RID: 207 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000C0D6 File Offset: 0x0000A2D6
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000C0DF File Offset: 0x0000A2DF
		protected void btnReSort_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000245 RID: 581
		protected HtmlForm form1;

		// Token: 0x04000246 RID: 582
		protected Panel pnlButtons;

		// Token: 0x04000247 RID: 583
		protected HiddenField hidIsUpdate;

		// Token: 0x04000248 RID: 584
		protected HiddenField hid_search_columnId;

		// Token: 0x04000249 RID: 585
		protected HiddenField hid_search_columnPath;

		// Token: 0x0400024A RID: 586
		protected HiddenField hid_ModuleId;

		// Token: 0x0400024B RID: 587
		protected HiddenField hid_WelcomeType;

		// Token: 0x0400024C RID: 588
		protected HiddenField hid_ColumnId;

		// Token: 0x0400024D RID: 589
		protected HiddenField hid_ColumnPath;

		// Token: 0x0400024E RID: 590
		protected HiddenField hid_ModuleType;
	}
}

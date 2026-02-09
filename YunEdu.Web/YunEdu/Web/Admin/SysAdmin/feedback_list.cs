using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020000A2 RID: 162
	public class feedback_list : AdminCommonJC
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00043AA4 File Offset: 0x00041CA4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this.hid_purl.Value = base.Request.QueryString["purl"];
				this.hid_menuId.Value = base.Request.QueryString["MenuId"];
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00043B12 File Offset: 0x00041D12
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00043B1C File Offset: 0x00041D1C
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040007C9 RID: 1993
		protected HtmlForm form1;

		// Token: 0x040007CA RID: 1994
		protected Panel pnlButtons;

		// Token: 0x040007CB RID: 1995
		protected HiddenField hidIsUpdate;

		// Token: 0x040007CC RID: 1996
		protected HiddenField hid_ModuleId;

		// Token: 0x040007CD RID: 1997
		protected HiddenField hid_purl;

		// Token: 0x040007CE RID: 1998
		protected HiddenField hid_menuId;

		// Token: 0x040007CF RID: 1999
		protected HiddenField hid_AppId;

		// Token: 0x040007D0 RID: 2000
		protected HiddenField hid_AppName;

		// Token: 0x040007D1 RID: 2001
		protected HiddenField hid_ColumnId;
	}
}

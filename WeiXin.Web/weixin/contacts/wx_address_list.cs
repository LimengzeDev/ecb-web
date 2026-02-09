using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace WeiXin.Web.weixin.contacts
{
	// Token: 0x02000014 RID: 20
	public class wx_address_list : AdminCommonJC
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00006AD0 File Offset: 0x00004CD0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				this._purl = base.Request.QueryString["purl"];
				return;
			}
			throw new Exception("您没有权限!");
		}

		// Token: 0x040000A0 RID: 160
		public string _purl = string.Empty;

		// Token: 0x040000A1 RID: 161
		protected HtmlForm form1;

		// Token: 0x040000A2 RID: 162
		protected Panel pnlImportStudent;

		// Token: 0x040000A3 RID: 163
		protected TextBox txtKeyWords;

		// Token: 0x040000A4 RID: 164
		protected Label lblImportInfo;

		// Token: 0x040000A5 RID: 165
		protected HiddenField hidConfigId;

		// Token: 0x040000A6 RID: 166
		protected HiddenField hidDeptId;

		// Token: 0x040000A7 RID: 167
		protected HiddenField hidIsUpdate;
	}
}

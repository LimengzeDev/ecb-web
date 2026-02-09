using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200009A RID: 154
	public class schoolnote_user_select : Page
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x000528E4 File Offset: 0x00050AE4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["columnId"] != null;
			if (flag)
			{
				this._columnId = base.Request.QueryString["columnId"];
			}
			else
			{
				this._columnId = this.ac.modelAreaUser.ColumnID.ToString();
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this._roleLevel = this.ac.RoleLevel.Max<string>();
				this.tabDept.Visible = true;
				this.dept.Visible = true;
				this.pnlArea.Visible = false;
			}
		}

		// Token: 0x040008D4 RID: 2260
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040008D5 RID: 2261
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040008D6 RID: 2262
		public AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040008D7 RID: 2263
		public string _columnId = string.Empty;

		// Token: 0x040008D8 RID: 2264
		public string _roleLevel = string.Empty;

		// Token: 0x040008D9 RID: 2265
		protected HtmlForm form1;

		// Token: 0x040008DA RID: 2266
		protected HtmlGenericControl container;

		// Token: 0x040008DB RID: 2267
		protected Panel pnlArea;

		// Token: 0x040008DC RID: 2268
		protected HtmlGenericControl tabDept;

		// Token: 0x040008DD RID: 2269
		protected HtmlGenericControl dept;

		// Token: 0x040008DE RID: 2270
		protected Panel pnlErrorInfos;

		// Token: 0x040008DF RID: 2271
		protected Label lblInfos;

		// Token: 0x040008E0 RID: 2272
		protected HiddenField hidSchoolId;

		// Token: 0x040008E1 RID: 2273
		protected HiddenField hidChildSchool;

		// Token: 0x040008E2 RID: 2274
		protected HiddenField hidClass;

		// Token: 0x040008E3 RID: 2275
		protected HiddenField hidRoom;

		// Token: 0x040008E4 RID: 2276
		protected HiddenField hidLoupai;

		// Token: 0x040008E5 RID: 2277
		protected HiddenField hidKanban;

		// Token: 0x040008E6 RID: 2278
		protected HiddenField hidMenwei;
	}
}

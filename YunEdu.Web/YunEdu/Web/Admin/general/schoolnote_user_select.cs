using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.general
{
	// Token: 0x0200004B RID: 75
	public class schoolnote_user_select : Page
	{
		// Token: 0x060001AA RID: 426 RVA: 0x0001B7B0 File Offset: 0x000199B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["columnId"] != null)
			{
				this._columnId = base.Request.QueryString["columnId"];
			}
			else
			{
				this._columnId = this.ac.modelAreaUser.ColumnID.ToString();
			}
			if (!base.IsPostBack)
			{
				this._roleLevel = this.ac.RoleLevel.Max<string>();
				this.tabDept.Visible = true;
				this.dept.Visible = true;
				this.pnlArea.Visible = false;
			}
		}

		// Token: 0x040002EA RID: 746
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040002EB RID: 747
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040002EC RID: 748
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040002ED RID: 749
		public string _columnId = string.Empty;

		// Token: 0x040002EE RID: 750
		public string _roleLevel = string.Empty;

		// Token: 0x040002EF RID: 751
		protected HtmlForm form1;

		// Token: 0x040002F0 RID: 752
		protected HtmlGenericControl container;

		// Token: 0x040002F1 RID: 753
		protected Panel pnlArea;

		// Token: 0x040002F2 RID: 754
		protected HtmlGenericControl tabDept;

		// Token: 0x040002F3 RID: 755
		protected HtmlGenericControl dept;

		// Token: 0x040002F4 RID: 756
		protected Panel pnlErrorInfos;

		// Token: 0x040002F5 RID: 757
		protected Label lblInfos;

		// Token: 0x040002F6 RID: 758
		protected HiddenField hidSchoolId;

		// Token: 0x040002F7 RID: 759
		protected HiddenField hidChildSchool;
	}
}

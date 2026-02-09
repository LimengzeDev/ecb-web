using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x0200009F RID: 159
	public class admin_AreaSetting : AdminCommonJC
	{
		// Token: 0x0600034B RID: 843 RVA: 0x00040A58 File Offset: 0x0003EC58
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00040A68 File Offset: 0x0003EC68
		private void DefaultDataBound()
		{
			string columnPath = base.modelAreaUser.ColumnPath;
			MessageBox.ResponseScript(this, "var _columnPath='" + columnPath + "'");
		}

		// Token: 0x040007DF RID: 2015
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x040007E0 RID: 2016
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x040007E1 RID: 2017
		protected HtmlForm form1;

		// Token: 0x040007E2 RID: 2018
		protected Panel Panel1;
	}
}

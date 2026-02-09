using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A0 RID: 160
	public class admin_Department : AdminCommonJC
	{
		// Token: 0x0600034E RID: 846 RVA: 0x00040AB5 File Offset: 0x0003ECB5
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00040AC8 File Offset: 0x0003ECC8
		private void DefaultDataBound()
		{
			string columnPath = base.modelAreaUser.ColumnPath;
			MessageBox.ResponseScript(this, "var _columnPath='" + columnPath + "'");
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00040AF7 File Offset: 0x0003ECF7
		protected void btnImport_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00040AF9 File Offset: 0x0003ECF9
		private void SaveExpert(string strfileName)
		{
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00040AFB File Offset: 0x0003ECFB
		protected void btnOutport_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040007E3 RID: 2019
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x040007E4 RID: 2020
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x040007E5 RID: 2021
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040007E6 RID: 2022
		private OA.Model.OA_Department modeldept = new OA.Model.OA_Department();

		// Token: 0x040007E7 RID: 2023
		protected HtmlForm form1;

		// Token: 0x040007E8 RID: 2024
		protected Literal Literal1;

		// Token: 0x040007E9 RID: 2025
		protected Panel Panel1;

		// Token: 0x040007EA RID: 2026
		protected HtmlSelect dropDepthOption;
	}
}

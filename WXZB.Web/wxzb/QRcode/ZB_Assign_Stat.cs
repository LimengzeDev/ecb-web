using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000014 RID: 20
	public class ZB_Assign_Stat : AdminCommonJC
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00007964 File Offset: 0x00005B64
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["projectId"], out this._projectId);
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				DataTable dt = this.bllArea.GetList("ParentID=" + base.modelAreaUser.ColumnID.ToString() + " and IsSub=0 and IsSchool=1").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlSchools, dt, "", "AreaName", "ColumnId", "全部", "");
			}
		}

		// Token: 0x0400009F RID: 159
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x040000A0 RID: 160
		protected Guid _projectId;

		// Token: 0x040000A1 RID: 161
		protected HtmlForm form1;

		// Token: 0x040000A2 RID: 162
		protected DropDownList ddlSchools;
	}
}

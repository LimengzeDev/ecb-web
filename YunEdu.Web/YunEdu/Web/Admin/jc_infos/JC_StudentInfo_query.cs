using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000065 RID: 101
	public class JC_StudentInfo_query : AdminCommonJC
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0002D288 File Offset: 0x0002B488
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindDropDownData();
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0002D298 File Offset: 0x0002B498
		private void BindDropDownData()
		{
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId IN (62,33,42,27,72)");
			if (list != null && list.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlAttendSchoolCode, list.Tables[0], 62, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlPoliticsCode, list.Tables[0], 33, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlToSchoolCode, list.Tables[0], 42, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlSex, list.Tables[0], 27, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlStatusCode, list.Tables[0], 72, "全部", "");
			}
		}

		// Token: 0x040004EF RID: 1263
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004F0 RID: 1264
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040004F1 RID: 1265
		protected HtmlForm form1;

		// Token: 0x040004F2 RID: 1266
		protected TextBox txtName;

		// Token: 0x040004F3 RID: 1267
		protected TextBox txtStudentCode;

		// Token: 0x040004F4 RID: 1268
		protected TextBox txtIdCardNo;

		// Token: 0x040004F5 RID: 1269
		protected DropDownList ddlAttendSchoolCode;

		// Token: 0x040004F6 RID: 1270
		protected DropDownList ddlPoliticsCode;

		// Token: 0x040004F7 RID: 1271
		protected DropDownList ddlSex;

		// Token: 0x040004F8 RID: 1272
		protected DropDownList ddlToSchoolCode;

		// Token: 0x040004F9 RID: 1273
		protected DropDownList ddlIsOnlyChild;

		// Token: 0x040004FA RID: 1274
		protected DropDownList ddlPageCount;

		// Token: 0x040004FB RID: 1275
		protected DropDownList ddlStatusCode;
	}
}

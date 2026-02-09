using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000022 RID: 34
	public class nxwrz_StuAttente_statistics : AdminCommonJC
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00013F2E File Offset: 0x0001212E
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindGrade();
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00013F40 File Offset: 0x00012140
		public void BindGrade()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dt = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择", "");
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0001401C File Offset: 0x0001221C
		protected void btnXE_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "考勤统计.xls");
		}

		// Token: 0x04000175 RID: 373
		protected HtmlForm form1;

		// Token: 0x04000176 RID: 374
		protected Panel pnlSearch;

		// Token: 0x04000177 RID: 375
		protected DropDownList ddlGrade;

		// Token: 0x04000178 RID: 376
		protected Button btnXE;

		// Token: 0x04000179 RID: 377
		protected HiddenField hidExcel;

		// Token: 0x0400017A RID: 378
		protected Label lblmsg;

		// Token: 0x0400017B RID: 379
		protected Panel pnlXExamine;
	}
}

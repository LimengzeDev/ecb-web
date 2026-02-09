using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000013 RID: 19
	public class nxwrz_examine_statistics : AdminCommonJC
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000D414 File Offset: 0x0000B614
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.BindDuty();
				this.BindBrackets();
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000D430 File Offset: 0x0000B630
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

		// Token: 0x0600006F RID: 111 RVA: 0x0000D50C File Offset: 0x0000B70C
		public void BindDuty()
		{
			DataTable dataTable = this.bll_months.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY StartTime").Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				this.ddlDutyMonth.Items.Add(new ListItem("==请选择==", ""));
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
					text = text.Substring(2, 8);
					string text2 = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
					text2 = text2.Substring(2, 8);
					this.ddlDutyMonth.Items.Add(new ListItem(text + "至" + text2, string.Concat(dataRow["Id"])));
				}
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000D664 File Offset: 0x0000B864
		public void BindBrackets()
		{
			DataTable dt = this.bll_bracket.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY CreateTime").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlBrackets, dt, "", "Name", "Id", "请选择", "");
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		protected void btnXE_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "月考核统计.xls");
		}

		// Token: 0x040000B6 RID: 182
		private NXWRZ.BLL.nxwrz_months bll_months = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x040000B7 RID: 183
		private NXWRZ.BLL.nxwrz_bracket bll_bracket = new NXWRZ.BLL.nxwrz_bracket();

		// Token: 0x040000B8 RID: 184
		private NXWRZ.BLL.nxwrz_dutys bll_dutys = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x040000B9 RID: 185
		private YunEdu.BLL.JC_Subjects bll_subject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x040000BA RID: 186
		private NXWRZ.Model.nxwrz_months model_months = new NXWRZ.Model.nxwrz_months();

		// Token: 0x040000BB RID: 187
		protected HtmlForm form1;

		// Token: 0x040000BC RID: 188
		protected Panel pnlSearch;

		// Token: 0x040000BD RID: 189
		protected DropDownList ddlGrade;

		// Token: 0x040000BE RID: 190
		protected DropDownList ddlDutyMonth;

		// Token: 0x040000BF RID: 191
		protected DropDownList ddlBrackets;

		// Token: 0x040000C0 RID: 192
		protected HiddenField hidExcel;

		// Token: 0x040000C1 RID: 193
		protected Label lblmsg;

		// Token: 0x040000C2 RID: 194
		protected Panel pnlXExamine;

		// Token: 0x040000C3 RID: 195
		protected Button btnXE;
	}
}

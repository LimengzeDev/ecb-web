using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSBD.BLL;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSBD.Web.xsbd
{
	// Token: 0x0200000B RID: 11
	public class GK_ExamScore_list : AdminCommonJC
	{
		// Token: 0x06000054 RID: 84 RVA: 0x000085A8 File Offset: 0x000067A8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindSelect();
				this.Bind();
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000085D0 File Offset: 0x000067D0
		public void BindSelect()
		{
			DataTable dataTable = this.bll_ExamScore.BindSelete("班级", "班级").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.ddlClass.Items.Add(new ListItem(dataRow["班级"] + "班", string.Concat(dataRow["班级"])));
			}
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000086B0 File Offset: 0x000068B0
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GK_ExamScore");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField;
			if (this.ddlOrderType.SelectedValue == "1")
			{
				orderField = this.ddlOrderName.SelectedValue;
			}
			else
			{
				orderField = this.ddlOrderName.SelectedValue + " DESC";
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00008790 File Offset: 0x00006990
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			if (!string.IsNullOrEmpty(this.txtSchool.Text.Trim()))
			{
				stringBuilder.Append(" and  录取院校 like '" + this.txtSchool.Text.Trim() + "%'");
			}
			if (this.ddlClass.SelectedValue != "-1")
			{
				stringBuilder.Append(" and  班级 = '" + this.ddlClass.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				stringBuilder.Append(" and  姓名 like '" + this.txtName.Text.Trim() + "%'");
			}
			if (!string.IsNullOrEmpty(this.txtLow.Text.Trim()))
			{
				if (this.ddlType.SelectedValue == "1")
				{
					stringBuilder.Append(" and  本科总分>= '" + this.txtLow.Text.Trim() + "'");
				}
				else if (this.ddlType.SelectedValue == "2")
				{
					stringBuilder.Append(" and  专科总分>= '" + this.txtLow.Text.Trim() + "'");
				}
			}
			if (!string.IsNullOrEmpty(this.txtHigh.Text.Trim()))
			{
				if (this.ddlType.SelectedValue == "1")
				{
					stringBuilder.Append(" and  本科总分<= '" + this.txtHigh.Text.Trim() + "'");
				}
				else if (this.ddlType.SelectedValue == "2")
				{
					stringBuilder.Append(" and  专科总分<= '" + this.txtHigh.Text.Trim() + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000089CB File Offset: 0x00006BCB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000089D5 File Offset: 0x00006BD5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000089E0 File Offset: 0x00006BE0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				string str = DataBinder.Eval(e.Row.DataItem, "班级").ToString();
				Label label = (Label)e.Row.FindControl("lblClassNo");
				label.Text = str + "班";
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00008A48 File Offset: 0x00006C48
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataSet dataSet = this.bll_ExamScore.ExeclOut(this.GetWhere());
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生报到表.xls";
				DataToExcel.ExportEasy(dataSet.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生报到表.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00008B34 File Offset: 0x00006D34
		protected void ddlOrderName_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00008B3E File Offset: 0x00006D3E
		protected void ddlOrderType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400004B RID: 75
		private GK_ExamScore bll_ExamScore = new GK_ExamScore();

		// Token: 0x0400004C RID: 76
		protected HtmlForm form1;

		// Token: 0x0400004D RID: 77
		protected Panel pnlButtons;

		// Token: 0x0400004E RID: 78
		protected DropDownList ddlClass;

		// Token: 0x0400004F RID: 79
		protected DropDownList ddlOrderName;

		// Token: 0x04000050 RID: 80
		protected DropDownList ddlOrderType;

		// Token: 0x04000051 RID: 81
		protected TextBox txtName;

		// Token: 0x04000052 RID: 82
		protected TextBox txtSchool;

		// Token: 0x04000053 RID: 83
		protected DropDownList ddlType;

		// Token: 0x04000054 RID: 84
		protected TextBox txtLow;

		// Token: 0x04000055 RID: 85
		protected TextBox txtHigh;

		// Token: 0x04000056 RID: 86
		protected Button btnSearch;

		// Token: 0x04000057 RID: 87
		protected Button btnExport;

		// Token: 0x04000058 RID: 88
		protected GridView gvInfo;

		// Token: 0x04000059 RID: 89
		protected AspNetPager AspNetPager1;
	}
}

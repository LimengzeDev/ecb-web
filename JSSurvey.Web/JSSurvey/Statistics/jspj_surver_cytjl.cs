using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey.Statistics
{
	// Token: 0x02000011 RID: 17
	public class jspj_surver_cytjl : AdminCommonJC
	{
		// Token: 0x0600007F RID: 127 RVA: 0x0000976C File Offset: 0x0000796C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindSurver();
				this.BindGrade();
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000979C File Offset: 0x0000799C
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassInfos", this.GetWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("JC_ClassInfos", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "OrderId", null);
			this.gvInfo.DataBind();
			if (this.gvInfo.Rows.Count > 0)
			{
				this.btnExport.Visible = true;
				this.btnExportAll.Visible = true;
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00009848 File Offset: 0x00007A48
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("SchoolId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()) && this.ddlGrade.SelectedValue != Guid.Empty.ToString())
			{
				stringBuilder.AppendLine(" and GradeID='" + this.ddlGrade.SelectedValue + "' ");
			}
			if (string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()) || this.ddlGrade.SelectedValue == Guid.Empty.ToString())
			{
				Guid empty = Guid.Empty;
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable = new jspj_survey().GetList("Id='" + this.ddlSurvey.SelectedValue + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					empty = new Guid(dataTable.Rows[0]["TermId"].ToString());
				}
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(empty);
				StringBuilder stringBuilder3 = new StringBuilder();
				if (model != null)
				{
					DataTable dataTable2 = GetRecordByPageOrder.GetModel("JC_GradeInfos inner join jspj_survey_grade on JC_GradeInfos.GradeCode=jspj_survey_grade.GradeCode and jspj_survey_grade.Id='" + this.ddlSurvey.SelectedValue + "'", "GradeName,JC_GradeInfos.ID", string.Concat(new object[]
					{
						"SchoolColumnId=",
						model.SchoolColumnId,
						" and SchoolYear='",
						model.SchoolYear,
						"' order by orderId"
					}), null).Tables[0];
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (string.IsNullOrEmpty(stringBuilder3.ToString()))
						{
							stringBuilder3.Append("'" + dataRow["ID"] + "'");
						}
						else
						{
							stringBuilder3.Append(",'" + dataRow["ID"] + "'");
						}
					}
					stringBuilder.AppendLine(" and GradeID in (" + stringBuilder3.ToString() + ") ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00009B30 File Offset: 0x00007D30
		private void BindGrade()
		{
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue.Trim()))
			{
				Guid empty = Guid.Empty;
				StringBuilder stringBuilder = new StringBuilder();
				this.ddlGrade.Items.Clear();
				DataTable dataTable = new jspj_survey().GetList("Id='" + this.ddlSurvey.SelectedValue + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					empty = new Guid(dataTable.Rows[0]["TermId"].ToString());
				}
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(empty);
				if (model != null)
				{
					this.ddlGrade.DataSource = GetRecordByPageOrder.GetModel("JC_GradeInfos inner join jspj_survey_grade on JC_GradeInfos.GradeCode=jspj_survey_grade.GradeCode and jspj_survey_grade.Id='" + this.ddlSurvey.SelectedValue + "'", "GradeName,JC_GradeInfos.ID", string.Concat(new object[]
					{
						"SchoolColumnId=",
						model.SchoolColumnId,
						" and SchoolYear='",
						model.SchoolYear,
						"' order by orderId"
					}), null);
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataValueField = "ID";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("==请选择年级==", Guid.Empty.ToString()));
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00009CD4 File Offset: 0x00007ED4
		private void BindSurver()
		{
			jspj_survey jspj_survey = new jspj_survey();
			this.ddlSurvey.Items.Clear();
			this.ddlSurvey.DataSource = jspj_survey.GetList(string.Concat(new object[]
			{
				"SchoolColumnId=",
				base.modelAreaUser.ColumnID,
				" and StartDate<='",
				DateTime.Now,
				"'and TermId='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"'order by CreateDate desc"
			})).Tables[0];
			this.ddlSurvey.DataTextField = "Title";
			this.ddlSurvey.DataValueField = "ID";
			this.ddlSurvey.DataBind();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00009DB8 File Offset: 0x00007FB8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Guid classID = new Guid(dataRowView["ID"].ToString());
				Label label = e.Row.FindControl("lalClassSize") as Label;
				label.Text = this.ClassSize(classID).ToString();
				Label label2 = e.Row.FindControl("lalPrticipation") as Label;
				label2.Text = this.Prticipation(classID).ToString();
				TextBox textBox = e.Row.FindControl("txtParticipationRate") as TextBox;
				Label label3 = e.Row.FindControl("lalParticipationRate") as Label;
				if (label.Text == "0" || label2.Text == "0")
				{
					textBox.Width = 10;
					label3.Text = "0%";
				}
				else
				{
					textBox.Width = (int)(10.0 + (double)this.Prticipation(classID) / double.Parse(this.ClassSize(classID).ToString()) * 200.0);
					label3.Text = string.Format("{0:N2}", Convert.ToDouble(((double)this.Prticipation(classID) / double.Parse(this.ClassSize(classID).ToString()) * 100.0).ToString("0.00")).ToString()) + "%";
				}
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00009F88 File Offset: 0x00008188
		private int ClassSize(Guid ClassID)
		{
			return new YunEdu.BLL.JC_StudentInfos().GetRecordCount("ClassID='" + ClassID + "'");
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00009FBC File Offset: 0x000081BC
		private int Prticipation(Guid ClassID)
		{
			return this.bll_Surver_Detail.GetRecordCount(string.Concat(new object[]
			{
				" ClassID='",
				ClassID,
				"' and SurveyId='",
				this.ddlSurvey.SelectedValue,
				"'"
			}));
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000A018 File Offset: 0x00008218
		public StringBuilder NotInvolved(Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ClassSize(ClassID) == this.Prticipation(ClassID))
			{
				stringBuilder.Append("已全部参与");
			}
			else
			{
				DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
				{
					" ClassID='",
					ClassID,
					"' and ID not in (select UserId from jspj_survey_detail where ClassID='",
					ClassID,
					"' and SurveyId='",
					this.ddlSurvey.SelectedValue,
					"')"
				})).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (string.IsNullOrEmpty(stringBuilder.ToString()))
					{
						stringBuilder.Append(dataRow["studentName"]);
					}
					else
					{
						stringBuilder.Append("、" + dataRow["studentName"]);
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000A170 File Offset: 0x00008370
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000A17C File Offset: 0x0000837C
		protected void ddlSurvey_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue.Trim()))
			{
				this.BindGrade();
			}
			else
			{
				this.ddlGrade.Items.Clear();
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择年级==", Guid.Empty.ToString()));
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000A1F0 File Offset: 0x000083F0
		public void JoiningTable()
		{
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_ClassInfos", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "ClassName 班级,ID", this.GetWhereExcel(), "OrderId", null).Tables[0];
			dataTable.Columns.Add("班级人数", typeof(string));
			dataTable.Columns.Add("参与人数", typeof(string));
			dataTable.Columns.Add("参与率", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = this.ClassSize((Guid)dataRow["ID"]);
				int num2 = this.Prticipation((Guid)dataRow["ID"]);
				dataRow["班级人数"] = num.ToString();
				dataRow["参与人数"] = num2.ToString();
				if (num == 0 || num2 == 0)
				{
					dataRow["参与率"] = "0%";
				}
				else
				{
					dataRow["参与率"] = string.Format("{0:N2}", Convert.ToDouble(((double)this.Prticipation((Guid)dataRow["ID"]) / double.Parse(num.ToString()) * 100.0).ToString("0.00")).ToString()) + "%";
				}
			}
			dataTable.Columns.Remove("rowId");
			dataTable.Columns.Remove("ID");
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "参与统计率.xls";
			DataToExcel.ExportEasy(dataTable, "班级,班级人数,参与人数,参与率", text, base.Server.MapPath("/"));
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("参与统计率.xls"));
			string filename = base.Server.MapPath(text);
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000A4A0 File Offset: 0x000086A0
		public void JoiningTableAll()
		{
			DataTable dataTable = GetRecordByPageOrder.GetModel("JC_ClassInfos", "ClassName 班级,ID", this.GetWhereExcel() + " order by OrderId", null).Tables[0];
			dataTable.Columns.Add("班级人数", typeof(string));
			dataTable.Columns.Add("参与人数", typeof(string));
			dataTable.Columns.Add("参与率", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = this.ClassSize((Guid)dataRow["ID"]);
				int num2 = this.Prticipation((Guid)dataRow["ID"]);
				dataRow["班级人数"] = num.ToString();
				dataRow["参与人数"] = num2.ToString();
				if (num == 0 || num2 == 0)
				{
					dataRow["参与率"] = "0%";
				}
				else
				{
					dataRow["参与率"] = string.Format("{0:N2}", Convert.ToDouble(((double)this.Prticipation((Guid)dataRow["ID"]) / double.Parse(num.ToString()) * 100.0).ToString("0.00")).ToString()) + "%";
				}
			}
			dataTable.Columns.Remove("ID");
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "参与统计率.xls";
			DataToExcel.ExportEasy(dataTable, "班级,班级人数,参与人数,参与率", text, base.Server.MapPath("/"));
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("参与统计率.xls"));
			string filename = base.Server.MapPath(text);
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000A730 File Offset: 0x00008930
		private string GetWhereExcel()
		{
			StringBuilder stringBuilder = new StringBuilder("SchoolId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()) && this.ddlGrade.SelectedValue != Guid.Empty.ToString())
			{
				stringBuilder.AppendLine(" and GradeID='" + this.ddlGrade.SelectedValue + "' ");
			}
			else if (string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()) || this.ddlGrade.SelectedValue == Guid.Empty.ToString())
			{
				Guid empty = Guid.Empty;
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable = new jspj_survey().GetList("Id='" + this.ddlSurvey.SelectedValue + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					empty = new Guid(dataTable.Rows[0]["TermId"].ToString());
				}
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(empty);
				StringBuilder stringBuilder3 = new StringBuilder();
				if (model != null)
				{
					DataTable dataTable2 = GetRecordByPageOrder.GetModel("JC_GradeInfos inner join jspj_survey_grade on JC_GradeInfos.GradeCode=jspj_survey_grade.GradeCode and jspj_survey_grade.Id='" + this.ddlSurvey.SelectedValue + "'", "GradeName,JC_GradeInfos.ID", string.Concat(new object[]
					{
						"SchoolColumnId=",
						model.SchoolColumnId,
						" and SchoolYear='",
						model.SchoolYear,
						"' order by orderId"
					}), null).Tables[0];
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (string.IsNullOrEmpty(stringBuilder3.ToString()))
						{
							stringBuilder3.Append("'" + dataRow["ID"] + "'");
						}
						else
						{
							stringBuilder3.Append(",'" + dataRow["ID"] + "'");
						}
					}
				}
				stringBuilder.AppendLine(" and GradeID in (" + stringBuilder3.ToString() + ") ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000AA1C File Offset: 0x00008C1C
		protected void btnExport_Click(object sender, EventArgs e)
		{
			this.JoiningTable();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000AA26 File Offset: 0x00008C26
		protected void btnExportAll_Click(object sender, EventArgs e)
		{
			this.JoiningTableAll();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000AA30 File Offset: 0x00008C30
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040000BA RID: 186
		private jspj_survey_detail bll_Surver_Detail = new jspj_survey_detail();

		// Token: 0x040000BB RID: 187
		protected HtmlForm form1;

		// Token: 0x040000BC RID: 188
		protected Panel pnlSearch;

		// Token: 0x040000BD RID: 189
		protected DropDownList ddlSurvey;

		// Token: 0x040000BE RID: 190
		protected DropDownList ddlGrade;

		// Token: 0x040000BF RID: 191
		protected Button btnExport;

		// Token: 0x040000C0 RID: 192
		protected Button btnExportAll;

		// Token: 0x040000C1 RID: 193
		protected GridView gvInfo;

		// Token: 0x040000C2 RID: 194
		protected Panel pnlButtons;

		// Token: 0x040000C3 RID: 195
		protected AspNetPager AspNetPager1;
	}
}

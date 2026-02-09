using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Common;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey.Statistics
{
	// Token: 0x02000013 RID: 19
	public class jspj_surver_tjjg : AdminCommonJC
	{
		// Token: 0x06000095 RID: 149 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindSurver();
				this.BindGrade();
				this.BindClass();
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		private void Bind()
		{
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_Subjects inner join Site_Dictionary on DictTypeId=28 and DictValue=SubjectCode inner join UserInfos on UserNo=TeacherNo", "UserInfos.TName,DictText,SubjectCode,UserId,TeacherNo", this.GetWhere(), null).Tables[0];
			JSSurvey.Model.jspj_survey model = this.bllSurvey.GetModel(new Guid(this.ddlSurvey.SelectedValue));
			if (model != null)
			{
				DataTable dataTable2 = new JSSurvey.BLL.jspj_model_level().GetList("ModelId='" + model.ModelId + "'").Tables[0];
				dataTable2.PrimaryKey = new DataColumn[]
				{
					dataTable2.Columns["Id"]
				};
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dictionary.Add(dataRow["Id"].ToString(), dataRow["name"].ToString());
					dataTable.Columns.Add(dataRow["Id"].ToString(), typeof(string));
				}
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					double num = (double)this.bllSurvey_detail.GetRecordCount(string.Concat(new object[]
					{
						"SurveyId='",
						model.Id,
						"'and SubjectCode='",
						dataRow["SubjectCode"],
						"'and TeacherUserId='",
						dataRow["UserId"],
						"'and ClassId='",
						this.ddlClass.SelectedValue,
						"'"
					}));
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						double num2 = (double)this.bllSurvey_detail.GetRecordCount(string.Concat(new object[]
						{
							"SurveyId='",
							model.Id,
							"'and SubjectCode='",
							dataRow["SubjectCode"],
							"' and TeacherUserId='",
							dataRow["UserId"],
							"'and levelId='",
							keyValuePair.Key,
							"'and ClassId='",
							this.ddlClass.SelectedValue,
							"'"
						}));
						if (num == 0.0)
						{
							dataRow[keyValuePair.Key] = "0%";
						}
						else
						{
							dataRow[keyValuePair.Key] = Math.Round(num2 / num * 100.0, 2).ToString() + "%";
						}
					}
				}
				this.gvInfo.Columns.Clear();
				BoundField boundField = new BoundField();
				boundField.HeaderText = "科目";
				boundField.DataField = "DictText";
				this.gvInfo.Columns.Add(boundField);
				TemplateField templateField = new TemplateField();
				templateField.HeaderTemplate = new GridViewTemplate(DataControlRowType.Header, "教师");
				templateField.ItemTemplate = new GridViewTemplate(DataControlRowType.DataRow, "liEdit", "");
				this.gvInfo.Columns.Add(templateField);
				foreach (object obj3 in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj3;
					if (dictionary.Keys.Contains(dataColumn.ColumnName))
					{
						BoundField boundField2 = new BoundField();
						boundField2.DataField = dataColumn.ColumnName;
						boundField2.HeaderText = dictionary[dataColumn.ColumnName];
						this.gvInfo.Columns.Add(boundField2);
					}
				}
			}
			this.gvInfo.DataSource = dataTable;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000B30C File Offset: 0x0000950C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("JC_Subjects.ColumnId='" + base.modelAreaUser.ColumnID + "' and StatusCode=1");
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()) && this.ddlGrade.SelectedValue != Guid.Empty.ToString())
			{
				stringBuilder.AppendLine(" and GradeID='" + this.ddlGrade.SelectedValue + "' ");
			}
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue.Trim()) && this.ddlClass.SelectedValue != Guid.Empty.ToString())
			{
				stringBuilder.AppendLine(" and ClassID='" + this.ddlClass.SelectedValue + "'  ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000B41C File Offset: 0x0000961C
		private void BindSurver()
		{
			JSSurvey.BLL.jspj_survey jspj_survey = new JSSurvey.BLL.jspj_survey();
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

		// Token: 0x06000099 RID: 153 RVA: 0x0000B500 File Offset: 0x00009700
		private void BindGrade()
		{
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue.Trim()))
			{
				Guid empty = Guid.Empty;
				StringBuilder stringBuilder = new StringBuilder();
				this.ddlGrade.Items.Clear();
				DataTable dataTable = new JSSurvey.BLL.jspj_survey().GetList("Id='" + this.ddlSurvey.SelectedValue + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					empty = new Guid(dataTable.Rows[0]["TermId"].ToString());
				}
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(empty);
				if (model != null)
				{
					YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlGrade, YunEdu.Common.GetRecordByPageOrder.GetModel("JC_GradeInfos inner join jspj_survey_grade on JC_GradeInfos.GradeCode=jspj_survey_grade.GradeCode and jspj_survey_grade.Id='" + this.ddlSurvey.SelectedValue + "'", "GradeName,JC_GradeInfos.ID", string.Concat(new object[]
					{
						"SchoolColumnId=",
						model.SchoolColumnId,
						" and SchoolYear='",
						model.SchoolYear,
						"' order by orderId"
					}), null).Tables[0], "", "GradeName", "ID", "请选择", "");
				}
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000B66C File Offset: 0x0000986C
		private void BindClass()
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()))
			{
				DataTable dt = new YunEdu.BLL.JC_ClassInfos().GetList(0, " GradeId='" + this.ddlGrade.SelectedValue + "'", "orderId").Tables[0];
				YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "id", "请选择", "");
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000B6F1 File Offset: 0x000098F1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000B6FB File Offset: 0x000098FB
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000B705 File Offset: 0x00009905
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
			this.btnExport.Visible = true;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000B71C File Offset: 0x0000991C
		protected void ddlSurvey_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue.Trim()))
			{
				this.BindGrade();
			}
			else
			{
				this.ddlGrade.Items.Clear();
				this.ddlGrade.Items.Insert(0, new ListItem("==年级==", Guid.Empty.ToString()));
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000B790 File Offset: 0x00009990
		protected void btnExport_Click(object sender, EventArgs e)
		{
			JSSurvey.Model.jspj_survey model = this.bllSurvey.GetModel(new Guid(this.ddlSurvey.SelectedValue));
			if (model != null)
			{
				string path = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + model.Title + ".xls";
				new ExcelHelper().ExportByWeb(this.hidData.Value, model.Title + ".xls");
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(model.Title + ".xls", Encoding.UTF8));
				string filename = base.Server.MapPath(path);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000B884 File Offset: 0x00009A84
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Literal literal = e.Row.FindControl("liEdit") as Literal;
				if (literal != null)
				{
					literal.Text = string.Concat(new object[]
					{
						"<a href=\"javascript:void(0)\" onclick=\"Edit('",
						DataBinder.Eval(e.Row.DataItem, "UserId"),
						"','",
						this.ddlSurvey.SelectedValue,
						"','",
						this.ddlClass.SelectedValue,
						"','",
						DataBinder.Eval(e.Row.DataItem, "SubjectCode"),
						"')\">",
						DataBinder.Eval(e.Row.DataItem, "TName"),
						"</a>"
					});
				}
			}
		}

		// Token: 0x040000D0 RID: 208
		private JSSurvey.BLL.jspj_survey_detail bllSurvey_detail = new JSSurvey.BLL.jspj_survey_detail();

		// Token: 0x040000D1 RID: 209
		private JSSurvey.Model.jspj_survey_detail modelSurver_detail = new JSSurvey.Model.jspj_survey_detail();

		// Token: 0x040000D2 RID: 210
		private JSSurvey.BLL.jspj_survey bllSurvey = new JSSurvey.BLL.jspj_survey();

		// Token: 0x040000D3 RID: 211
		protected HtmlForm form1;

		// Token: 0x040000D4 RID: 212
		protected Panel pnlSearch;

		// Token: 0x040000D5 RID: 213
		protected DropDownList ddlSurvey;

		// Token: 0x040000D6 RID: 214
		protected DropDownList ddlGrade;

		// Token: 0x040000D7 RID: 215
		protected DropDownList ddlClass;

		// Token: 0x040000D8 RID: 216
		protected Button btnSearch;

		// Token: 0x040000D9 RID: 217
		protected Button btnExport;

		// Token: 0x040000DA RID: 218
		protected CustomValidator CustomValidator2;

		// Token: 0x040000DB RID: 219
		protected GridView gvInfo;

		// Token: 0x040000DC RID: 220
		protected HiddenField hidData;
	}
}

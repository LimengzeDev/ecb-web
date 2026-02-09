using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000027 RID: 39
	public class Student_TimeTable : AdminCommonJC
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x0000FF0C File Offset: 0x0000E10C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.strStudentId = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000FF77 File Offset: 0x0000E177
		protected void Page_Render(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000FF84 File Offset: 0x0000E184
		private void BindData()
		{
			Guid studentId = default(Guid);
			YunEdu.Model.JC_Timetable jc_Timetable = null;
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(this.strStudentId));
			if (model != null)
			{
				studentId = model.ID;
				jc_Timetable = new YunEdu.Model.JC_Timetable();
				jc_Timetable.ClassID = model.ClassID;
				jc_Timetable.TermID = base.ModelTermInfos(model.ColumnId.ToString()).ID;
				jc_Timetable.SchoolColumnID = model.ColumnId;
				jc_Timetable.SchoolColumnPath = model.ColumnPath;
			}
			if (jc_Timetable != null && jc_Timetable.TermID != Guid.Empty && jc_Timetable.ClassID != Guid.Empty)
			{
				YunEdu.Model.JC_TermInfos model2 = new YunEdu.BLL.JC_TermInfos().GetModel(jc_Timetable.TermID);
				this.lblTitle.Text = string.Concat(new string[]
				{
					new YunEdu.BLL.BM_Areas().GetModel(int.Parse(jc_Timetable.SchoolColumnID.ToString())).AreaName,
					" [",
					model2.SchoolYear,
					"]",
					model2.TermName,
					" ",
					new YunEdu.BLL.JC_ClassInfos().GetModel(jc_Timetable.ClassID).ClassName,
					"课程表"
				});
				DataTable dataTable = new YunEdu.BLL.JC_Timetable().GetList(string.Concat(new object[]
				{
					"ClassID='",
					jc_Timetable.ClassID,
					"' and TermID='",
					jc_Timetable.TermID,
					"'"
				})).Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					for (int j = 0; j < 13; j++)
					{
						this.dictionary.Add("Subject" + dataTable.Rows[i]["Weekday"] + j, this.GetSubjectName(dataTable.Rows[i]["Class" + j].ToString(), dataTable.Rows[i]["Weekday"].ToString(), j, jc_Timetable.TermID, studentId));
					}
				}
				if (dataTable.Rows.Count == 0)
				{
					for (int i = 1; i < 8; i++)
					{
						for (int j = 0; j < 13; j++)
						{
							this.dictionary.Add("Subject" + i + j, "<span style=\"color:red\"></span>");
						}
					}
				}
			}
			else
			{
				this.infoTable.Visible = false;
				base.ClientScript.RegisterStartupScript(base.GetType(), "list", "<script>$(function(){$(\"#list\").text(\"暂无数据！\");})</script>");
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000102CC File Offset: 0x0000E4CC
		private string GetSubjectName(string obj, string weekday, int child, Guid termId, Guid studentId)
		{
			string result = "";
			if (obj == "AMStudy")
			{
				result = "早自习";
			}
			else if (obj == "CM")
			{
				result = "班会";
			}
			else if (obj == "0")
			{
				result = "自习";
			}
			else if (string.IsNullOrEmpty(obj))
			{
				DataSet list = new YunEdu.BLL.JC_UserTimeTable().GetList(string.Concat(new object[]
				{
					"UserID='",
					studentId,
					"' and TermID='",
					termId,
					"' and Weekday='",
					weekday,
					"'"
				}));
				if (list.Tables[0].Rows.Count > 0 && list.Tables[0].Rows[0]["Class" + child] != null)
				{
					YunEdu.Model.JC_ElectiveCourses model = new YunEdu.BLL.JC_ElectiveCourses().GetModel((Guid)list.Tables[0].Rows[0]["Class" + child]);
					if (model != null)
					{
						result = "<span style=\"color:red\">" + model.CourseName + "</span>";
					}
				}
			}
			else
			{
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28 and DictValue='" + obj + "'");
				if (list.Tables[0].Rows.Count > 0)
				{
					result = list.Tables[0].Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000104CF File Offset: 0x0000E6CF
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040001AD RID: 429
		public Dictionary<string, string> dictionary = new Dictionary<string, string>();

		// Token: 0x040001AE RID: 430
		private string strStudentId = Guid.Empty.ToString();

		// Token: 0x040001AF RID: 431
		protected HtmlForm form1;

		// Token: 0x040001B0 RID: 432
		protected Button btnSearch;

		// Token: 0x040001B1 RID: 433
		protected Label lblTitle;

		// Token: 0x040001B2 RID: 434
		protected HtmlTable infoTable;

		// Token: 0x040001B3 RID: 435
		protected HtmlTableRow tr9;

		// Token: 0x040001B4 RID: 436
		protected HtmlTableRow tr10;

		// Token: 0x040001B5 RID: 437
		protected HtmlTableRow tr11;

		// Token: 0x040001B6 RID: 438
		protected HtmlTableRow tr12;
	}
}

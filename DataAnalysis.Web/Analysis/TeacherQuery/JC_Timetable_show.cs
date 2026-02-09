using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x02000036 RID: 54
	public class JC_Timetable_show : Page
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00012638 File Offset: 0x00010838
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00012694 File Offset: 0x00010894
		private void Show()
		{
			YunEdu.Model.JC_Timetable model = new YunEdu.BLL.JC_Timetable().GetModel(new Guid(this.id));
			if (model != null)
			{
				YunEdu.Model.JC_TermInfos model2 = new YunEdu.BLL.JC_TermInfos().GetModel(model.TermID);
				this.lblTitle.Text = string.Concat(new string[]
				{
					new YunEdu.BLL.BM_Areas().GetModel(int.Parse(model.SchoolColumnID.ToString())).AreaName,
					" [",
					model2.SchoolYear,
					"]",
					model2.TermName,
					" ",
					new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID).ClassName,
					"课程表"
				});
				DataTable dataTable = new YunEdu.BLL.JC_Timetable().GetList(string.Concat(new object[]
				{
					"ClassID='",
					model.ClassID,
					"' and TermID='",
					model.TermID,
					"'"
				})).Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					for (int j = 0; j < 13; j++)
					{
						this.dictionary.Add("Subject" + dataTable.Rows[i]["Weekday"] + j, this.GetSubjectName(dataTable.Rows[i]["Class" + j].ToString()));
					}
				}
			}
			else
			{
				this.infoTable.Visible = false;
				base.ClientScript.RegisterStartupScript(base.GetType(), "list", "<script>$(function(){$(\"#list\").text(\"暂无数据！\");})</script>");
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00012898 File Offset: 0x00010A98
		private string GetSubjectName(string obj)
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

		// Token: 0x04000225 RID: 549
		public string id = string.Empty;

		// Token: 0x04000226 RID: 550
		public Dictionary<string, string> dictionary = new Dictionary<string, string>();

		// Token: 0x04000227 RID: 551
		protected HtmlForm form1;

		// Token: 0x04000228 RID: 552
		protected Label lblTitle;

		// Token: 0x04000229 RID: 553
		protected HtmlTable infoTable;

		// Token: 0x0400022A RID: 554
		protected HtmlTableRow tr9;

		// Token: 0x0400022B RID: 555
		protected HtmlTableRow tr10;

		// Token: 0x0400022C RID: 556
		protected HtmlTableRow tr11;

		// Token: 0x0400022D RID: 557
		protected HtmlTableRow tr12;
	}
}

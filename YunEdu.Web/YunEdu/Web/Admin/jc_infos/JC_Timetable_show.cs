using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B0 RID: 432
	public class JC_Timetable_show : AdminCommonJC
	{
		// Token: 0x06000C8E RID: 3214 RVA: 0x001145F0 File Offset: 0x001127F0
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

		// Token: 0x06000C8F RID: 3215 RVA: 0x00114644 File Offset: 0x00112844
		private void Show()
		{
			YunEdu.Model.JC_Timetable jc_Timetable = null;
			if (this.id == string.Empty)
			{
				if (base.RoleLevel.Contains(7.ToString()))
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
					if (model != null)
					{
						DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("IsCurrentTerm='True' and SchoolColumnId=" + model.ColumnId);
						if (list.Tables[0].Rows.Count > 0)
						{
							jc_Timetable = new YunEdu.Model.JC_Timetable();
							jc_Timetable.ClassID = model.ClassID;
							jc_Timetable.TermID = new Guid(list.Tables[0].Rows[0]["ID"].ToString());
							jc_Timetable.SchoolColumnID = model.ColumnId;
							jc_Timetable.SchoolColumnPath = model.ColumnPath;
						}
					}
				}
			}
			else
			{
				jc_Timetable = new YunEdu.BLL.JC_Timetable().GetModel(new Guid(this.id));
			}
			if (jc_Timetable != null)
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
						this.dictionary.Add("Subject" + dataTable.Rows[i]["Weekday"] + j, this.GetSubjectName(dataTable.Rows[i]["Class" + j].ToString()));
					}
				}
				return;
			}
			this.infoTable.Visible = false;
			base.ClientScript.RegisterStartupScript(base.GetType(), "list", "<script>$(function(){$(\"#list\").text(\"暂无数据！\");})</script>");
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00114914 File Offset: 0x00112B14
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

		// Token: 0x04001AEC RID: 6892
		public string id = string.Empty;

		// Token: 0x04001AED RID: 6893
		public Dictionary<string, string> dictionary = new Dictionary<string, string>();

		// Token: 0x04001AEE RID: 6894
		protected HtmlForm form1;

		// Token: 0x04001AEF RID: 6895
		protected Label lblTitle;

		// Token: 0x04001AF0 RID: 6896
		protected HtmlTable infoTable;

		// Token: 0x04001AF1 RID: 6897
		protected HtmlTableRow tr9;

		// Token: 0x04001AF2 RID: 6898
		protected HtmlTableRow tr10;

		// Token: 0x04001AF3 RID: 6899
		protected HtmlTableRow tr11;

		// Token: 0x04001AF4 RID: 6900
		protected HtmlTableRow tr12;
	}
}

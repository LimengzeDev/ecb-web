using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B1 RID: 433
	public class JC_Timetable_student : AdminCommonJC
	{
		// Token: 0x06000C92 RID: 3218 RVA: 0x001149E3 File Offset: 0x00112BE3
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x001149F4 File Offset: 0x00112BF4
		private void BindData()
		{
			YunEdu.Model.JC_StudentInfos jc_StudentInfos = null;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos().GetModel(base.StudentId);
			}
			DataTable dataTable = new DataTable();
			new DataTable();
			YunEdu.Model.JC_ClassInfos model;
			if (jc_StudentInfos != null && (model = new YunEdu.BLL.JC_ClassInfos().GetModel(jc_StudentInfos.ClassID)) != null)
			{
				this.lblTitle.Text = model.ClassName;
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					this.lblTitle.Text = string.Concat(new string[]
					{
						"[",
						jc_TermInfos.SchoolYear,
						"]",
						jc_TermInfos.TermName,
						" ",
						this.lblTitle.Text
					});
					dataTable = new YunEdu.BLL.JC_Timetable().GetTimetableByStudent(jc_StudentInfos.ID, jc_TermInfos.ID);
					dataTable.PrimaryKey = new DataColumn[]
					{
						dataTable.Columns["Class"],
						dataTable.Columns["Weekday"]
					};
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<table id=\"infoTable\" cellspacing=\"1\" cellpadding=\"3\">");
			stringBuilder.AppendLine("<tr><th colspan=\"2\">节次\\星期</th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			for (int i = 0; i < 13; i++)
			{
				stringBuilder.Append("<tr>");
				int num = i;
				switch (num)
				{
				case 0:
					stringBuilder.Append("<th>早读</th>");
					break;
				case 1:
					stringBuilder.Append("<th rowspan=\"4\">上午</th>");
					break;
				default:
					if (num != 5)
					{
						switch (num)
						{
						case 9:
							stringBuilder.Append("<th>晚读</th>");
							break;
						case 10:
							stringBuilder.Append("<th rowspan=\"3\">晚自习</th>");
							break;
						}
					}
					else
					{
						stringBuilder.Append("<th rowspan=\"4\">下午</th>");
					}
					break;
				}
				stringBuilder.Append("<th>" + i + "</th>");
				int j = 1;
				while (j <= 7)
				{
					if (dataTable.Rows.Count <= 0)
					{
						goto IL_2E1;
					}
					DataRow dataRow = dataTable.Rows.Find(new object[]
					{
						i,
						j
					});
					if (dataRow == null)
					{
						goto IL_2E1;
					}
					stringBuilder.Append(string.Concat(new object[]
					{
						"<td",
						(dataRow["Mark"].ToString() == "userTimetable") ? " style=\"color:red;\"" : "",
						">",
						dataRow["SubjectName"],
						"</td>"
					}));
					IL_2EE:
					j++;
					continue;
					IL_2E1:
					stringBuilder.Append("<td></td>");
					goto IL_2EE;
				}
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</table>");
			this.litTimeTable.Text = stringBuilder.ToString();
		}

		// Token: 0x04001AF5 RID: 6901
		public Dictionary<string, string> dictionary = new Dictionary<string, string>();

		// Token: 0x04001AF6 RID: 6902
		protected HtmlForm form1;

		// Token: 0x04001AF7 RID: 6903
		protected Label lblTitle;

		// Token: 0x04001AF8 RID: 6904
		protected Literal litTimeTable;
	}
}

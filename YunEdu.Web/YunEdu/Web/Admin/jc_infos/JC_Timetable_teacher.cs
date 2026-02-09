using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B2 RID: 434
	public class JC_Timetable_teacher : AdminCommonJC
	{
		// Token: 0x06000C95 RID: 3221 RVA: 0x00114D4B File Offset: 0x00112F4B
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00114D5C File Offset: 0x00112F5C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.modelTermInfos == null || new YunEdu.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new object[]
			{
				"SchoolYear='",
				this.modelTermInfos.SchoolYear,
				"'AND TeacherNo='",
				base.UserName,
				"'AND SchoolId=",
				this.modelTermInfos.SchoolColumnId
			})) == 0)
			{
				this.btnEdit.Visible = false;
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00114DE0 File Offset: 0x00112FE0
		private void Show()
		{
			this.modelTermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			Guid termID = Guid.Empty;
			if (this.modelTermInfos != null)
			{
				this.lblTitle.Text = "[" + this.modelTermInfos.SchoolYear + "]" + this.modelTermInfos.TermName;
				termID = this.modelTermInfos.ID;
			}
			DataTable teacherTimetable = new YunEdu.BLL.JC_TeacherTimetable().GetTeacherTimetable(termID, base.UserName);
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
				for (int j = 1; j <= 7; j++)
				{
					DataRow[] array = teacherTimetable.Select(string.Concat(new object[]
					{
						"Class=",
						i,
						" AND Weekday=",
						j
					}));
					if (array.Length > 0)
					{
						stringBuilder.Append("<td" + (bool.Parse(array[0]["IsMajor"].ToString()) ? "" : " style=\"color:blue;\"") + ">");
						foreach (DataRow dataRow in array)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								dataRow["ClassName"],
								"&nbsp;",
								dataRow["SubjectName"],
								"、"
							}));
						}
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
						stringBuilder.AppendLine("</td>");
					}
					else
					{
						stringBuilder.Append("<td></td>");
					}
				}
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</table>");
			this.litTimeTable.Text = stringBuilder.ToString();
		}

		// Token: 0x04001AF9 RID: 6905
		private YunEdu.Model.JC_TermInfos modelTermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04001AFA RID: 6906
		protected HtmlForm form1;

		// Token: 0x04001AFB RID: 6907
		protected Button btnEdit;

		// Token: 0x04001AFC RID: 6908
		protected Label lblTitle;

		// Token: 0x04001AFD RID: 6909
		protected Literal litTimeTable;
	}
}

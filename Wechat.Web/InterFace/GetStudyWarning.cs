using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200002D RID: 45
	public class GetStudyWarning : IHttpHandler
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00015568 File Offset: 0x00013768
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (!(text == "GetList"))
					{
						if (text == "GetHighcharts")
						{
							if (!string.IsNullOrEmpty(context.Request["testidlist"]))
							{
								context.Response.Write(this.GetHighcharts(context));
							}
						}
					}
					else
					{
						context.Response.Write(this.GetList(context));
					}
				}
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0001561C File Offset: 0x0001381C
		public string GetList(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["testid"], out empty);
			int schoolid = 0;
			YunEdu.Model.JC_Tests model = new YunEdu.BLL.JC_Tests().GetModel(empty);
			if (model != null)
			{
				schoolid = model.SchoolColumnId.Value;
			}
			string text = this.acj.UserId;
			if (this.acj.RoleLevel.Contains(8.ToString()))
			{
				DataSet listByParentsUserID = new YunEdu.BLL.JC_StudentInfos().GetListByParentsUserID(this.acj.UserId);
				if (listByParentsUserID.Tables[0].Rows.Count > 0)
				{
					text = listByParentsUserID.Tables[0].Rows[0]["ID"].ToString();
				}
			}
			StringBuilder stringBuilder = new StringBuilder("<table>");
			StringBuilder stringBuilder2 = new StringBuilder("<tr>");
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			DataSet studyWarningTopTestlit = new YunEdu.BLL.JC_TestScores().GetStudyWarningTopTestlit(schoolid, text, 3, empty.ToString());
			if (studyWarningTopTestlit.Tables[0].Rows.Count > 0)
			{
				studyWarningTopTestlit.Tables[0].DefaultView.Sort = "rowid desc";
				stringBuilder2.AppendLine("<th>科目</th><th></th>");
			}
			foreach (object obj in studyWarningTopTestlit.Tables[0].DefaultView.ToTable().Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder4.Append("'" + dataRow["TestID"] + "',");
				stringBuilder2.Append("<td>" + dataRow["TestName"] + "</td>");
			}
			if (stringBuilder4.Length > 0)
			{
				stringBuilder4.Remove(stringBuilder4.Length - 1, 1);
			}
			stringBuilder2.AppendLine("</tr>");
			stringBuilder.Append(stringBuilder2.ToString());
			DataTable dataTable = new YunEdu.BLL.JC_TestScores().GetStudyWarning(text, stringBuilder4.ToString()).Tables[0];
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["TestID"],
				dataTable.Columns["SubjectName"]
			};
			DataTable dataTable2 = dataTable.DefaultView.ToTable(true, new string[]
			{
				"SubjectName"
			});
			for (int i = 0; i < dataTable2.Rows.Count; i++)
			{
				StringBuilder stringBuilder5 = new StringBuilder();
				stringBuilder5.AppendLine("<tr><td rowspan=\"4\">");
				stringBuilder5.AppendLine("<ul class=\"nav\">");
				stringBuilder5.AppendLine("<li role=\"presentation\">");
				stringBuilder5.AppendLine(string.Concat(new object[]
				{
					"<a class=\"dropdown-toggle\" data-toggle=\"dropdown\" href=\"#\" role=\"button\" aria-haspopup=\"true\" onclick='showHighcharts(this,\"",
					stringBuilder4.ToString().Replace("'", "|"),
					"\",\"",
					dataTable2.Rows[i][0],
					"\")' aria-expanded=\"false\">",
					dataTable2.Rows[i][0],
					"<span class=\"caret\"></span></a>"
				}));
				stringBuilder5.AppendLine("<ul class=\"dropdown-menu\"><li><div></div><span class=\"close\" aria-hidden=\"true\">×</span></li></ul>");
				stringBuilder5.AppendLine("</a>");
				stringBuilder5.AppendLine("</li>");
				stringBuilder5.AppendLine("</ul>");
				stringBuilder5.AppendLine("</td></tr>");
				StringBuilder stringBuilder6 = new StringBuilder("<tr><th>分数</th>");
				StringBuilder stringBuilder7 = new StringBuilder("<tr><th>班排</th>");
				StringBuilder stringBuilder8 = new StringBuilder("<tr><th>年排</th>");
				foreach (object obj2 in studyWarningTopTestlit.Tables[0].DefaultView.ToTable().Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					DataRow dataRow2 = dataTable.Rows.Find(new object[]
					{
						dataRow["TestID"],
						dataTable2.Rows[i][0]
					});
					if (dataRow2 != null)
					{
						stringBuilder6.AppendLine("<td>" + dataRow2["Score"] + "</td>");
						stringBuilder7.AppendLine("<td>" + dataRow2["classrank"] + "</td>");
						stringBuilder8.AppendLine("<td>" + dataRow2["graderank"] + "</td>");
					}
					else
					{
						stringBuilder6.AppendLine("<td></td>");
						stringBuilder7.AppendLine("<td></td>");
						stringBuilder8.AppendLine("<td></td>");
					}
				}
				stringBuilder6.AppendLine("</tr>");
				stringBuilder7.AppendLine("</tr>");
				stringBuilder8.AppendLine("</tr>");
				if (dataTable2.Rows[i][0].ToString() == "总分")
				{
					stringBuilder3.Append(stringBuilder5.ToString() + stringBuilder6.ToString() + stringBuilder7.ToString() + stringBuilder8.ToString());
				}
				else
				{
					stringBuilder.Append(stringBuilder5.ToString() + stringBuilder6.ToString() + stringBuilder7.ToString() + stringBuilder8.ToString());
				}
			}
			stringBuilder.Append(stringBuilder3.ToString());
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00015C90 File Offset: 0x00013E90
		public string GetHighcharts(HttpContext context)
		{
			string result;
			if (!string.IsNullOrEmpty(context.Request["subjectname"]))
			{
				Dictionary<string, StringBuilder> userRank = new YunEdu.BLL.JC_TestScores().GetUserRank(this.acj.UserId, context.Request["testidlist"].Replace("|", "'"), context.Request["subjectname"]);
				result = JsonConvert.SerializeObject(userRank);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00015D10 File Offset: 0x00013F10
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000D1 RID: 209
		private AdminCommonJC acj = new AdminCommonJC();
	}
}

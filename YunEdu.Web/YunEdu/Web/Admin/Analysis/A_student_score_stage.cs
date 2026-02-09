using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000047 RID: 71
	public class A_student_score_stage : AdminCommonJC
	{
		// Token: 0x0600019A RID: 410 RVA: 0x0001A718 File Offset: 0x00018918
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!Guid.TryParse(base.Request.QueryString["testId"], out this.TestId) || !Guid.TryParse(base.Request.QueryString["gradeId"], out this.gradeId) || !int.TryParse(base.Request.QueryString["startScore"], out this.startScore) || !int.TryParse(base.Request.QueryString["endScore"], out this.endScore) || !int.TryParse(base.Request.QueryString["stageScore"], out this.stageScore))
			{
				return;
			}
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0001A7E4 File Offset: 0x000189E4
		private void BindData()
		{
			YunEdu.Model.JC_Tests model = this.bll_test.GetModel(this.TestId);
			YunEdu.Model.JC_GradeInfos model2 = this.bll_gradeInfos.GetModel(this.gradeId);
			if (model != null)
			{
				DataSet stageStat = this.bll_testScore.GetStageStat(this.TestId, "", this.startScore, this.endScore, this.stageScore);
				if (stageStat != null && stageStat.Tables.Count > 0 && stageStat.Tables[0].Rows.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<table id='stage'>");
					stringBuilder.Append(string.Concat(new string[]
					{
						"<tr><th nowrap=\"nowrap\" align=\"center\" colspan='",
						stageStat.Tables[0].Columns.Count.ToString(),
						"'>",
						model2.GradeName,
						"\"",
						model.TestName,
						"\"各班成绩分段表</th></tr>"
					}));
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<th colspan='2' rowspan='3'></th>");
					for (int i = 2; i < stageStat.Tables[0].Columns.Count; i++)
					{
						string columnName = stageStat.Tables[0].Columns[i].ColumnName;
						int length;
						if (columnName.Contains("以"))
						{
							length = columnName.IndexOf("以");
						}
						else
						{
							length = columnName.IndexOf("~");
						}
						stringBuilder.Append("<th align=\"center\" nowrap=\"nowrap\">" + columnName.Substring(0, length) + "</th>");
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("<tr>");
					for (int j = 2; j < stageStat.Tables[0].Columns.Count; j++)
					{
						string columnName2 = stageStat.Tables[0].Columns[j].ColumnName;
						if (columnName2.Contains("以"))
						{
							stringBuilder.Append("<th align=\"center\" nowrap=\"nowrap\">以</th>");
						}
						else
						{
							stringBuilder.Append("<th nowrap=\"nowrap\" align=\"center\">|</th>");
						}
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("<tr>");
					for (int k = 2; k < stageStat.Tables[0].Columns.Count; k++)
					{
						string columnName3 = stageStat.Tables[0].Columns[k].ColumnName;
						int num;
						if (columnName3.Contains("以"))
						{
							num = columnName3.IndexOf("以");
						}
						else
						{
							num = columnName3.IndexOf("~");
						}
						stringBuilder.Append("<th align=\"center\" nowrap=\"nowrap\">" + columnName3.Substring(num + 1) + "</th>");
					}
					stringBuilder.Append("</tr>");
					foreach (object obj in stageStat.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						for (int l = 0; l < 2; l++)
						{
							stringBuilder.Append("<tr>");
							if (l < 1)
							{
								stringBuilder.AppendFormat("<td nowrap=\"nowrap\" rowspan=\"2\">{0}</td>", dataRow["ClassName"]);
								stringBuilder.AppendFormat("<td nowrap=\"nowrap\">人数</td>", new object[0]);
								for (int m = 2; m < stageStat.Tables[0].Columns.Count; m++)
								{
									if (dataRow[m] == null || string.IsNullOrEmpty(dataRow[m].ToString()))
									{
										stringBuilder.Append("<td nowrap=\"nowrap\"></td>");
									}
									else
									{
										stringBuilder.AppendFormat("<td nowrap=\"nowrap\" TDataType=\"Int\">{0}</td>", dataRow[m].ToString());
									}
								}
							}
							else
							{
								stringBuilder.AppendFormat("<td nowrap=\"nowrap\">累计</td>", new object[0]);
								int num2 = 0;
								for (int n = 2; n < stageStat.Tables[0].Columns.Count; n++)
								{
									if (dataRow[n] == null || string.IsNullOrEmpty(dataRow[n].ToString()))
									{
										stringBuilder.Append("<td nowrap=\"nowrap\"></td>");
									}
									else
									{
										num2 += int.Parse(dataRow[n].ToString());
										stringBuilder.AppendFormat("<td nowrap=\"nowrap\" TDataType=\"Int\">{0}</td>", num2.ToString());
									}
								}
							}
							stringBuilder.Append("</tr>");
						}
					}
					stringBuilder.Append("</table>");
					this.litStageStat.Text = stringBuilder.ToString();
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001ACE8 File Offset: 0x00018EE8
		protected void btnExport_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_Tests model = this.bll_test.GetModel(this.TestId);
			YunEdu.Model.JC_GradeInfos model2 = this.bll_gradeInfos.GetModel(this.gradeId);
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb(this.litStageStat.Text, model2.GradeName + "\"" + model.TestName + "\"各班成绩分段表.xls");
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001AD4C File Offset: 0x00018F4C
		protected void btnSendWX_Click(object sender, EventArgs e)
		{
			DataSet list = this.bll_test.GetList("ID='" + this.TestId + "'");
			YunEdu.Model.JC_Tests model = this.bll_test.GetModel(this.TestId);
			if (model != null && list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				string text = "http://" + HttpContext.Current.Request.Url.Authority + "/m/yun/m_student_score_stage.html";
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					YunEdu.Model.JC_ClassInfos model2 = jc_ClassInfos.GetModel(new Guid(dataRow["ClassID"].ToString()));
					if (model2 != null)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "成绩分段统计";
						qyArticlesNews.description = "发布了" + model.TestName + "成绩分段统计";
						qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/myTestScore.png";
						qyArticlesNews.url = string.Concat(new object[]
						{
							text,
							"?testId=",
							this.TestId,
							"&classId=",
							model2.ID,
							"&startScore=",
							this.startScore.ToString(),
							"&endScore=",
							this.endScore.ToString(),
							"&stageScore=",
							this.stageScore.ToString()
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.成绩查询, "");
						qyNewsMessage.touser = model2.TeacherNo;
						qySendMessageApi.SendMessage(qyNewsMessage);
					}
				}
			}
		}

		// Token: 0x040002D0 RID: 720
		private YunEdu.BLL.JC_Tests bll_test = new YunEdu.BLL.JC_Tests();

		// Token: 0x040002D1 RID: 721
		private YunEdu.BLL.JC_GradeInfos bll_gradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040002D2 RID: 722
		private YunEdu.BLL.JC_TestScores bll_testScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x040002D3 RID: 723
		private Guid TestId;

		// Token: 0x040002D4 RID: 724
		private Guid gradeId;

		// Token: 0x040002D5 RID: 725
		private int startScore;

		// Token: 0x040002D6 RID: 726
		private int endScore;

		// Token: 0x040002D7 RID: 727
		private int stageScore;

		// Token: 0x040002D8 RID: 728
		protected HtmlForm form1;

		// Token: 0x040002D9 RID: 729
		protected Button btnSendWX;

		// Token: 0x040002DA RID: 730
		protected Button btnExport;

		// Token: 0x040002DB RID: 731
		protected Literal litStageStat;
	}
}

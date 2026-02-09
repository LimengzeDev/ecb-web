using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000CB RID: 203
	public class A_student_TestsScore_analysis : AdminCommonJC
	{
		// Token: 0x0600058D RID: 1421 RVA: 0x0007A454 File Offset: 0x00078654
		protected void Page_Load(object sender, EventArgs e)
		{
			string testId = "";
			string gradeId = "";
			string classId = "";
			if (base.Request.QueryString["testId"] != null)
			{
				testId = base.Request.QueryString["testId"];
			}
			if (base.Request.QueryString["gradeId"] != null)
			{
				gradeId = base.Request.QueryString["gradeId"];
			}
			if (base.Request.QueryString["classId"] != null)
			{
				classId = base.Request.QueryString["classId"];
			}
			if (base.Request.QueryString["classProp"] != null)
			{
				string text = base.Request.QueryString["classProp"];
			}
			if (base.Request.QueryString["testId"] != null)
			{
				testId = base.Request.QueryString["testId"];
			}
			if (base.Request.QueryString["adoc"] != null)
			{
				int.TryParse(base.Request.QueryString["adoc"], out this.adoc);
			}
			if (base.Request.QueryString["bdoc"] != null)
			{
				int.TryParse(base.Request.QueryString["bdoc"], out this.bdoc);
			}
			if (base.Request.QueryString["cdoc"] != null)
			{
				int.TryParse(base.Request.QueryString["cdoc"], out this.cdoc);
			}
			if (base.Request.QueryString["ddoc"] != null)
			{
				int.TryParse(base.Request.QueryString["ddoc"], out this.ddoc);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["schoolid"]))
			{
				this.schoolid = base.Request.QueryString["schoolid"];
			}
			this.BindData(testId, gradeId, classId);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0007A674 File Offset: 0x00078874
		private void BindData(string testId, string gradeId, string classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bllTestScore.GetTestsBySubject(classId, gradeId, testId).Tables[0];
			if (base.Request.QueryString["url"] != null && base.Request.QueryString["url"] == "AdministrativeRegionTest")
			{
				DataTable dtAvg = this.bllTestScore.GetSchoolNumAvg(testId, this.schoolid).Tables[0];
				DataSet model = GetRecordByPageOrder.GetModel("JC_TestScores inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and ScoreType=1 inner join JC_StudentInfos stu on stu.ID=JC_TestScores.UserID inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnId", "SUM(JC_TestScores.ScoreTotal)ScoreTotal,stu.ColumnId", string.Concat(new string[]
				{
					"TestID='",
					testId,
					"'",
					(!string.IsNullOrEmpty(this.schoolid)) ? ("AND stu.ColumnId=" + this.schoolid) : string.Empty,
					" group by JC_TestScores.UserID,stu.ColumnId"
				}), null);
				DataSet model2 = GetRecordByPageOrder.GetModel("JC_TestScores  inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and ScoreType=1 inner join JC_StudentInfos stu on stu.ID=JC_TestScores.UserID inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnId", "ScoreTotal,SubjectCode,stu.ColumnId", "TestID='" + testId + "'" + ((!string.IsNullOrEmpty(this.schoolid)) ? ("AND stu.ColumnId=" + this.schoolid) : string.Empty), null);
				stringBuilder.Append(this.GetRegionHTML(testId, string.Empty, "总分", dtAvg, model));
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					stringBuilder.Append(this.GetRegionHTML(testId, dataTable.Rows[i]["dictValue"].ToString(), dataTable.Rows[i]["dictText"].ToString(), dtAvg, model2));
				}
			}
			else
			{
				DataTable dtAvg2 = this.bllTestScore.GetNumAvg(testId, gradeId, classId).Tables[0];
				DataSet model3 = GetRecordByPageOrder.GetModel("JC_TestScores inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and JC_TestScores.ClassID=JC_Tests.ClassID and ScoreType=1", "SUM(JC_TestScores.ScoreTotal)ScoreTotal,JC_TestScores.ClassID", string.Concat(new string[]
				{
					"TestID='",
					testId,
					"'",
					(classId != string.Empty) ? ("and JC_Tests.ClassID='" + classId + "'") : string.Empty,
					" group by UserID,JC_TestScores.ClassID"
				}), null);
				DataSet model4 = GetRecordByPageOrder.GetModel("JC_TestScores  inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and JC_TestScores.ClassID=JC_Tests.ClassID and ScoreType = 1", "ScoreTotal,SubjectCode,JC_Tests.ClassID", "TestID='" + testId + "'" + ((classId != string.Empty) ? ("and JC_Tests.ClassID='" + classId + "'") : string.Empty), null);
				stringBuilder.Append(this.GetHtml(testId, gradeId, classId, string.Empty, "总分", dtAvg2, model3));
				for (int j = 0; j < dataTable.Rows.Count; j++)
				{
					stringBuilder.Append(this.GetHtml(testId, gradeId, classId, dataTable.Rows[j]["dictValue"].ToString(), dataTable.Rows[j]["dictText"].ToString(), dtAvg2, model4));
				}
			}
			if (stringBuilder.ToString() == string.Empty)
			{
				this.litMsg.Text = "<div style=\"text-align:left;border:1px solid #666;line-height:21px;\">暂时没有成绩</div>";
			}
			else
			{
				this.litScore.Text = stringBuilder.ToString();
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0007A9CC File Offset: 0x00078BCC
		private string GetHtml(string testId, string gradeId, string classId, string subjectcode, string subjectName, DataTable dtAvg, DataSet dsPopulation)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bllTestScore.GetScoreRank(classId, gradeId, testId, subjectcode).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				if (this.adoc > 0)
				{
					num = (double)dataTable.Rows.Count * ((double)this.adoc * 0.01);
					num4 = (double)dataTable.Rows[0]["total"];
					if (dataTable.Rows.Count > 1)
					{
						num5 = (double)dataTable.Rows[Convert.ToInt32(num) - 1]["total"];
					}
					else
					{
						num5 = (double)dataTable.Rows[0]["total"];
					}
				}
				if (this.bdoc > 0 && dataTable.Rows.Count > 1)
				{
					num2 = (double)dataTable.Rows.Count * ((double)this.bdoc * 0.01);
					num6 = (double)dataTable.Rows[Convert.ToInt32(num)]["total"];
					num7 = (double)dataTable.Rows[Convert.ToInt32(num + num2) - 1]["total"];
				}
				if (this.cdoc > 0 && dataTable.Rows.Count > 2)
				{
					num3 = (double)dataTable.Rows.Count * ((double)this.cdoc * 0.01);
					num8 = (double)dataTable.Rows[Convert.ToInt32(num + num2)]["total"];
					num9 = (double)dataTable.Rows[Convert.ToInt32(num + num2 + num3) - 1]["total"];
				}
				if (this.ddoc > 0 && dataTable.Rows.Count > 3)
				{
					int num12 = Convert.ToInt32(num + num2 + num3);
					int count = dataTable.Rows.Count;
					num10 = (double)dataTable.Rows[(num12 >= dataTable.Rows.Count) ? (dataTable.Rows.Count - 1) : num12]["total"];
					num11 = (double)dataTable.Rows[dataTable.Rows.Count - 1]["total"];
				}
				stringBuilder.Append("<dl>");
				stringBuilder.Append("<dt style=\"font-weight:bold;font-size:14px;\">科目：" + subjectName + "</dt>");
				stringBuilder.Append("<dd>");
				stringBuilder.Append("<table cellspacing=\"0\" cellpadding=\"4\" rules=\"all\" border=\"1\" style=\"background-color:White;text-align:center;border-width:1px;border-style:solid;width:100%;border-collapse:collapse;\" >");
				stringBuilder.Append("<tr style=\"color:#333333;background-color:#EFF7FF;border-style:None;\">");
				stringBuilder.Append("<th></th><th></th><th></th><th></th>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<th>A档(",
					this.adoc,
					"%)</th><th>B档(",
					this.bdoc,
					"%)</th><th>C档(",
					this.cdoc,
					"%)</th><th>D档(",
					this.ddoc,
					"%)</th>"
				}));
				stringBuilder.Append("</tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<th></th><th></th>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<th>人数</th><th>平均分</th><th>",
					num4,
					" - ",
					num5,
					"</th><th>",
					num6,
					" - ",
					num7,
					"</th><th>",
					num8,
					" - ",
					num9,
					"</th><th>",
					num10,
					" - ",
					num11,
					"</th>"
				}));
				stringBuilder.Append("</tr>");
				int num13 = 0;
				double num14 = 0.0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				StringBuilder stringBuilder2 = new StringBuilder();
				if (!string.IsNullOrEmpty(subjectcode))
				{
					stringBuilder2.Append(" and SubjectCode='" + subjectcode + "'");
				}
				DataRow[] array = dtAvg.Select("SubjectCode='" + subjectcode + "'");
				for (int i = 0; i < array.Length; i++)
				{
					if (dsPopulation.Tables[0].Rows.Count > 0)
					{
						double num19 = double.Parse(array[i]["Population"].ToString());
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num4,
							" and ScoreTotal>=",
							num5,
							" and ClassID='",
							array[i]["ClassID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count2;
						num15 += (count2 = dsPopulation.Tables[0].DefaultView.Count);
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num6,
							" and ScoreTotal>=",
							num7,
							" and ClassID='",
							array[i]["ClassID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count3;
						num16 += (count3 = dsPopulation.Tables[0].DefaultView.Count);
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num8,
							" and ScoreTotal>=",
							num9,
							" and ClassID='",
							array[i]["ClassID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count4;
						num17 += (count4 = dsPopulation.Tables[0].DefaultView.Count);
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num10,
							" and ScoreTotal>=",
							num11,
							" and ClassID='",
							array[i]["ClassID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count5;
						num18 += (count5 = dsPopulation.Tables[0].DefaultView.Count);
						stringBuilder.Append("<tr style=\"background-color:White;height:30px;\">");
						stringBuilder.Append("<td>" + array[i]["TestName"] + "</td>");
						stringBuilder.Append("<td>" + array[i]["ClassName"] + "</td>");
						stringBuilder.Append("<td>" + array[i]["Population"] + "人</td>");
						stringBuilder.Append("<td>" + array[i]["ClassAvg"] + "</td>");
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count2,
							"人 &nbsp;",
							Math.Round((double)count2 / num19 * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count3,
							"人 &nbsp;",
							Math.Round((double)count3 / num19 * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count4,
							"人 &nbsp;",
							Math.Round((double)count4 / num19 * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count5,
							"人 &nbsp;",
							Math.Round((double)count5 / num19 * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append("</tr>");
					}
					num13 += int.Parse(array[i]["Population"].ToString());
					num14 += double.Parse(array[i]["ClassAvg"].ToString());
				}
				stringBuilder.Append("<tr style=\"background-color:White;height:30px;\">");
				stringBuilder.Append("<th></th>");
				stringBuilder.Append("<th>全年级</th>");
				stringBuilder.Append("<th>" + num13 + "人</th>");
				stringBuilder.Append("<th>" + Math.Round(num14 / (double)array.Length, 2) + "</th>");
				stringBuilder.Append("<th>" + num15 + "人</th>");
				stringBuilder.Append("<th>" + num16 + "人</th>");
				stringBuilder.Append("<th>" + num17 + "人</th>");
				stringBuilder.Append("<th>" + num18 + "人</th>");
				stringBuilder.Append("</tr>");
				stringBuilder.Append("</table>");
				stringBuilder.Append("</dd>");
				stringBuilder.Append("</dl>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0007B530 File Offset: 0x00079730
		private string GetRegionHTML(string testId, string subjectcode, string subjectName, DataTable dtAvg, DataSet dsPopulation)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bllTestScore.GetScoreRank(string.Empty, string.Empty, testId, subjectcode).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				if (this.adoc > 0)
				{
					num = (double)dataTable.Rows.Count * ((double)this.adoc * 0.01);
					num4 = (double)dataTable.Rows[0]["total"];
					if (dataTable.Rows.Count > 1)
					{
						num5 = (double)dataTable.Rows[Convert.ToInt32(num) - 1]["total"];
					}
					else
					{
						num5 = (double)dataTable.Rows[0]["total"];
					}
				}
				if (this.bdoc > 0 && dataTable.Rows.Count > 1)
				{
					num2 = (double)dataTable.Rows.Count * ((double)this.bdoc * 0.01);
					num6 = (double)dataTable.Rows[Convert.ToInt32(num)]["total"];
					num7 = (double)dataTable.Rows[Convert.ToInt32(num + num2) - 1]["total"];
				}
				if (this.cdoc > 0 && dataTable.Rows.Count > 2)
				{
					num3 = (double)dataTable.Rows.Count * ((double)this.cdoc * 0.01);
					num8 = (double)dataTable.Rows[Convert.ToInt32(num + num2)]["total"];
					num9 = (double)dataTable.Rows[Convert.ToInt32(num + num2 + num3) - 1]["total"];
				}
				if (this.ddoc > 0 && dataTable.Rows.Count > 3)
				{
					int num12 = Convert.ToInt32(num + num2 + num3);
					int count = dataTable.Rows.Count;
					num10 = (double)dataTable.Rows[(num12 >= dataTable.Rows.Count) ? (dataTable.Rows.Count - 1) : num12]["total"];
					num11 = (double)dataTable.Rows[dataTable.Rows.Count - 1]["total"];
				}
				stringBuilder.Append("<dl>");
				stringBuilder.Append("<dt style=\"font-weight:bold;font-size:14px;\">科目：" + subjectName + "</dt>");
				stringBuilder.Append("<dd>");
				stringBuilder.Append("<table cellspacing=\"0\" cellpadding=\"4\" rules=\"all\" border=\"1\" style=\"background-color:White;border-width:1px;border-style:solid;width:100%;border-collapse:collapse;\" >");
				stringBuilder.Append("<tr align=\"center\" style=\"color:#333333;background-color:#EFF7FF;border-style:None;\">");
				stringBuilder.Append("<th></th><th></th><th></th><th></th>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<th>A档(",
					this.adoc,
					"%)</th><th>B档(",
					this.bdoc,
					"%)</th><th>C档(",
					this.cdoc,
					"%)</th><th>D档(",
					this.ddoc,
					"%)</th>"
				}));
				stringBuilder.Append("</tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<th></th><th></th>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<th>人数</th><th>平均分</th><th>",
					num4,
					" - ",
					num5,
					"</th><th>",
					num6,
					" - ",
					num7,
					"</th><th>",
					num8,
					" - ",
					num9,
					"</th><th>",
					num10,
					" - ",
					num11,
					"</th>"
				}));
				stringBuilder.Append("</tr>");
				int num13 = 0;
				double num14 = 0.0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				StringBuilder stringBuilder2 = new StringBuilder();
				if (!string.IsNullOrEmpty(subjectcode))
				{
					stringBuilder2.Append(" and SubjectCode='" + subjectcode + "'");
				}
				DataRow[] array = dtAvg.Select("SubjectCode='" + subjectcode + "'");
				for (int i = 0; i < array.Length; i++)
				{
					if (dsPopulation.Tables[0].Rows.Count > 0)
					{
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num4,
							" and ScoreTotal>=",
							num5,
							" and ColumnID='",
							array[i]["ColumnID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count2;
						num15 += (count2 = dsPopulation.Tables[0].DefaultView.Count);
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num6,
							" and ScoreTotal>=",
							num7,
							" and ColumnID='",
							array[i]["ColumnID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count3;
						num16 += (count3 = dsPopulation.Tables[0].DefaultView.Count);
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num8,
							" and ScoreTotal>=",
							num9,
							" and ColumnID='",
							array[i]["ColumnID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count4;
						num17 += (count4 = dsPopulation.Tables[0].DefaultView.Count);
						dsPopulation.Tables[0].DefaultView.RowFilter = string.Concat(new object[]
						{
							"ScoreTotal <= ",
							num10,
							" and ScoreTotal>=",
							num11,
							" and ColumnID='",
							array[i]["ColumnID"].ToString(),
							"'",
							stringBuilder2.ToString()
						});
						int count5;
						num18 += (count5 = dsPopulation.Tables[0].DefaultView.Count);
						stringBuilder.Append("<tr style=\"background-color:White;height:30px;\">");
						stringBuilder.Append("<td>" + array[i]["TestName"] + "</td>");
						stringBuilder.Append("<td>" + array[i]["SchoolName"] + "</td>");
						stringBuilder.Append("<td>" + array[i]["Population"] + "人</td>");
						stringBuilder.Append("<td>" + array[i]["SchoolAvg"] + "</td>");
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count2,
							"人 &nbsp;",
							Math.Round((double)count2 / double.Parse(array[i]["Population"].ToString()) * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count3,
							"人 &nbsp;",
							Math.Round((double)count3 / double.Parse(array[i]["Population"].ToString()) * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count4,
							"人 &nbsp;",
							Math.Round((double)count4 / double.Parse(array[i]["Population"].ToString()) * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td>",
							count5,
							"人 &nbsp;",
							Math.Round((double)count5 / double.Parse(array[i]["Population"].ToString()) * 100.0, 2),
							"%</td>"
						}));
						stringBuilder.Append("</tr>");
					}
					num13 += int.Parse(array[i]["Population"].ToString());
					num14 += double.Parse(array[i]["SchoolAvg"].ToString());
				}
				stringBuilder.Append("<tr style=\"background-color:White;height:30px;\">");
				stringBuilder.Append("<th></th>");
				stringBuilder.Append("<th>全学校</th>");
				stringBuilder.Append("<th>" + num13 + "人</th>");
				stringBuilder.Append("<th>" + Math.Round(num14 / (double)dtAvg.Rows.Count, 2) + "</th>");
				stringBuilder.Append("<th align=\"center\">" + num15 + "人</th>");
				stringBuilder.Append("<th align=\"center\">" + num16 + "人</th>");
				stringBuilder.Append("<th align=\"center\">" + num17 + "人</th>");
				stringBuilder.Append("<th align=\"center\">" + num18 + "人</th>");
				stringBuilder.Append("</tr>");
				stringBuilder.Append("</table>");
				stringBuilder.Append("</dd>");
				stringBuilder.Append("</dl>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0007C0E0 File Offset: 0x0007A2E0
		protected void btnExport_Click(object sender, EventArgs e)
		{
			A_student_TestsScore_analysis.GridViewToExcel(this.litScore, "application/ms-excel", DateTime.Now.ToString("yyyyMMddhhmmss") + "成绩分档分析.xls");
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0007C11C File Offset: 0x0007A31C
		public static void GridViewToExcel(Control ctrl, string FileType, string FileName)
		{
			HttpContext.Current.Response.Charset = "GB2312";
			HttpContext.Current.Response.ContentEncoding = Encoding.UTF8;
			HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(FileName, Encoding.UTF8).ToString());
			HttpContext.Current.Response.ContentType = FileType;
			ctrl.Page.EnableViewState = false;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			ctrl.RenderControl(writer);
			HttpContext.Current.Response.Write(stringWriter.ToString());
			HttpContext.Current.Response.End();
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0007C1D3 File Offset: 0x0007A3D3
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x04000B1C RID: 2844
		private JC_TestScores bllTestScore = new JC_TestScores();

		// Token: 0x04000B1D RID: 2845
		private int adoc;

		// Token: 0x04000B1E RID: 2846
		private int bdoc;

		// Token: 0x04000B1F RID: 2847
		private int cdoc;

		// Token: 0x04000B20 RID: 2848
		private int ddoc;

		// Token: 0x04000B21 RID: 2849
		private string schoolid = "";

		// Token: 0x04000B22 RID: 2850
		protected HtmlForm form1;

		// Token: 0x04000B23 RID: 2851
		protected Button btnExport;

		// Token: 0x04000B24 RID: 2852
		protected Literal litScore;

		// Token: 0x04000B25 RID: 2853
		protected Literal litMsg;
	}
}

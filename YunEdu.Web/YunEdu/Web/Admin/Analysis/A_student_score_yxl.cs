using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x0200011C RID: 284
	public class A_student_score_yxl : AdminCommonJC
	{
		// Token: 0x06000790 RID: 1936 RVA: 0x000A480C File Offset: 0x000A2A0C
		protected void Page_Load(object sender, EventArgs e)
		{
			string testId = "";
			string gradeId = "";
			string classId = "";
			string classProp = "";
			string schoolid = "";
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
				classProp = base.Request.QueryString["classProp"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["schoolid"]))
			{
				schoolid = base.Request.QueryString["schoolid"];
			}
			this.BindData(testId, gradeId, classId, classProp, schoolid);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x000A492C File Offset: 0x000A2B2C
		private void BindData(string testId, string gradeId, string classId, string classProp, string schoolid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = null;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				dataSet = this.bllTestScore.GetYxl(new Guid(base.UserId), testId);
			}
			else if (base.Request.QueryString["url"] != null && base.Request.QueryString["url"] == "AdministrativeRegionTest")
			{
				DataSet yxl = this.bllTestScore.GetYxl(testId, schoolid);
				if (yxl != null && yxl.Tables.Count > 0 && yxl.Tables[0].Rows.Count > 0)
				{
					DataTable dataTable = yxl.Tables[0];
					int num = 0;
					if (dataTable.Columns.Contains("总人数"))
					{
						num = 1;
					}
					int num2 = dataTable.Columns.IndexOf("SubjectName") + 1;
					string text = (dataTable.Columns.Count - num2 - num).ToString();
					stringBuilder.Append("<table cellspacing=\"0\" cellpadding=\"4\" rules=\"all\" border=\"1\" id=\"gvYXL\" style=\"background-color:White;width:100%;border-width:1px;border-style:solid;border-collapse:collapse;\">");
					stringBuilder.Append("<tr align=\"center\" style=\"color:#333333;background-color:#EFF7FF;border-style:None;font-weight:bold;\">");
					string text2 = dataTable.Rows[0]["TestID"].ToString();
					string text3 = dataTable.Rows[0]["ColumnID"].ToString();
					dataTable.DefaultView.RowFilter = string.Concat(new string[]
					{
						"TestID='",
						text2,
						"' and ColumnID='",
						text3,
						"'"
					});
					stringBuilder.Append("<th scope=\"col\" rowspan=\"2\">考试名称</th>");
					stringBuilder.Append("<th scope=\"col\" rowspan=\"2\">学校</th>");
					foreach (object obj in dataTable.DefaultView.ToTable().Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(string.Concat(new string[]
						{
							"<th scope=\"col\" colspan=\"",
							text,
							"\">",
							dataRow["SubjectName"].ToString(),
							"</th>"
						}));
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("<tr align=\"center\" style=\"color:#333333;background-color:#EFF7FF;border-style:None;font-weight:bold;\">");
					foreach (object obj2 in dataTable.DefaultView.ToTable().Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						for (int i = num2; i < dataTable.Columns.Count - num; i++)
						{
							stringBuilder.Append("<th scope=\"col\">" + dataTable.Columns[i].ColumnName + "</th>");
						}
					}
					stringBuilder.Append("</tr>");
					dataTable.DefaultView.RowFilter = "";
					text2 = "";
					text3 = "";
					foreach (object obj3 in dataTable.Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						if (string.IsNullOrEmpty(text2))
						{
							stringBuilder.Append("<tr align=\"center\" style=\"background-color:White;height:30px;\">");
							stringBuilder.Append("<td>" + dataRow3["TestName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow3["学校"] + "</td>");
						}
						else if (dataRow3["TestID"].ToString() != text2)
						{
							stringBuilder.Append("</tr>");
							stringBuilder.Append("<tr align=\"center\" style=\"background-color:White;height:30px;\">");
							stringBuilder.Append("<td>" + dataRow3["TestName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow3["学校"] + "</td>");
						}
						else if (dataRow3["ColumnID"].ToString() != text3)
						{
							stringBuilder.Append("</tr>");
							stringBuilder.Append("<tr align=\"center\" style=\"background-color:White;height:30px;\">");
							stringBuilder.Append("<td>" + dataRow3["TestName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow3["学校"] + "</td>");
						}
						text2 = dataRow3["TestID"].ToString();
						text3 = dataRow3["ColumnID"].ToString();
						string text4 = string.Empty;
						for (int j = num2; j < dataTable.Columns.Count - num; j++)
						{
							text4 = dataRow3[j].ToString();
							if (text4 != "0")
							{
								if (num == 1)
								{
									text4 = string.Concat(new object[]
									{
										Math.Round(double.Parse(dataRow3[j].ToString()) / double.Parse(dataRow3["总人数"].ToString()) * 100.0, 0),
										"% ",
										text4,
										"人"
									});
								}
								else
								{
									text4 += "%";
								}
							}
							stringBuilder.Append("<td>" + text4 + "</td>");
						}
					}
					stringBuilder.Append("</table>");
					string text5 = stringBuilder.ToString();
					this.litYXL.Text = text5;
				}
			}
			else
			{
				dataSet = this.bllTestScore.GetYxl(new Guid(gradeId), classId, testId, classProp);
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				DataTable dataTable2 = dataSet.Tables[0];
				int num3 = 0;
				if (dataTable2.Columns.Contains("总人数"))
				{
					num3 = 1;
				}
				int num4 = dataTable2.Columns.IndexOf("SubjectName") + 1;
				string text6 = (dataTable2.Columns.Count - num4 - num3).ToString();
				stringBuilder.Append("<table cellspacing=\"0\" cellpadding=\"4\" rules=\"all\" border=\"1\" id=\"gvYXL\" style=\"background-color:White;width:100%;border-width:1px;border-style:solid;border-collapse:collapse;\">");
				stringBuilder.Append("<tr align=\"center\" style=\"color:#333333;background-color:#EFF7FF;border-style:None;font-weight:bold;\">");
				string text7 = dataTable2.Rows[0]["TestID"].ToString();
				string text8 = dataTable2.Rows[0]["ClassID"].ToString();
				dataTable2.DefaultView.RowFilter = string.Concat(new string[]
				{
					"TestID='",
					text7,
					"' and ClassID='",
					text8,
					"'"
				});
				stringBuilder.Append("<th scope=\"col\" rowspan=\"2\">考试名称</th>");
				stringBuilder.Append("<th scope=\"col\" rowspan=\"2\">班级</th>");
				foreach (object obj4 in dataTable2.DefaultView.ToTable().Rows)
				{
					DataRow dataRow4 = (DataRow)obj4;
					stringBuilder.Append(string.Concat(new string[]
					{
						"<th scope=\"col\" colspan=\"",
						text6,
						"\">",
						dataRow4["SubjectName"].ToString(),
						"</th>"
					}));
				}
				stringBuilder.Append("</tr>");
				stringBuilder.Append("<tr align=\"center\" style=\"color:#333333;background-color:#EFF7FF;border-style:None;font-weight:bold;\">");
				foreach (object obj5 in dataTable2.DefaultView.ToTable().Rows)
				{
					DataRow dataRow5 = (DataRow)obj5;
					for (int k = num4; k < dataTable2.Columns.Count - num3; k++)
					{
						stringBuilder.Append("<th scope=\"col\">" + dataTable2.Columns[k].ColumnName + "</th>");
					}
				}
				stringBuilder.Append("</tr>");
				dataTable2.DefaultView.RowFilter = "";
				text7 = "";
				text8 = "";
				foreach (object obj6 in dataTable2.Rows)
				{
					DataRow dataRow6 = (DataRow)obj6;
					if (string.IsNullOrEmpty(text7))
					{
						stringBuilder.Append("<tr align=\"center\" style=\"background-color:White;height:30px;\">");
						stringBuilder.Append("<td>" + dataRow6["TestName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow6["班级"] + "</td>");
					}
					else if (dataRow6["TestID"].ToString() != text7)
					{
						stringBuilder.Append("</tr>");
						stringBuilder.Append("<tr align=\"center\" style=\"background-color:White;height:30px;\">");
						stringBuilder.Append("<td>" + dataRow6["TestName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow6["班级"] + "</td>");
					}
					else if (dataRow6["ClassID"].ToString() != text8)
					{
						stringBuilder.Append("</tr>");
						stringBuilder.Append("<tr align=\"center\" style=\"background-color:White;height:30px;\">");
						stringBuilder.Append("<td>" + dataRow6["TestName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow6["班级"] + "</td>");
					}
					text7 = dataRow6["TestID"].ToString();
					text8 = dataRow6["ClassID"].ToString();
					string text9 = string.Empty;
					for (int l = num4; l < dataTable2.Columns.Count - num3; l++)
					{
						text9 = dataRow6[l].ToString();
						if (text9 != "0")
						{
							if (num3 == 1)
							{
								text9 = string.Concat(new object[]
								{
									Math.Round(double.Parse(dataRow6[l].ToString()) / double.Parse(dataRow6["总人数"].ToString()) * 100.0, 0),
									"% ",
									text9,
									"人"
								});
							}
							else
							{
								text9 += "%";
							}
						}
						stringBuilder.Append("<td>" + text9 + "</td>");
					}
				}
				stringBuilder.Append("</table>");
				string text10 = stringBuilder.ToString();
				this.litYXL.Text = text10;
			}
			else
			{
				this.litMsg.Text = "<div style=\"text-align:left;border:1px solid #666;line-height:21px;\">&nbsp;未找到信息</div>";
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000A5548 File Offset: 0x000A3748
		protected override void OnLoadComplete(EventArgs e)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000A554C File Offset: 0x000A374C
		protected void btnExport_Click(object sender, EventArgs e)
		{
			A_student_score_yxl.GridViewToExcel(this.litYXL, "application/ms-excel", DateTime.Now.ToString("yyyyMMddhhmmss") + "班级各科优秀率.xls");
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x000A5588 File Offset: 0x000A3788
		public static void GridViewToExcel(Control ctrl, string FileType, string FileName)
		{
			HttpContext.Current.Response.Charset = "gb2312";
			HttpContext.Current.Response.ContentEncoding = Encoding.GetEncoding("GB2312");
			HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(FileName, Encoding.UTF8).ToString());
			HttpContext.Current.Response.ContentType = FileType;
			ctrl.Page.EnableViewState = false;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			ctrl.RenderControl(writer);
			HttpContext.Current.Response.Write(stringWriter.ToString());
			HttpContext.Current.Response.End();
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000A5644 File Offset: 0x000A3844
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x04000E4F RID: 3663
		private JC_TestScores bllTestScore = new JC_TestScores();

		// Token: 0x04000E50 RID: 3664
		protected HtmlForm form1;

		// Token: 0x04000E51 RID: 3665
		protected Button btnExport;

		// Token: 0x04000E52 RID: 3666
		protected Literal litYXL;

		// Token: 0x04000E53 RID: 3667
		protected Literal litMsg;
	}
}

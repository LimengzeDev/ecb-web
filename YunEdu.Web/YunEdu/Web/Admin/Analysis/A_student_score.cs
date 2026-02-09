using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000117 RID: 279
	public class A_student_score : AdminCommonJC
	{
		// Token: 0x06000773 RID: 1907 RVA: 0x000A1A4C File Offset: 0x0009FC4C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["testId"] != null)
			{
				this.strTestId = base.Request.QueryString["testId"];
			}
			if (base.Request.QueryString["gradeId"] != null)
			{
				this.strGradeId = base.Request.QueryString["gradeId"];
			}
			if (base.Request.QueryString["classId"] != null)
			{
				this.strClassId = base.Request.QueryString["classId"];
			}
			if (base.Request.QueryString["classProp"] != null)
			{
				this.strClassProp = base.Request.QueryString["classProp"];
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
			if (!string.IsNullOrEmpty(base.Request.QueryString["key"]))
			{
				this.keyword = base.Request.QueryString["key"];
			}
			if (base.Request.QueryString["pagesize"] != null && base.Request.QueryString["pagesize"] != "0")
			{
				int.TryParse(base.Request.QueryString["pagesize"], out this.PageSize);
			}
			this.strStudentId = base.Request.QueryString["studentId"];
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!base.IsPostBack)
			{
				this.BindData(this.strTestId, this.strGradeId, this.strClassId, this.strClassProp);
			}
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x000A1D24 File Offset: 0x0009FF24
		private void BindData(string testId, string gradeId, string classId, string classProp)
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			DataSet dataSet = null;
			if (!string.IsNullOrEmpty(this.strStudentId))
			{
				YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(new Guid(this.strStudentId));
				dataSet = this.bllTestScore.GetScores(model.ID, testId);
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				dataSet = this.bllTestScore.GetScores(new Guid(base.UserId), testId);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model2 = jc_StudentInfos.GetModel(base.StudentId);
				if (model2 != null)
				{
					dataSet = this.bllTestScore.GetScores(model2.ID, testId);
				}
			}
			else
			{
				if (base.Request.QueryString["url"] != null && base.Request.QueryString["url"] == "AdministrativeRegionTest")
				{
					this.btnExport.Text = "导出当前页";
					this.btnExportAll.Visible = true;
					this.pnlPage.Visible = true;
					this.AspNetPager1.RecordCount = this.bllTestScore.GetScoresRecordCount(testId, this.schoolid, this.keyword);
					this.AspNetPager1.PageSize = this.PageSize;
					dataSet = this.bllTestScore.GetScoresByPage(testId, this.schoolid, this.keyword, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex);
				}
				else
				{
					dataSet = this.bllTestScore.GetScores(new Guid(gradeId), classId, testId, classProp);
				}
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='28'");
				DataTable dataTable = new DataTable();
				dataTable.TableName = "各科各档分数线";
				dataTable.Columns.Add("subjectName", typeof(string));
				dataTable.Columns.Add("beginScoreA", typeof(double));
				dataTable.Columns.Add("endScoreA", typeof(double));
				dataTable.Columns.Add("beginScoreB", typeof(double));
				dataTable.Columns.Add("endScoreB", typeof(double));
				dataTable.Columns.Add("beginScoreC", typeof(double));
				dataTable.Columns.Add("endScoreC", typeof(double));
				dataTable.Columns.Add("beginScoreD", typeof(double));
				dataTable.Columns.Add("endScoreD", typeof(double));
				dataTable.PrimaryKey = new DataColumn[]
				{
					dataTable.Columns["subjectName"]
				};
				if (dataSet != null && dataSet.Tables.Count > 0)
				{
					if (dataSet.Tables[0].Columns.Contains("rowId"))
					{
						dataSet.Tables[0].Columns.Remove("rowId");
					}
					for (int i = 0; i < dataSet.Tables[0].Columns.Count; i++)
					{
						list.Tables[0].DefaultView.RowFilter = "DictText='" + dataSet.Tables[0].Columns[i] + "'";
						string text = (list.Tables[0].DefaultView.Count > 0) ? list.Tables[0].DefaultView[0]["DictValue"].ToString() : string.Empty;
						if ((!string.IsNullOrEmpty(text) || dataSet.Tables[0].Columns[i].ToString() == "总分") && !dataTable.Rows.Contains(dataSet.Tables[0].Columns[i]))
						{
							DataTable dataTable2 = this.bllTestScore.GetScoreRank(classId, gradeId, testId, text).Tables[0];
							if (dataTable2.Rows.Count > 0)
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
									num = (double)dataTable2.Rows.Count * ((double)this.adoc * 0.01);
									num4 = (double)dataTable2.Rows[0]["total"];
									if (dataTable2.Rows.Count > 1)
									{
										num5 = (double)dataTable2.Rows[Convert.ToInt32(num) - 1]["total"];
									}
									else
									{
										num5 = (double)dataTable2.Rows[0]["total"];
									}
								}
								if (this.bdoc > 0 && dataTable2.Rows.Count > 1)
								{
									num2 = (double)dataTable2.Rows.Count * ((double)this.bdoc * 0.01);
									num6 = (double)dataTable2.Rows[Convert.ToInt32(num)]["total"];
									num7 = (double)dataTable2.Rows[Convert.ToInt32(num + num2) - 1]["total"];
								}
								if (this.cdoc > 0 && dataTable2.Rows.Count > 2)
								{
									num3 = (double)dataTable2.Rows.Count * ((double)this.cdoc * 0.01);
									num8 = (double)dataTable2.Rows[Convert.ToInt32(num + num2)]["total"];
									num9 = (double)dataTable2.Rows[Convert.ToInt32(num + num2 + num3) - 1]["total"];
								}
								if (this.ddoc > 0 && dataTable2.Rows.Count > 3)
								{
									int num12 = Convert.ToInt32(num + num2 + num3);
									int count = dataTable2.Rows.Count;
									num10 = (double)dataTable2.Rows[(num12 >= dataTable2.Rows.Count) ? (dataTable2.Rows.Count - 1) : num12]["total"];
									num11 = (double)dataTable2.Rows[dataTable2.Rows.Count - 1]["total"];
								}
								DataRow dataRow = dataTable.NewRow();
								dataRow["subjectName"] = dataSet.Tables[0].Columns[i];
								dataRow["beginScoreA"] = num4;
								dataRow["endScoreA"] = num5;
								dataRow["beginScoreB"] = num6;
								dataRow["endScoreB"] = num7;
								dataRow["beginScoreC"] = num8;
								dataRow["endScoreC"] = num9;
								dataRow["beginScoreD"] = num10;
								dataRow["endScoreD"] = num11;
								dataTable.Rows.Add(dataRow);
							}
						}
					}
					for (int j = 0; j < dataSet.Tables[0].Rows.Count; j++)
					{
						for (int k = 0; k < dataTable.Rows.Count; k++)
						{
							if (dataSet.Tables[0].Rows[j][dataTable.Rows[k]["subjectName"].ToString()] != null)
							{
								string text2 = dataTable.Rows[k]["subjectName"].ToString();
								double num13 = 0.0;
								if (!string.IsNullOrEmpty(dataSet.Tables[0].Rows[j][text2].ToString()) && double.TryParse(dataSet.Tables[0].Rows[j][text2].ToString(), out num13))
								{
									if (num13 <= (double)dataTable.Rows[k]["beginScoreA"] && num13 >= (double)dataTable.Rows[k]["endScoreA"])
									{
										if (text2 == "总分")
										{
											dataSet.Tables[0].Rows[j]["档次"] = "A";
										}
										else
										{
											dataSet.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "A";
										}
									}
									else if (num13 <= (double)dataTable.Rows[k]["beginScoreB"] && num13 >= (double)dataTable.Rows[k]["endScoreB"])
									{
										if (text2 == "总分")
										{
											dataSet.Tables[0].Rows[j]["档次"] = "B";
										}
										else
										{
											dataSet.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "B";
										}
									}
									else if (num13 <= (double)dataTable.Rows[k]["beginScoreC"] && num13 >= (double)dataTable.Rows[k]["endScoreC"])
									{
										if (text2 == "总分")
										{
											dataSet.Tables[0].Rows[j]["档次"] = "C";
										}
										else
										{
											dataSet.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "C";
										}
									}
									else if (num13 <= (double)dataTable.Rows[k]["beginScoreD"] && num13 >= (double)dataTable.Rows[k]["endScoreD"])
									{
										if (text2 == "总分")
										{
											dataSet.Tables[0].Rows[j]["档次"] = "D";
										}
										else
										{
											dataSet.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "D";
										}
									}
								}
							}
						}
					}
				}
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Columns.Contains("StudentId"))
				{
					TemplateField templateField = new TemplateField();
					templateField.ItemTemplate = new GridViewItemplate(DataControlRowType.DataRow, "StudentId", base.Request);
					this.gvTestScores.Columns.Clear();
					this.gvTestScores.Columns.Add(templateField);
				}
				int num14 = 0;
				foreach (object obj in dataSet.Tables[0].Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!(dataColumn.ColumnName == "StudentId"))
					{
						BoundField boundField = new BoundField();
						boundField.DataField = dataColumn.ColumnName;
						boundField.HeaderText = dataColumn.ColumnName;
						this.gvTestScores.Columns.Insert(num14, boundField);
						num14++;
					}
				}
				this.gvTestScores.DataSource = dataSet;
				this.gvTestScores.DataBind();
			}
			else
			{
				this.litMsg.Text = "<div style=\"text-align:left;border:1px solid #666;line-height:21px;\">&nbsp;未找到信息</div>";
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000A2AB4 File Offset: 0x000A0CB4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000A2ABD File Offset: 0x000A0CBD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(this.strTestId, this.strGradeId, this.strClassId, this.strClassProp);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000A2AE0 File Offset: 0x000A0CE0
		protected void btnBack_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					DESEncrypt.Decrypt(this._preUrl),
					"?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&ctlId=",
					base.Request.QueryString["TopPctlId"],
					"&id=",
					base.Request.QueryString["studentId"]
				}));
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000A2BAC File Offset: 0x000A0DAC
		protected void btnExport_Click(object sender, EventArgs e)
		{
			this.gvTestScores.Columns[this.gvTestScores.Columns.Count - 1].Visible = false;
			this.GridViewToExcel(this.gvTestScores, "application/x-zip-compressed", DateTime.Now.ToString("yyyyMMddhhmmssff") + "考试成绩.xls");
			if (base.Request.QueryString["url"] == null || base.Request.QueryString["url"] != "AdministrativeRegionTest")
			{
				this.gvTestScores.Columns[this.gvTestScores.Columns.Count - 1].Visible = true;
			}
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000A2C70 File Offset: 0x000A0E70
		public void GridViewToExcel(Control ctrl, string FileType, string FileName)
		{
			base.Response.Clear();
			base.Response.Buffer = true;
			base.Response.Charset = "gb2312";
			base.Response.ContentEncoding = Encoding.GetEncoding("GB2312");
			base.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(FileName, Encoding.UTF8).ToString());
			base.Response.ContentType = FileType;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			ctrl.RenderControl(writer);
			base.Response.Write(stringWriter.ToString());
			base.Response.Flush();
			base.Response.End();
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000A2D2A File Offset: 0x000A0F2A
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000A2D2C File Offset: 0x000A0F2C
		protected void btnExportAll_Click(object sender, EventArgs e)
		{
			DataSet scores = this.bllTestScore.GetScores(this.strTestId, this.schoolid, this.keyword);
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='28'");
			DataTable dataTable = new DataTable();
			dataTable.TableName = "各科各档分数线";
			dataTable.Columns.Add("subjectName", typeof(string));
			dataTable.Columns.Add("beginScoreA", typeof(double));
			dataTable.Columns.Add("endScoreA", typeof(double));
			dataTable.Columns.Add("beginScoreB", typeof(double));
			dataTable.Columns.Add("endScoreB", typeof(double));
			dataTable.Columns.Add("beginScoreC", typeof(double));
			dataTable.Columns.Add("endScoreC", typeof(double));
			dataTable.Columns.Add("beginScoreD", typeof(double));
			dataTable.Columns.Add("endScoreD", typeof(double));
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["subjectName"]
			};
			if (scores != null && scores.Tables.Count > 0)
			{
				for (int i = 0; i < scores.Tables[0].Columns.Count; i++)
				{
					list.Tables[0].DefaultView.RowFilter = "DictText='" + scores.Tables[0].Columns[i] + "'";
					string text = (list.Tables[0].DefaultView.Count > 0) ? list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString() : string.Empty;
					if ((!string.IsNullOrEmpty(text) || scores.Tables[0].Columns[i].ToString() == "总分") && !dataTable.Rows.Contains(scores.Tables[0].Columns[i]))
					{
						DataTable dataTable2 = this.bllTestScore.GetScoreRank(string.Empty, string.Empty, this.strTestId, text).Tables[0];
						if (dataTable2.Rows.Count > 0)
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
								num = (double)dataTable2.Rows.Count * ((double)this.adoc * 0.01);
								num4 = (double)dataTable2.Rows[0]["total"];
								if (dataTable2.Rows.Count > 1)
								{
									num5 = (double)dataTable2.Rows[Convert.ToInt32(num) - 1]["total"];
								}
								else
								{
									num5 = (double)dataTable2.Rows[0]["total"];
								}
							}
							if (this.bdoc > 0 && dataTable2.Rows.Count > 1)
							{
								num2 = (double)dataTable2.Rows.Count * ((double)this.bdoc * 0.01);
								num6 = (double)dataTable2.Rows[Convert.ToInt32(num)]["total"];
								num7 = (double)dataTable2.Rows[Convert.ToInt32(num + num2) - 1]["total"];
							}
							if (this.cdoc > 0 && dataTable2.Rows.Count > 2)
							{
								num3 = (double)dataTable2.Rows.Count * ((double)this.cdoc * 0.01);
								num8 = (double)dataTable2.Rows[Convert.ToInt32(num + num2)]["total"];
								num9 = (double)dataTable2.Rows[Convert.ToInt32(num + num2 + num3) - 1]["total"];
							}
							if (this.ddoc > 0 && dataTable2.Rows.Count > 3)
							{
								int num12 = Convert.ToInt32(num + num2 + num3);
								int count = dataTable2.Rows.Count;
								num10 = (double)dataTable2.Rows[(num12 >= dataTable2.Rows.Count) ? (dataTable2.Rows.Count - 1) : num12]["total"];
								num11 = (double)dataTable2.Rows[dataTable2.Rows.Count - 1]["total"];
							}
							DataRow dataRow = dataTable.NewRow();
							dataRow["subjectName"] = scores.Tables[0].Columns[i];
							dataRow["beginScoreA"] = num4;
							dataRow["endScoreA"] = num5;
							dataRow["beginScoreB"] = num6;
							dataRow["endScoreB"] = num7;
							dataRow["beginScoreC"] = num8;
							dataRow["endScoreC"] = num9;
							dataRow["beginScoreD"] = num10;
							dataRow["endScoreD"] = num11;
							dataTable.Rows.Add(dataRow);
						}
					}
				}
				for (int j = 0; j < scores.Tables[0].Rows.Count; j++)
				{
					for (int k = 0; k < dataTable.Rows.Count; k++)
					{
						if (scores.Tables[0].Rows[j][dataTable.Rows[k]["subjectName"].ToString()] != null)
						{
							string text2 = dataTable.Rows[k]["subjectName"].ToString();
							if (!string.IsNullOrEmpty(scores.Tables[0].Rows[j][text2].ToString()))
							{
								if (double.Parse(scores.Tables[0].Rows[j][text2].ToString()) <= (double)dataTable.Rows[k]["beginScoreA"] && double.Parse(scores.Tables[0].Rows[j][text2].ToString()) >= (double)dataTable.Rows[k]["endScoreA"])
								{
									if (text2 == "总分")
									{
										scores.Tables[0].Rows[j]["档次"] = "A";
									}
									else
									{
										scores.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "A";
									}
								}
								else if (double.Parse(scores.Tables[0].Rows[j][text2].ToString()) <= (double)dataTable.Rows[k]["beginScoreB"] && double.Parse(scores.Tables[0].Rows[j][text2].ToString()) >= (double)dataTable.Rows[k]["endScoreB"])
								{
									if (text2 == "总分")
									{
										scores.Tables[0].Rows[j]["档次"] = "B";
									}
									else
									{
										scores.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "B";
									}
								}
								else if (double.Parse(scores.Tables[0].Rows[j][text2].ToString()) <= (double)dataTable.Rows[k]["beginScoreC"] && double.Parse(scores.Tables[0].Rows[j][text2].ToString()) >= (double)dataTable.Rows[k]["endScoreC"])
								{
									if (text2 == "总分")
									{
										scores.Tables[0].Rows[j]["档次"] = "C";
									}
									else
									{
										scores.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "C";
									}
								}
								else if (double.Parse(scores.Tables[0].Rows[j][text2].ToString()) <= (double)dataTable.Rows[k]["beginScoreD"] && double.Parse(scores.Tables[0].Rows[j][text2].ToString()) >= (double)dataTable.Rows[k]["endScoreD"])
								{
									if (text2 == "总分")
									{
										scores.Tables[0].Rows[j]["档次"] = "D";
									}
									else
									{
										scores.Tables[0].Rows[j][text2.Substring(0, 1) + "档"] = "D";
									}
								}
							}
						}
					}
				}
				if (scores.Tables[0].Columns.Contains("studentId"))
				{
					scores.Tables[0].Columns.Remove("studentId");
				}
				GridView gridView = new GridView();
				gridView.RowStyle.HorizontalAlign = HorizontalAlign.Center;
				gridView.DataSource = scores;
				gridView.DataBind();
				this.GridViewToExcel(gridView, "application/ms-excel", DateTime.Now.ToString("yyyyMMddhhmmssff") + "考试成绩.xls");
			}
		}

		// Token: 0x04000E0C RID: 3596
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000E0D RID: 3597
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000E0E RID: 3598
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04000E0F RID: 3599
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04000E10 RID: 3600
		private YunEdu.Model.JC_Tests modeTest = new YunEdu.Model.JC_Tests();

		// Token: 0x04000E11 RID: 3601
		private string strTestId = "";

		// Token: 0x04000E12 RID: 3602
		private string strGradeId = "";

		// Token: 0x04000E13 RID: 3603
		private string strClassId = "";

		// Token: 0x04000E14 RID: 3604
		private string strClassProp = "";

		// Token: 0x04000E15 RID: 3605
		private string strStudentId = string.Empty;

		// Token: 0x04000E16 RID: 3606
		private string _preUrl = string.Empty;

		// Token: 0x04000E17 RID: 3607
		private int adoc;

		// Token: 0x04000E18 RID: 3608
		private int bdoc;

		// Token: 0x04000E19 RID: 3609
		private int cdoc;

		// Token: 0x04000E1A RID: 3610
		private int ddoc;

		// Token: 0x04000E1B RID: 3611
		private int PageSize = 10;

		// Token: 0x04000E1C RID: 3612
		private string schoolid = string.Empty;

		// Token: 0x04000E1D RID: 3613
		private string keyword = string.Empty;

		// Token: 0x04000E1E RID: 3614
		protected HtmlForm form1;

		// Token: 0x04000E1F RID: 3615
		protected Button btnExport;

		// Token: 0x04000E20 RID: 3616
		protected Button btnExportAll;

		// Token: 0x04000E21 RID: 3617
		protected GridView gvTestScores;

		// Token: 0x04000E22 RID: 3618
		protected Panel pnlPage;

		// Token: 0x04000E23 RID: 3619
		protected AspNetPager AspNetPager1;

		// Token: 0x04000E24 RID: 3620
		protected Literal litMsg;
	}
}

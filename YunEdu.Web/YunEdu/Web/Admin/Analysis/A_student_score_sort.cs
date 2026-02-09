using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000CA RID: 202
	public class A_student_score_sort : AdminCommonJC
	{
		// Token: 0x06000585 RID: 1413 RVA: 0x00078B60 File Offset: 0x00076D60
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
			if (!base.IsPostBack)
			{
				this.BindData(this.strTestId, this.strGradeId, this.strClassId, this.strClassProp);
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00078E04 File Offset: 0x00077004
		private void BindData(string testId, string gradeId, string classId, string classProp)
		{
			DataSet dataSet = new DataSet();
			if (base.Request.QueryString["url"] != null && base.Request.QueryString["url"] == "AdministrativeRegionTest")
			{
				this.btnExport.Text = "导出当前页";
				this.btnExportAll.Visible = true;
				this.pnlPage.Visible = true;
				this.AspNetPager1.RecordCount = this.bllTestScore.GetScoresRecordCount(testId, this.schoolid, this.keyword);
				this.AspNetPager1.PageSize = this.PageSize;
				dataSet = this.bllTestScore.GetScoresSortByPage(testId, this.schoolid, this.keyword, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex);
			}
			else
			{
				dataSet = this.bllTestScore.GetScoresSort(new Guid(gradeId), classId, testId, classProp);
			}
			new Site_Dictionary().GetList("DictTypeId='28'");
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
				DataTable dataTable2 = this.bllTestScore.GetScoreRank(classId, gradeId, testId, "").Tables[0];
				for (int i = 0; i < dataSet.Tables[0].Columns.Count; i++)
				{
					if (dataSet.Tables[0].Columns[i].ToString() == "总分" && dataTable2.Rows.Count > 0)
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
						break;
					}
				}
				for (int j = 0; j < dataSet.Tables[0].Rows.Count; j++)
				{
					for (int k = 0; k < dataTable.Rows.Count; k++)
					{
						if (dataSet.Tables[0].Rows[j][dataTable.Rows[k]["subjectName"].ToString()] != null)
						{
							string columnName = dataTable.Rows[k]["subjectName"].ToString();
							if (double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreA"] && double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreA"])
							{
								dataSet.Tables[0].Rows[j]["档次"] = "A";
							}
							else if (double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreB"] && double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreB"])
							{
								dataSet.Tables[0].Rows[j]["档次"] = "B";
							}
							else if (double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreC"] && double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreC"])
							{
								dataSet.Tables[0].Rows[j]["档次"] = "C";
							}
							else if (double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreD"] && double.Parse(dataSet.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreD"])
							{
								dataSet.Tables[0].Rows[j]["档次"] = "D";
							}
						}
					}
				}
				int num13 = 0;
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					if (this.gvTestScores.Columns.Count != dataSet.Tables[0].Columns.Count)
					{
						foreach (object obj in dataSet.Tables[0].Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							BoundField boundField = new BoundField();
							boundField.DataField = dataColumn.ColumnName;
							boundField.HeaderText = dataColumn.ColumnName;
							this.gvTestScores.Columns.Insert(num13, boundField);
							num13++;
						}
					}
					this.gvTestScores.DataSource = dataSet;
					this.gvTestScores.DataBind();
				}
				else
				{
					this.litMsg.Text = "<div style=\"text-align:left;border:1px solid #666;line-height:21px;\">&nbsp;未找到信息</div>";
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0007995C File Offset: 0x00077B5C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(this.strTestId, this.strGradeId, this.strClassId, this.strClassProp);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0007997C File Offset: 0x00077B7C
		protected void btnExport_Click(object sender, EventArgs e)
		{
			this.GridViewToExcel(this.gvTestScores, "application/ms-excel", DateTime.Now.ToString("yyyyMMddhhmmssff") + "按总分排序成绩.xls");
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000799B8 File Offset: 0x00077BB8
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

		// Token: 0x0600058A RID: 1418 RVA: 0x00079A72 File Offset: 0x00077C72
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00079A74 File Offset: 0x00077C74
		protected void btnExportAll_Click(object sender, EventArgs e)
		{
			DataSet scoresSort = this.bllTestScore.GetScoresSort(this.strTestId, this.schoolid, this.keyword);
			new Site_Dictionary().GetList("DictTypeId='28'");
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
			if (scoresSort != null && scoresSort.Tables.Count > 0)
			{
				DataTable dataTable2 = this.bllTestScore.GetScoreRank(string.Empty, string.Empty, this.strTestId, "").Tables[0];
				for (int i = 0; i < scoresSort.Tables[0].Columns.Count; i++)
				{
					if (scoresSort.Tables[0].Columns[i].ToString() == "总分" && dataTable2.Rows.Count > 0)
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
						dataRow["subjectName"] = scoresSort.Tables[0].Columns[i];
						dataRow["beginScoreA"] = num4;
						dataRow["endScoreA"] = num5;
						dataRow["beginScoreB"] = num6;
						dataRow["endScoreB"] = num7;
						dataRow["beginScoreC"] = num8;
						dataRow["endScoreC"] = num9;
						dataRow["beginScoreD"] = num10;
						dataRow["endScoreD"] = num11;
						dataTable.Rows.Add(dataRow);
						break;
					}
				}
				for (int j = 0; j < scoresSort.Tables[0].Rows.Count; j++)
				{
					for (int k = 0; k < dataTable.Rows.Count; k++)
					{
						if (scoresSort.Tables[0].Rows[j][dataTable.Rows[k]["subjectName"].ToString()] != null)
						{
							string columnName = dataTable.Rows[k]["subjectName"].ToString();
							if (double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreA"] && double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreA"])
							{
								scoresSort.Tables[0].Rows[j]["档次"] = "A";
							}
							else if (double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreB"] && double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreB"])
							{
								scoresSort.Tables[0].Rows[j]["档次"] = "B";
							}
							else if (double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreC"] && double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreC"])
							{
								scoresSort.Tables[0].Rows[j]["档次"] = "C";
							}
							else if (double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) <= (double)dataTable.Rows[k]["beginScoreD"] && double.Parse(scoresSort.Tables[0].Rows[j][columnName].ToString()) >= (double)dataTable.Rows[k]["endScoreD"])
							{
								scoresSort.Tables[0].Rows[j]["档次"] = "D";
							}
						}
					}
				}
				GridView gridView = new GridView();
				gridView.RowStyle.HorizontalAlign = HorizontalAlign.Center;
				gridView.DataSource = scoresSort;
				gridView.DataBind();
				this.GridViewToExcel(gridView, "application/ms-excel", DateTime.Now.ToString("yyyyMMddhhmmssff") + "按总分排序成绩.xls");
			}
		}

		// Token: 0x04000B09 RID: 2825
		private JC_TestScores bllTestScore = new JC_TestScores();

		// Token: 0x04000B0A RID: 2826
		private string strTestId = "";

		// Token: 0x04000B0B RID: 2827
		private string strGradeId = "";

		// Token: 0x04000B0C RID: 2828
		private string strClassId = "";

		// Token: 0x04000B0D RID: 2829
		private string strClassProp = "";

		// Token: 0x04000B0E RID: 2830
		private int adoc;

		// Token: 0x04000B0F RID: 2831
		private int bdoc;

		// Token: 0x04000B10 RID: 2832
		private int cdoc;

		// Token: 0x04000B11 RID: 2833
		private int ddoc;

		// Token: 0x04000B12 RID: 2834
		private int PageSize = 10;

		// Token: 0x04000B13 RID: 2835
		private string schoolid = string.Empty;

		// Token: 0x04000B14 RID: 2836
		private string keyword = string.Empty;

		// Token: 0x04000B15 RID: 2837
		protected HtmlForm form1;

		// Token: 0x04000B16 RID: 2838
		protected Button btnExport;

		// Token: 0x04000B17 RID: 2839
		protected Button btnExportAll;

		// Token: 0x04000B18 RID: 2840
		protected GridView gvTestScores;

		// Token: 0x04000B19 RID: 2841
		protected Panel pnlPage;

		// Token: 0x04000B1A RID: 2842
		protected AspNetPager AspNetPager1;

		// Token: 0x04000B1B RID: 2843
		protected Literal litMsg;
	}
}

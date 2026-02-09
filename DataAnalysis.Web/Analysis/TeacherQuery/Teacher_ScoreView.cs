using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x0200003D RID: 61
	public class Teacher_ScoreView : Page
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00016D14 File Offset: 0x00014F14
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.strTeacherId = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.BindClass();
				this.BindClassProp();
				this.BindTest();
				this.Bind();
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00016D90 File Offset: 0x00014F90
		public void BindGrade()
		{
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(this.strTeacherId));
			if (model != null)
			{
				DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(" ID  IN( SELECT GradeID FROM  dbo.JC_Subjects WHERE TeacherNo='" + model.TeacherNo + "') ORDER BY OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.ddlGrade.DataSource = dataTable;
					this.ddlGrade.DataValueField = "ID";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
				}
				else
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
				}
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00016E68 File Offset: 0x00015068
		public void BindClass()
		{
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(this.strTeacherId));
			if (this.ddlGrade.SelectedValue != "" && model != null)
			{
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
				{
					" GradeID='",
					this.ddlGrade.SelectedValue,
					"' AND ID  IN( SELECT ClassID FROM  dbo.JC_Subjects WHERE TeacherNo='",
					model.TeacherNo,
					"')  "
				}), "*", "OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.ddlClass.DataSource = dataTable;
					this.ddlClass.DataValueField = "ID";
					this.ddlClass.DataTextField = "ClassName";
					this.ddlClass.DataBind();
				}
				else
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
				}
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00016F8C File Offset: 0x0001518C
		public void BindClassProp()
		{
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=48", 0, "DictValue desc");
			this.ddlClassProp.DataSource = list.Tables[0];
			this.ddlClassProp.DataValueField = "DictValue";
			this.ddlClassProp.DataTextField = "DictText";
			this.ddlClassProp.DataBind();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00016FF8 File Offset: 0x000151F8
		public void BindTest()
		{
			if (this.ddlClass.SelectedValue != "")
			{
				DataTable dataTable = new YunEdu.BLL.JC_Tests().GetList(" ClassID='" + this.ddlClass.SelectedValue + "' ORDER BY CreateDate desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.ddlTest.DataSource = dataTable;
					this.ddlTest.DataValueField = "ID";
					this.ddlTest.DataTextField = "TestName";
					this.ddlTest.DataBind();
				}
				else
				{
					this.ddlTest.Items.Clear();
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000170C0 File Offset: 0x000152C0
		public void Bind()
		{
			this.litMsg.Text = "";
			this.gvInfo.Visible = (this.pnlPage.Visible = true);
			DataSet dataSet = new DataSet();
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue))
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.ddlClass.SelectedValue));
				if (model != null)
				{
					if (this.ddlTest.SelectedValue != "")
					{
						dataSet = this.bllTestScore.GetScores(model.GradeId, model.ID.ToString(), this.ddlTest.SelectedValue, this.ddlClassProp.SelectedValue);
					}
				}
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
			if (dataSet != null && dataSet.Tables.Count > 0 && this.ddlTest.SelectedValue != "")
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
						DataTable dataTable2 = new YunEdu.BLL.JC_TestScores().GetScoreRank(this.ddlClass.SelectedValue, this.ddlGrade.SelectedValue, this.ddlTest.SelectedValue, text).Tables[0];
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
							if (Convert.ToInt32(this.btnA.Value) > 0)
							{
								num = (double)dataTable2.Rows.Count * ((double)Convert.ToInt32(this.btnA.Value) * 0.01);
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
							if (Convert.ToInt32(this.btnB.Value) > 0 && dataTable2.Rows.Count > 1)
							{
								num2 = (double)dataTable2.Rows.Count * ((double)Convert.ToInt32(this.btnB.Value) * 0.01);
								num6 = (double)dataTable2.Rows[Convert.ToInt32(num)]["total"];
								num7 = (double)dataTable2.Rows[Convert.ToInt32(num + num2) - 1]["total"];
							}
							if (Convert.ToInt32(this.btnC.Value) > 0 && dataTable2.Rows.Count > 2)
							{
								num3 = (double)dataTable2.Rows.Count * ((double)Convert.ToInt32(this.btnC.Value) * 0.01);
								num8 = (double)dataTable2.Rows[Convert.ToInt32(num + num2)]["total"];
								num9 = (double)dataTable2.Rows[Convert.ToInt32(num + num2 + num3) - 1]["total"];
							}
							if (Convert.ToInt32(this.btnD.Value) > 0 && dataTable2.Rows.Count > 3)
							{
								int num12 = Convert.ToInt32(num + num2 + num3);
								double num13 = (double)dataTable2.Rows.Count * ((double)Convert.ToInt32(this.btnD.Value) * 0.01);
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
				for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
				{
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						if (dataSet.Tables[0].Rows[i][dataTable.Rows[j]["subjectName"].ToString()] != null)
						{
							string text2 = dataTable.Rows[j]["subjectName"].ToString();
							double num14 = 0.0;
							if (!string.IsNullOrEmpty(dataSet.Tables[0].Rows[i][text2].ToString()) && double.TryParse(dataSet.Tables[0].Rows[i][text2].ToString(), out num14))
							{
								if (num14 <= (double)dataTable.Rows[j]["beginScoreA"] && num14 >= (double)dataTable.Rows[j]["endScoreA"])
								{
									if (text2 == "总分")
									{
										dataSet.Tables[0].Rows[i]["档次"] = "A";
									}
									else
									{
										dataSet.Tables[0].Rows[i][text2.Substring(0, 1) + "档"] = "A";
									}
								}
								else if (num14 <= (double)dataTable.Rows[j]["beginScoreB"] && num14 >= (double)dataTable.Rows[j]["endScoreB"])
								{
									if (text2 == "总分")
									{
										dataSet.Tables[0].Rows[i]["档次"] = "B";
									}
									else
									{
										dataSet.Tables[0].Rows[i][text2.Substring(0, 1) + "档"] = "B";
									}
								}
								else if (num14 <= (double)dataTable.Rows[j]["beginScoreC"] && num14 >= (double)dataTable.Rows[j]["endScoreC"])
								{
									if (text2 == "总分")
									{
										dataSet.Tables[0].Rows[i]["档次"] = "C";
									}
									else
									{
										dataSet.Tables[0].Rows[i][text2.Substring(0, 1) + "档"] = "C";
									}
								}
								else if (num14 <= (double)dataTable.Rows[j]["beginScoreD"] && num14 >= (double)dataTable.Rows[j]["endScoreD"])
								{
									if (text2 == "总分")
									{
										dataSet.Tables[0].Rows[i]["档次"] = "D";
									}
									else
									{
										dataSet.Tables[0].Rows[i][text2.Substring(0, 1) + "档"] = "D";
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
					this.gvInfo.Columns.Clear();
					this.gvInfo.Columns.Add(templateField);
				}
				int num15 = 0;
				foreach (object obj in dataSet.Tables[0].Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!(dataColumn.ColumnName == "StudentId"))
					{
						BoundField boundField = new BoundField();
						boundField.DataField = dataColumn.ColumnName;
						boundField.HeaderText = dataColumn.ColumnName;
						this.gvInfo.Columns.Insert(num15, boundField);
						num15++;
					}
				}
				this.gvInfo.DataSource = dataSet;
				this.gvInfo.DataBind();
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
			}
			else
			{
				this.gvInfo.Visible = (this.pnlPage.Visible = false);
				this.litMsg.Text = "暂无数据";
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00017F48 File Offset: 0x00016148
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00017F52 File Offset: 0x00016152
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass();
			this.BindTest();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00017F63 File Offset: 0x00016163
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindTest();
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00017F6D File Offset: 0x0001616D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040002D2 RID: 722
		private string strTeacherId = Guid.Empty.ToString();

		// Token: 0x040002D3 RID: 723
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x040002D4 RID: 724
		protected HtmlForm form1;

		// Token: 0x040002D5 RID: 725
		protected Panel pnlAdminTop;

		// Token: 0x040002D6 RID: 726
		protected Panel pnlAreaSearch;

		// Token: 0x040002D7 RID: 727
		protected DropDownList ddlGrade;

		// Token: 0x040002D8 RID: 728
		protected DropDownList ddlClass;

		// Token: 0x040002D9 RID: 729
		protected DropDownList ddlClassProp;

		// Token: 0x040002DA RID: 730
		protected DropDownList ddlTest;

		// Token: 0x040002DB RID: 731
		protected HtmlGenericControl divDocument;

		// Token: 0x040002DC RID: 732
		protected HtmlInputText btnA;

		// Token: 0x040002DD RID: 733
		protected HtmlInputText btnB;

		// Token: 0x040002DE RID: 734
		protected HtmlInputText btnC;

		// Token: 0x040002DF RID: 735
		protected HtmlInputText btnD;

		// Token: 0x040002E0 RID: 736
		protected Button btnSearch;

		// Token: 0x040002E1 RID: 737
		protected GridView gvInfo;

		// Token: 0x040002E2 RID: 738
		protected Panel pnlPage;

		// Token: 0x040002E3 RID: 739
		protected AspNetPager AspNetPager1;

		// Token: 0x040002E4 RID: 740
		protected Literal litMsg;
	}
}

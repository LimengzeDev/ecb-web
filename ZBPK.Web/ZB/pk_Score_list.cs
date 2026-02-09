using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000018 RID: 24
	public class pk_Score_list : AdminCommonJC
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00013604 File Offset: 0x00011804
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMsg.Text = "";
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
				YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
				if (model2 != null)
				{
					this.Name = string.Concat(new object[]
					{
						model2.EnterSchoolYear,
						"级",
						model2.GradeName,
						"选课分班(参考成绩)"
					});
				}
				this._Subject = model.Subjects.Split(new char[]
				{
					','
				});
				for (int i = 0; i < this._Subject.Length; i++)
				{
					this.model_Subject = this.bll_Subject.GetModelBySubjectCode(this._Subject[i], Convert.ToInt32(base.modelAreaUser.ColumnID));
					if (this.model_Subject != null)
					{
						this._SubjectName[i] = this.model_Subject.SubjectName;
						this.gvInfo.Columns[i + 2].HeaderText = this.model_Subject.SubjectName;
					}
				}
			}
			if (!base.IsPostBack)
			{
				this.BindType();
				this.Bind();
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000137A4 File Offset: 0x000119A4
		public void BindType()
		{
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			this.ddlTest.DataSource = new YunEdu.BLL.JC_Tests().GetList(string.Concat(new object[]
			{
				"SchoolColumnId='",
				base.modelAreaUser.ColumnID,
				"' AND GradeID='",
				model.GradeId,
				"' AND TermID='",
				model.TermId,
				"'"
			}));
			this.ddlTest.DataValueField = "ID";
			this.ddlTest.DataTextField = "TestName";
			this.ddlTest.DataBind();
			this.ddlTest.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00013884 File Offset: 0x00011A84
		public void Bind()
		{
			Guid gradeId = Guid.Empty;
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
				gradeId = model.GradeId;
			}
			this.AspNetPager1.RecordCount = this.bll_Score.GetList(base.modelAreaUser.ColumnID, gradeId, this.GetWhere()).Tables[0].Rows.Count;
			this.gvInfo.DataSource = this.bll_Score.GetListByPage(base.modelAreaUser.ColumnID, gradeId, this.GetWhere(), Convert.ToInt32(this.AspNetPager1.CurrentPageIndex - 1) * 10 + 1, Convert.ToInt32(this.AspNetPager1.CurrentPageIndex) * 10);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00013958 File Offset: 0x00011B58
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat("StudentName LIKE '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000139B2 File Offset: 0x00011BB2
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000139BC File Offset: 0x00011BBC
		protected void btnCogradient_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bll_Score.GetList("S.ID,S.StudentName,s.TermId,T.SubjectCode,B.SubjectName,T.ScoreTotal", "dbo.fb_students S LEFT JOIN dbo.JC_TestScores T ON (s.ID=T.UserID) LEFT JOIN dbo.pk_subjects B ON (b.SubjectCode=t.SubjectCode AND b.ColumnId=t.SchoolColumnID)", string.Concat(new object[]
			{
				"S.ColumnId='",
				base.modelAreaUser.ColumnID,
				"' AND t.TestID='",
				this.ddlTest.SelectedValue,
				"'"
			}), "s.Id,StudentName,ScoreTotal").Tables[0];
			int num = 0;
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
				if (model != null)
				{
					this.bll_Score.Delete(string.Concat(new object[]
					{
						"ColumnId='",
						base.modelAreaUser.ColumnID,
						"' and StudentId IN (SELECT Id FROM dbo.fb_students WHERE GradeId='",
						model.GradeId,
						"')"
					}));
				}
				Guid a = Guid.Empty;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (string.IsNullOrEmpty(dataRow["ScoreTotal"].ToString()))
					{
						stringBuilder.Append("<li>该学生 " + dataRow["StudentName"].ToString() + "没有成绩录入</li>");
					}
					else if (!string.IsNullOrEmpty(dataRow["SubjectCode"].ToString()))
					{
						this.model_Score = new ZBPK.Model.pk_Score();
						this.model_Score.StudentId = new Guid(dataRow["Id"].ToString());
						this.model_Score.TermId = new Guid(dataRow["TermId"].ToString());
						this.model_Score.SubjectCode = dataRow["SubjectCode"].ToString();
						this.model_Score.Score = Convert.ToDecimal(dataRow["ScoreTotal"].ToString());
						this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
						this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
						this.bll_Score.Add(this.model_Score);
						if (a != new Guid(dataRow["Id"].ToString()))
						{
							num++;
						}
						a = new Guid(dataRow["Id"].ToString());
					}
				}
			}
			stringBuilder.Append("<li>同步学生成绩成功" + num + "条</li>");
			this.lblMsg.Text = stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00013D08 File Offset: 0x00011F08
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			DataTable dataTable = new DataTable();
			if (model != null)
			{
				dataTable = this.bll_Score.GetList(base.modelAreaUser.ColumnID, model.GradeId, this.GetWhere()).Tables[0];
			}
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				DataRow[] array = dataTable.Select("StudentId='" + dataRowView["StudentId"].ToString() + "'");
				if (array.Length > 0)
				{
					if (dataTable.Columns.Contains(this._SubjectName[0]))
					{
						Label label = (Label)e.Row.FindControl("lblwl");
						if (!string.IsNullOrEmpty(array[0][this._SubjectName[0]].ToString()))
						{
							label.Text = array[0][this._SubjectName[0]].ToString();
						}
					}
					if (dataTable.Columns.Contains(this._SubjectName[1]))
					{
						Label label2 = (Label)e.Row.FindControl("lblhx");
						if (!string.IsNullOrEmpty(array[0][this._SubjectName[1]].ToString()))
						{
							label2.Text = array[0][this._SubjectName[1]].ToString();
						}
					}
					if (dataTable.Columns.Contains(this._SubjectName[2]))
					{
						Label label3 = (Label)e.Row.FindControl("lblsw");
						if (!string.IsNullOrEmpty(array[0][this._SubjectName[2]].ToString()))
						{
							label3.Text = array[0][this._SubjectName[2]].ToString();
						}
					}
					if (dataTable.Columns.Contains(this._SubjectName[3]))
					{
						Label label4 = (Label)e.Row.FindControl("lblzz");
						if (!string.IsNullOrEmpty(array[0][this._SubjectName[3]].ToString()))
						{
							label4.Text = array[0][this._SubjectName[3]].ToString();
						}
					}
					if (dataTable.Columns.Contains(this._SubjectName[4]))
					{
						Label label5 = (Label)e.Row.FindControl("lblls");
						if (!string.IsNullOrEmpty(array[0][this._SubjectName[4]].ToString()))
						{
							label5.Text = array[0][this._SubjectName[4]].ToString();
						}
					}
					if (dataTable.Columns.Contains(this._SubjectName[5]))
					{
						Label label6 = (Label)e.Row.FindControl("lbldl");
						if (!string.IsNullOrEmpty(array[0][this._SubjectName[5]].ToString()))
						{
							label6.Text = array[0][this._SubjectName[5]].ToString();
						}
					}
					decimal d = 0m;
					decimal d2 = 0m;
					decimal d3 = 0m;
					if (dataTable.Columns.Contains("语文"))
					{
						if (!string.IsNullOrEmpty(array[0]["语文"].ToString()))
						{
							d = Convert.ToDecimal(array[0]["语文"].ToString());
						}
					}
					if (dataTable.Columns.Contains("数学"))
					{
						if (!string.IsNullOrEmpty(array[0]["数学"].ToString()))
						{
							d2 = Convert.ToDecimal(array[0]["数学"].ToString());
						}
					}
					if (dataTable.Columns.Contains("英语"))
					{
						if (!string.IsNullOrEmpty(array[0]["英语"].ToString()))
						{
							d3 = Convert.ToDecimal(array[0]["英语"].ToString());
						}
					}
					Label label7 = (Label)e.Row.FindControl("lblysw");
					label7.Text = (d + d2 + d3).ToString();
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000141D0 File Offset: 0x000123D0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0)
				{
					if (Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Execl文件！");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.modelAreaUser.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMsg.Text = stringBuilder.ToString();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00014304 File Offset: 0x00012504
		protected string ImportData(DataTable dt)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
			}
			DataTable dataTable = this.bll_Student.GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num2 = i + 2;
					string text = dt.Rows[i]["身份证"].ToString();
					dataTable.DefaultView.RowFilter = "IdCardNo='" + text + "'";
					Guid empty = Guid.Empty;
					if (string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("<li>excel:第" + num2 + "行,身份证：不能为空！</li>");
					}
					else if (dataTable.DefaultView.Count == 0)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<li>第",
							num2,
							"行,学生",
							dt.Rows[i]["姓名"].ToString(),
							"身份证：",
							text,
							"不存在！</li>"
						}));
					}
					else
					{
						DataRow[] array = dataTable.Select("IdCardNo='" + text + "'");
						empty = new Guid(array[0]["Id"].ToString());
						decimal num3 = 0m;
						string text2 = dt.Rows[i]["语文"].ToString();
						if (string.IsNullOrEmpty(text2))
						{
							stringBuilder.Append("<li>excel:第" + num2 + "行,语文成绩不能为空！</li>");
						}
						else if (!decimal.TryParse(text2, out num3) || num3 < 0m || num3 > 150m)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<li>第",
								num2,
								"行,成绩：",
								text2,
								",格式错误，请设为大于等于0且不大于150的数值！</li>"
							}));
						}
						else
						{
							num3 = Convert.ToDecimal(text2);
							decimal num4 = 0m;
							string text3 = dt.Rows[i]["数学"].ToString();
							if (string.IsNullOrEmpty(text3))
							{
								stringBuilder.Append("<li>excel:第" + num2 + "行,数学成绩不能为空！</li>");
							}
							else if (!decimal.TryParse(text3, out num4) || num4 < 0m || num4 > 150m)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>第",
									num2,
									"行,成绩：",
									text3,
									",格式错误，请设为大于等于0且不大于150的数值！</li>"
								}));
							}
							else
							{
								num4 = Convert.ToDecimal(text3);
								decimal num5 = 0m;
								string text4 = dt.Rows[i]["英语"].ToString();
								if (string.IsNullOrEmpty(text4))
								{
									stringBuilder.Append("<li>excel:第" + num2 + "行,英语成绩不能为空！</li>");
								}
								else if (!decimal.TryParse(text4, out num5) || num5 < 0m || num5 > 150m)
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>第",
										num2,
										"行,成绩：",
										text4,
										",格式错误，请设为大于等于0且不大于150的数值！</li>"
									}));
								}
								else
								{
									num5 = Convert.ToDecimal(text4);
									decimal num6 = -1m;
									string text5 = dt.Rows[i][this._SubjectName[0]].ToString();
									if (!string.IsNullOrEmpty(text5))
									{
										if (!decimal.TryParse(text5, out num6) || num6 < 0m || num6 > 150m)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,成绩：",
												text5,
												",格式错误，请设为大于等于0且不大于150的数值！</li>"
											}));
											goto IL_17BC;
										}
										num6 = Convert.ToDecimal(text5);
									}
									decimal num7 = -1m;
									string text6 = dt.Rows[i][this._SubjectName[1]].ToString();
									if (!string.IsNullOrEmpty(text6))
									{
										if (!decimal.TryParse(text6, out num7) || num7 < 0m || num7 > 150m)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,成绩：",
												text6,
												",格式错误，请设为大于等于0且不大于150的数值！</li>"
											}));
											goto IL_17BC;
										}
										num7 = Convert.ToDecimal(text6);
									}
									decimal num8 = -1m;
									string text7 = dt.Rows[i][this._SubjectName[2]].ToString();
									if (!string.IsNullOrEmpty(text7))
									{
										if (!decimal.TryParse(text7, out num8) || num8 < 0m || num8 > 150m)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,成绩：",
												text7,
												",格式错误，请设为大于等于0且不大于150的数值！</li>"
											}));
											goto IL_17BC;
										}
										num8 = Convert.ToDecimal(text7);
									}
									decimal num9 = -1m;
									string text8 = dt.Rows[i][this._SubjectName[3]].ToString();
									if (!string.IsNullOrEmpty(text8))
									{
										if (!decimal.TryParse(text8, out num9) || num9 < 0m || num9 > 150m)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,成绩：",
												text8,
												",格式错误，请设为大于等于0且不大于150的数值！</li>"
											}));
											goto IL_17BC;
										}
										num9 = Convert.ToDecimal(text8);
									}
									decimal num10 = -1m;
									string text9 = dt.Rows[i][this._SubjectName[4]].ToString();
									if (!string.IsNullOrEmpty(text9))
									{
										if (!decimal.TryParse(text9, out num10) || num10 < 0m || num10 > 150m)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,成绩：",
												text9,
												",格式错误，请设为大于等于0且不大于150的数值！</li>"
											}));
											goto IL_17BC;
										}
										num10 = Convert.ToDecimal(text9);
									}
									decimal num11 = -1m;
									string text10 = dt.Rows[i][this._SubjectName[5]].ToString();
									if (!string.IsNullOrEmpty(text10))
									{
										if (!decimal.TryParse(text10, out num11) || num11 < 0m || num11 > 150m)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,成绩：",
												text10,
												",格式错误，请设为大于等于0且不大于150的数值！</li>"
											}));
											goto IL_17BC;
										}
										num11 = Convert.ToDecimal(text10);
									}
									ZBPK.Model.fb_students model2 = new ZBPK.BLL.fb_students().GetModel(empty);
									if (model2 != null)
									{
										try
										{
											this.model_Subject = this.bll_Subject.GetModelBySubjectName("语文", base.modelAreaUser.ColumnID);
											if (this.model_Subject != null)
											{
												this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
												if (this.model_Score != null)
												{
													this.model_Score.StudentId = empty;
													this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Score.TermId = model2.TermId;
													this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
													this.model_Score.Score = num3;
													this.bll_Score.Update(this.model_Score);
												}
												else
												{
													this.model_Score = new ZBPK.Model.pk_Score();
													this.model_Score.StudentId = empty;
													this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Score.TermId = model2.TermId;
													this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
													this.model_Score.Score = num3;
													this.bll_Score.Add(this.model_Score);
												}
											}
											this.model_Subject = this.bll_Subject.GetModelBySubjectName("数学", base.modelAreaUser.ColumnID);
											if (this.model_Subject != null)
											{
												this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
												if (this.model_Score != null)
												{
													this.model_Score.StudentId = empty;
													this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Score.TermId = model2.TermId;
													this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
													this.model_Score.Score = num4;
													this.bll_Score.Update(this.model_Score);
												}
												else
												{
													this.model_Score = new ZBPK.Model.pk_Score();
													this.model_Score.StudentId = empty;
													this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Score.TermId = model2.TermId;
													this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
													this.model_Score.Score = num4;
													this.bll_Score.Add(this.model_Score);
												}
											}
											this.model_Subject = this.bll_Subject.GetModelBySubjectName("英语", base.modelAreaUser.ColumnID);
											if (this.model_Subject != null)
											{
												this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
												if (this.model_Score != null)
												{
													this.model_Score.StudentId = empty;
													this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Score.TermId = model2.TermId;
													this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
													this.model_Score.Score = num5;
													this.bll_Score.Update(this.model_Score);
												}
												else
												{
													this.model_Score = new ZBPK.Model.pk_Score();
													this.model_Score.StudentId = empty;
													this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
													this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
													this.model_Score.TermId = model2.TermId;
													this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
													this.model_Score.Score = num5;
													this.bll_Score.Add(this.model_Score);
												}
											}
											if (num6 >= 0m)
											{
												this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[0], base.modelAreaUser.ColumnID);
												if (this.model_Subject != null)
												{
													this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
													if (this.model_Score != null)
													{
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num6;
														this.bll_Score.Update(this.model_Score);
													}
													else
													{
														this.model_Score = new ZBPK.Model.pk_Score();
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num6;
														this.bll_Score.Add(this.model_Score);
													}
												}
											}
											if (num7 >= 0m)
											{
												this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[1], base.modelAreaUser.ColumnID);
												if (this.model_Subject != null)
												{
													this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
													if (this.model_Score != null)
													{
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num7;
														this.bll_Score.Update(this.model_Score);
													}
													else
													{
														this.model_Score = new ZBPK.Model.pk_Score();
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num7;
														this.bll_Score.Add(this.model_Score);
													}
												}
											}
											if (num8 >= 0m)
											{
												this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[2], base.modelAreaUser.ColumnID);
												if (this.model_Subject != null)
												{
													this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
													if (this.model_Score != null)
													{
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num8;
														this.bll_Score.Update(this.model_Score);
													}
													else
													{
														this.model_Score = new ZBPK.Model.pk_Score();
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num8;
														this.bll_Score.Add(this.model_Score);
													}
												}
											}
											if (num9 >= 0m)
											{
												this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[3], base.modelAreaUser.ColumnID);
												if (this.model_Subject != null)
												{
													this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
													if (this.model_Score != null)
													{
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num9;
														this.bll_Score.Update(this.model_Score);
													}
													else
													{
														this.model_Score = new ZBPK.Model.pk_Score();
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num9;
														this.bll_Score.Add(this.model_Score);
													}
												}
											}
											if (num10 >= 0m)
											{
												this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[4], base.modelAreaUser.ColumnID);
												if (this.model_Subject != null)
												{
													this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
													if (this.model_Score != null)
													{
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num10;
														this.bll_Score.Update(this.model_Score);
													}
													else
													{
														this.model_Score = new ZBPK.Model.pk_Score();
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num10;
														this.bll_Score.Add(this.model_Score);
													}
												}
											}
											if (num11 >= 0m)
											{
												this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[5], base.modelAreaUser.ColumnID);
												if (this.model_Subject != null)
												{
													this.model_Score = this.bll_Score.GetModel(empty, model2.TermId, this.model_Subject.SubjectCode);
													if (this.model_Score != null)
													{
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num11;
														this.bll_Score.Update(this.model_Score);
													}
													else
													{
														this.model_Score = new ZBPK.Model.pk_Score();
														this.model_Score.StudentId = empty;
														this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
														this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
														this.model_Score.TermId = model2.TermId;
														this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
														this.model_Score.Score = num11;
														this.bll_Score.Add(this.model_Score);
													}
												}
											}
											num++;
										}
										catch (Exception)
										{
										}
									}
								}
							}
						}
					}
					IL_17BC:;
				}
			}
			catch
			{
				stringBuilder.Append("<li>导入模板格式错误，请使用最新下载的模板</li>");
			}
			stringBuilder.Append("<li>导入设备成功" + num + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00015B5C File Offset: 0x00013D5C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid studentId = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_Score.Delete(studentId);
				}
			}
			MessageBox.Show(this, "删除成功！");
			this.Bind();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00015C3C File Offset: 0x00013E3C
		protected void btnExcel_Click(object sender, EventArgs e)
		{
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
				string tabName = " fb_students s";
				string fileName = string.Concat(new string[]
				{
					"StudentName 姓名,IdCardNo 身份证,(SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode=(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName='语文')) 语文,(SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode=(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName='数学')) 数学,(SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode=(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName='英语' or SubjectName='外语')) 英语,(SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode='",
					this._Subject[0],
					"') ",
					this._SubjectName[0],
					",(SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode='",
					this._Subject[1],
					"') ",
					this._SubjectName[1],
					", (SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode='",
					this._Subject[2],
					"') ",
					this._SubjectName[2],
					", (SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode='",
					this._Subject[3],
					"') ",
					this._SubjectName[3],
					",(SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode='",
					this._Subject[4],
					"') ",
					this._SubjectName[4],
					", (SELECT Score FROM dbo.pk_Score WHERE StudentId=s.Id AND SubjectCode='",
					this._Subject[5],
					"') ",
					this._SubjectName[5]
				});
				DataSet list = this.bll_Student.GetList(fileName, tabName, string.Concat(new object[]
				{
					" s.ColumnId='",
					base.modelAreaUser.ColumnID,
					"' AND s.GradeId='",
					model.GradeId,
					"'"
				}), "StudentName");
				if (list != null && list.Tables.Count > 0)
				{
					string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生成绩信息.xls";
					DataToExcel.ExportEasy(list.Tables[0], "", text, base.Server.MapPath("/"));
					base.Response.Clear();
					base.Response.ContentType = "application/x-zip-compressed";
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生成绩信息.xls", Encoding.UTF8));
					string filename = base.Server.MapPath(text);
					base.Response.TransmitFile(filename);
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00015EBF File Offset: 0x000140BF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000156 RID: 342
		private ZBPK.Model.pk_Score model_Score = new ZBPK.Model.pk_Score();

		// Token: 0x04000157 RID: 343
		private ZBPK.BLL.pk_Score bll_Score = new ZBPK.BLL.pk_Score();

		// Token: 0x04000158 RID: 344
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();

		// Token: 0x04000159 RID: 345
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x0400015A RID: 346
		private ZBPK.Model.fb_students model_Student = new ZBPK.Model.fb_students();

		// Token: 0x0400015B RID: 347
		private ZBPK.BLL.fb_students bll_Student = new ZBPK.BLL.fb_students();

		// Token: 0x0400015C RID: 348
		private ZBPK.BLL.xk_record bllxk_record = new ZBPK.BLL.xk_record();

		// Token: 0x0400015D RID: 349
		public Guid select_config_id = Guid.Empty;

		// Token: 0x0400015E RID: 350
		public string Name = "";

		// Token: 0x0400015F RID: 351
		private string[] _SubjectName = new string[6];

		// Token: 0x04000160 RID: 352
		private string[] _Subject = new string[6];

		// Token: 0x04000161 RID: 353
		protected HtmlForm form1;

		// Token: 0x04000162 RID: 354
		protected Panel Panel1;

		// Token: 0x04000163 RID: 355
		protected TextBox txtSearch;

		// Token: 0x04000164 RID: 356
		protected Button btnSearch;

		// Token: 0x04000165 RID: 357
		protected HtmlInputButton btnAdd;

		// Token: 0x04000166 RID: 358
		protected Button btnExcel;

		// Token: 0x04000167 RID: 359
		protected FileUpload fuProfessor;

		// Token: 0x04000168 RID: 360
		protected Button btnImport;

		// Token: 0x04000169 RID: 361
		protected DropDownList ddlTest;

		// Token: 0x0400016A RID: 362
		protected Button btnCogradient;

		// Token: 0x0400016B RID: 363
		protected Button btnDel;

		// Token: 0x0400016C RID: 364
		protected Label lblCogradient;

		// Token: 0x0400016D RID: 365
		protected GridView gvInfo;

		// Token: 0x0400016E RID: 366
		protected AspNetPager AspNetPager1;

		// Token: 0x0400016F RID: 367
		protected Label lblMsg;
	}
}

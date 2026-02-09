using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000012 RID: 18
	public class fb_class_operation : AdminCommonJC
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			if (this.select_config_id != Guid.Empty)
			{
				this.model_xkConfig = this.bll_xkConfig.GetModel(this.select_config_id);
				if (this.model_xkConfig != null)
				{
					this._GradeId = this.model_xkConfig.GradeId;
				}
			}
			if (this.bll_Class.GetRecordCount(string.Concat(new object[]
			{
				"ColumnId='",
				base.modelAreaUser.ColumnID,
				"' and GradeId='",
				this._GradeId,
				"'"
			})) > 0)
			{
				this.isHavingClass = "1";
			}
			else
			{
				this.isHavingClass = "2";
			}
			if (!base.IsPostBack)
			{
				this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(base.modelAreaUser.ColumnID);
				if (this.Model_BM_Areas != null)
				{
					this.txtSchool.Text = this.Model_BM_Areas.AreaName;
					DataTable dataTable = this.bll_Student.GetList(string.Concat(new object[]
					{
						"ColumnId='",
						base.modelAreaUser.ColumnID,
						"' and GradeId='",
						this._GradeId,
						"' "
					})).Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable != null)
					{
						int num = Convert.ToInt32(dataTable.Compute("COUNT(Sex)", "Sex='1'"));
						int num2 = Convert.ToInt32(dataTable.Compute("COUNT(Sex)", "Sex='2'"));
						int value = num2 + num;
						int num3 = Convert.ToInt32(Math.Round(Convert.ToDecimal(num) / Convert.ToDecimal(value), 2) * 100m);
						int num4 = Convert.ToInt32(Math.Round(Convert.ToDecimal(num2) / Convert.ToDecimal(value), 2) * 100m);
					}
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000F454 File Offset: 0x0000D654
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (this.cboxCourse.Checked)
			{
				this.model_xkConfig = this.bll_xkConfig.GetModel(this.select_config_id);
				if (this.model_xkConfig != null)
				{
					if (new ZBPK.BLL.xk_record().GetRecordCount(string.Concat(new object[]
					{
						"TermId='",
						this.model_xkConfig.TermId,
						"'AND StudentId IN(SELECT ID FROM fb_students WHERE GradeID='",
						this.model_xkConfig.GradeId,
						"')"
					})) <= 0)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该年级还没有学生选课，暂不能使用选课分班功能');</script>");
						return;
					}
				}
			}
			if (!int.TryParse(this.txtNum.Text.Trim(), out num) || num <= 0)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('班级人数输入有误！请重新输入');</script>");
			}
			else
			{
				this.bll_Class.Delete(string.Concat(new object[]
				{
					"ColumnId='",
					base.modelAreaUser.ColumnID,
					"' and GradeId='",
					this._GradeId,
					"' "
				}));
				this.bll_Student.Update(string.Concat(new object[]
				{
					"ColumnId='",
					base.modelAreaUser.ColumnID,
					"' and GradeId='",
					this._GradeId,
					"' "
				}));
				DataTable dataTable = this.bll_Student.GetList(string.Concat(new object[]
				{
					"ColumnId='",
					base.modelAreaUser.ColumnID,
					"' and GradeId='",
					this._GradeId,
					"'"
				})).Tables[0];
				int count = dataTable.Rows.Count;
				if (count > 0 && dataTable != null)
				{
					if (this.cboxCourse.Checked)
					{
						if (this.ByCourse(num))
						{
							this.model_xkConfig = this.bll_xkConfig.GetModel(this.select_config_id);
							if (this.model_xkConfig != null)
							{
								this.model_xkConfig.RuleCode = new int?(1);
								this.bll_xkConfig.Update(this.model_xkConfig);
							}
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班成功！',{time: 1100}, function(){ColseWindow();}); </script>");
						}
						else
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班失败！请稍后重试'); </script>");
						}
					}
					else if (this.cboxSuccess.Checked)
					{
						if (this.BySuccess(num, this.ddlSuccess.SelectedValue))
						{
							this.model_xkConfig = this.bll_xkConfig.GetModel(this.select_config_id);
							if (this.model_xkConfig != null)
							{
								this.model_xkConfig.RuleCode = new int?(2);
								this.bll_xkConfig.Update(this.model_xkConfig);
							}
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班成功！',{time: 1100}, function(){ColseWindow();}); </script>");
						}
						else
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班失败！请稍后重试'); </script>");
						}
					}
					else if (this.cboxRandom.Checked)
					{
						if (this.ByRandom(num))
						{
							this.model_xkConfig = this.bll_xkConfig.GetModel(this.select_config_id);
							if (this.model_xkConfig != null)
							{
								this.model_xkConfig.RuleCode = new int?(3);
								this.bll_xkConfig.Update(this.model_xkConfig);
							}
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班成功！',{time: 1100}, function(){ColseWindow();}); </script>");
						}
						else
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班失败！请稍后重试'); </script>");
						}
					}
					else if (this.cboxAverage.Checked)
					{
						if (!string.IsNullOrEmpty(this.inrwid.Value))
						{
							bool flag = true;
							string value = this.inrwid.Value;
							string[] array = value.Split(new char[]
							{
								','
							});
							decimal[] array2 = new decimal[array.Length];
							for (int i = 0; i < array.Length; i++)
							{
								array2[i] = Convert.ToDecimal(array[i]);
							}
							for (int i = 0; i < array2.Length; i++)
							{
								if (i != 0)
								{
									if (array2[i] <= array2[i - 1])
									{
										flag = false;
										base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分档成绩存在重复区间！请重新输入'); </script>");
									}
								}
							}
							if (flag)
							{
								if (this.ByAverage(num, array2))
								{
									this.model_xkConfig = this.bll_xkConfig.GetModel(this.select_config_id);
									if (this.model_xkConfig != null)
									{
										this.model_xkConfig.RuleCode = new int?(4);
										this.bll_xkConfig.Update(this.model_xkConfig);
									}
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班成功！',{time: 1100}, function(){ColseWindow();}); </script>");
								}
								else
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('分班失败！请稍后重试'); </script>");
								}
							}
						}
					}
				}
				this.cboxCourse.Checked = (this.cboxSuccess.Checked = (this.cboxRandom.Checked = (this.cboxAverage.Checked = false)));
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000FAE0 File Offset: 0x0000DCE0
		public bool ByCourse(int _Num)
		{
			bool result = false;
			DataTable dataTable = this.bll_Student.GetList_GradeCount("GradeId,TermId", string.Concat(new object[]
			{
				"ColumnId='",
				base.modelAreaUser.ColumnID,
				"' and GradeId='",
				this._GradeId,
				"'  GROUP BY GradeId,TermId "
			})).Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				try
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_Grade = this.bll_Grade.GetModel(new Guid(dataRow["GradeId"].ToString()));
						if (this.model_Grade != null)
						{
							DataTable dataTable2 = this.bll_Student.GetListByRecord(string.Concat(new object[]
							{
								"ColumnId='",
								base.modelAreaUser.ColumnID,
								"' and GradeId='",
								this.model_Grade.ID,
								"'"
							})).Tables[0];
							if (dataTable2.Rows.Count > 0 && dataTable2 != null)
							{
								int num = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(dataTable2.Rows.Count) / Convert.ToDecimal(_Num)));
								for (int i = 1; i <= num; i++)
								{
									Guid guid = Guid.NewGuid();
									this.model_Class = new ZBPK.Model.fb_class();
									this.model_Class.Id = guid;
									this.model_Class.ColumnId = Convert.ToInt32(this.model_Grade.SchoolColumnId);
									this.model_Class.ColumnPath = this.model_Grade.SchoolColumnPath;
									this.model_Class.TermId = new Guid(dataRow["TermId"].ToString());
									this.model_Class.GradeId = this.model_Grade.ID;
									this.model_Class.ClassName = this.bll_Class.GetClassName(this.model_Grade.GradeCode, this.model_Grade.GradeName, i);
									this.model_Class.OrderId = i;
									if (this.bll_Class.Add(this.model_Class))
									{
										int num2 = 0;
										DataTable dataTable3 = new ZBPK.BLL.xk_record().GetListAllRecord(string.Concat(new object[]
										{
											"ColumnId='",
											base.modelAreaUser.ColumnID,
											"' and GradeId='",
											this.model_Grade.ID,
											"'"
										})).Tables[0];
										foreach (object obj2 in dataTable3.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											DataRow[] array = dataTable2.Select("_Subjects='" + dataRow2["_Subjects"] + "'");
											foreach (DataRow dataRow3 in array)
											{
												if (num2 < _Num)
												{
													this.model_Student = this.bll_Student.GetModel(new Guid(dataRow3["StudentID"].ToString()));
													this.model_Student.ClassId = guid;
													this.bll_Student.Update(this.model_Student);
													dataTable2.Rows.Remove(dataRow3);
													num2++;
													result = true;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				catch (Exception)
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000FFA0 File Offset: 0x0000E1A0
		public bool BySuccess(int _Num, string _Type)
		{
			bool result = false;
			try
			{
				DataTable dataTable = this.bll_Student.GetList_GradeCount("GradeId,TermId", string.Concat(new object[]
				{
					"ColumnId='",
					base.modelAreaUser.ColumnID,
					"'  and GradeId='",
					this._GradeId,
					"'  GROUP BY GradeId,TermId "
				})).Tables[0];
				if (dataTable.Rows.Count > 0 && dataTable != null)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_Grade = this.bll_Grade.GetModel(new Guid(dataRow["GradeId"].ToString()));
						if (this.model_Grade != null)
						{
							DataTable dataTable2 = this.bll_Student.GetList("a.Id,a.StudentName,ISNULL( SUM(Score),0) AS Score", "dbo.fb_students a LEFT JOIN dbo.pk_Score b ON a.Id=b.StudentId", string.Concat(new object[]
							{
								"a.ColumnId='",
								base.modelAreaUser.ColumnID,
								"' and a.GradeId='",
								this.model_Grade.ID,
								"' GROUP BY a.Id,a.StudentName"
							}), "Score DESC").Tables[0];
							if (dataTable2.Rows.Count > 0 && dataTable2 != null)
							{
								int num = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(dataTable2.Rows.Count) / Convert.ToDecimal(_Num)));
								int num2 = num;
								if (_Type == "2")
								{
									dataTable2 = this.bll_Student.GetListByJF("a.Id,a.StudentName,ISNULL( SUM(Score),0) AS Score INTO #score ", "dbo.fb_students a LEFT JOIN dbo.pk_Score b ON a.Id=b.StudentId", string.Concat(new object[]
									{
										"a.ColumnId='",
										base.modelAreaUser.ColumnID,
										"' and a.GradeId='",
										this.model_Grade.ID,
										"'  GROUP BY a.Id,a.StudentName ORDER BY Score DESC  SELECT CASE  row_number() over (order by Score desc)%",
										num2,
										" WHEN 0 THEN ",
										num2,
										" ELSE row_number() over (order by Score desc)%",
										num2,
										" END OrderId,  * FROM #score  ORDER BY OrderId,Score DESC DROP TABLE #score"
									})).Tables[0];
								}
								for (int i = 1; i <= num; i++)
								{
									Guid guid = Guid.NewGuid();
									this.model_Class = new ZBPK.Model.fb_class();
									this.model_Class.Id = guid;
									this.model_Class.ColumnId = Convert.ToInt32(this.model_Grade.SchoolColumnId);
									this.model_Class.ColumnPath = this.model_Grade.SchoolColumnPath;
									this.model_Class.TermId = new Guid(dataRow["TermId"].ToString());
									this.model_Class.GradeId = this.model_Grade.ID;
									this.model_Class.ClassName = this.bll_Class.GetClassName(this.model_Grade.GradeCode, this.model_Grade.GradeName, i);
									this.model_Class.OrderId = i;
									if (this.bll_Class.Add(this.model_Class))
									{
										int num3 = 0;
										int num4 = 0;
										foreach (object obj2 in dataTable2.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											if (_Type == "1")
											{
												if (num3 < _Num)
												{
													this.model_Student = this.bll_Student.GetModel(new Guid(dataRow2["Id"].ToString()));
													this.model_Student.ClassId = guid;
													this.bll_Student.Update(this.model_Student);
													dataTable2.Rows[num3].Delete();
													num3++;
													result = true;
												}
											}
											else if (_Type == "2")
											{
												if (i == Convert.ToInt32(dataRow2["OrderId"].ToString()))
												{
													this.model_Student = this.bll_Student.GetModel(new Guid(dataRow2["Id"].ToString()));
													this.model_Student.ClassId = guid;
													this.bll_Student.Update(this.model_Student);
													dataTable2.Rows[num3].Delete();
													num3++;
													result = true;
												}
											}
											num4++;
										}
										dataTable2.AcceptChanges();
									}
									num2--;
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0001055C File Offset: 0x0000E75C
		public bool ByRandom(int _Num)
		{
			bool result = false;
			DataTable dataTable = this.bll_Student.GetList_GradeCount("GradeId,TermId", string.Concat(new object[]
			{
				"ColumnId='",
				base.modelAreaUser.ColumnID,
				"'  and GradeId='",
				this._GradeId,
				"'  GROUP BY GradeId,TermId "
			})).Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				try
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_Grade = this.bll_Grade.GetModel(new Guid(dataRow["GradeId"].ToString()));
						if (this.model_Grade != null)
						{
							DataTable dataTable2 = this.bll_Student.GetList(string.Concat(new object[]
							{
								"ColumnId='",
								base.modelAreaUser.ColumnID,
								"' and GradeId='",
								this.model_Grade.ID,
								"'"
							})).Tables[0];
							if (dataTable2.Rows.Count > 0 && dataTable2 != null)
							{
								int num = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(dataTable2.Rows.Count) / Convert.ToDecimal(_Num)));
								for (int i = 1; i <= num; i++)
								{
									Guid guid = Guid.NewGuid();
									this.model_Class = new ZBPK.Model.fb_class();
									this.model_Class.Id = guid;
									this.model_Class.ColumnId = Convert.ToInt32(this.model_Grade.SchoolColumnId);
									this.model_Class.ColumnPath = this.model_Grade.SchoolColumnPath;
									this.model_Class.TermId = new Guid(dataRow["TermId"].ToString());
									this.model_Class.GradeId = this.model_Grade.ID;
									this.model_Class.ClassName = this.bll_Class.GetClassName(this.model_Grade.GradeCode, this.model_Grade.GradeName, i);
									this.model_Class.OrderId = i;
									if (this.bll_Class.Add(this.model_Class))
									{
										int num2 = 0;
										foreach (object obj2 in dataTable2.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											if (num2 < _Num)
											{
												this.model_Student = this.bll_Student.GetModel(new Guid(dataRow2["Id"].ToString()));
												this.model_Student.ClassId = guid;
												this.bll_Student.Update(this.model_Student);
												dataTable2.Rows[num2].Delete();
												num2++;
												result = true;
											}
										}
										dataTable2.AcceptChanges();
									}
								}
							}
						}
					}
				}
				catch (Exception)
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00010970 File Offset: 0x0000EB70
		public bool ByAverage(int _Num, decimal[] _List)
		{
			bool result = false;
			DataTable dataTable = this.bll_Student.GetList_GradeCount("GradeId,TermId", string.Concat(new object[]
			{
				"ColumnId='",
				base.modelAreaUser.ColumnID,
				"' and GradeId='",
				this._GradeId,
				"'   GROUP BY GradeId,TermId "
			})).Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				try
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = 1;
						this.model_Grade = this.bll_Grade.GetModel(new Guid(dataRow["GradeId"].ToString()));
						if (this.model_Grade != null)
						{
							int subjectCount = new ZBPK.BLL.pk_Score().GetSubjectCount("ColumnId='" + base.modelAreaUser.ColumnID + "'");
							DataTable dataTable2 = this.bll_Student.GetList("a.Id,a.StudentName,ISNULL( SUM(Score),0)/" + subjectCount + " AS Score", "dbo.fb_students a LEFT JOIN dbo.pk_Score b ON a.Id=b.StudentId", string.Concat(new object[]
							{
								"a.ColumnId='",
								base.modelAreaUser.ColumnID,
								"' and a.GradeId='",
								this.model_Grade.ID,
								"' GROUP BY a.Id,a.StudentName"
							}), "Score DESC").Tables[0];
							if (dataTable2.Rows.Count > 0 && dataTable2 != null)
							{
								for (int i = 0; i < _List.Length; i++)
								{
									if (i % 2 == 0)
									{
										int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(dataTable2.Compute("COUNT(Score)", string.Concat(new object[]
										{
											"Score>=",
											_List[i],
											" AND Score<=",
											_List[i + 1]
										}))) / Convert.ToDecimal(_Num)));
										for (int j = 1; j <= num2; j++)
										{
											Guid guid = Guid.NewGuid();
											this.model_Class = new ZBPK.Model.fb_class();
											this.model_Class.Id = guid;
											this.model_Class.ColumnId = Convert.ToInt32(this.model_Grade.SchoolColumnId);
											this.model_Class.ColumnPath = this.model_Grade.SchoolColumnPath;
											this.model_Class.TermId = new Guid(dataRow["TermId"].ToString());
											this.model_Class.GradeId = this.model_Grade.ID;
											this.model_Class.ClassName = this.bll_Class.GetClassName(this.model_Grade.GradeCode, this.model_Grade.GradeName, num);
											this.model_Class.OrderId = num;
											if (this.bll_Class.Add(this.model_Class))
											{
												int num3 = 0;
												DataRow[] array = dataTable2.Select(string.Concat(new object[]
												{
													"Score>=",
													_List[i],
													" AND Score<=",
													_List[i + 1]
												}));
												foreach (DataRow dataRow2 in array)
												{
													if (num3 < _Num)
													{
														this.model_Student = this.bll_Student.GetModel(new Guid(dataRow2["Id"].ToString()));
														this.model_Student.ClassId = guid;
														this.bll_Student.Update(this.model_Student);
														dataTable2.Rows.Remove(dataRow2);
														num3++;
														result = true;
													}
												}
											}
											num++;
										}
									}
								}
							}
						}
					}
				}
				catch (Exception)
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x040000E9 RID: 233
		private YunEdu.Model.BM_Areas Model_BM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x040000EA RID: 234
		private YunEdu.BLL.BM_Areas Bll_BM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000EB RID: 235
		private YunEdu.Model.JC_GradeInfos model_Grade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040000EC RID: 236
		private YunEdu.BLL.JC_GradeInfos bll_Grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040000ED RID: 237
		private ZBPK.BLL.fb_class bll_Class = new ZBPK.BLL.fb_class();

		// Token: 0x040000EE RID: 238
		private ZBPK.Model.fb_class model_Class = new ZBPK.Model.fb_class();

		// Token: 0x040000EF RID: 239
		private ZBPK.BLL.fb_students bll_Student = new ZBPK.BLL.fb_students();

		// Token: 0x040000F0 RID: 240
		private ZBPK.Model.fb_students model_Student = new ZBPK.Model.fb_students();

		// Token: 0x040000F1 RID: 241
		private ZBPK.Model.xk_select_config model_xkConfig = new ZBPK.Model.xk_select_config();

		// Token: 0x040000F2 RID: 242
		private ZBPK.BLL.xk_select_config bll_xkConfig = new ZBPK.BLL.xk_select_config();

		// Token: 0x040000F3 RID: 243
		public string isHavingClass = "";

		// Token: 0x040000F4 RID: 244
		public Guid select_config_id = Guid.Empty;

		// Token: 0x040000F5 RID: 245
		public Guid _GradeId = Guid.Empty;

		// Token: 0x040000F6 RID: 246
		protected HtmlForm form1;

		// Token: 0x040000F7 RID: 247
		protected Label lblMsg;

		// Token: 0x040000F8 RID: 248
		protected TextBox txtSchool;

		// Token: 0x040000F9 RID: 249
		protected TextBox txtNum;

		// Token: 0x040000FA RID: 250
		protected CheckBox cboxCourse;

		// Token: 0x040000FB RID: 251
		protected CheckBox cboxSuccess;

		// Token: 0x040000FC RID: 252
		protected DropDownList ddlSuccess;

		// Token: 0x040000FD RID: 253
		protected CheckBox cboxRandom;

		// Token: 0x040000FE RID: 254
		protected CheckBox cboxAverage;

		// Token: 0x040000FF RID: 255
		protected Label lblPrompt;

		// Token: 0x04000100 RID: 256
		protected TextBox txtnow1;

		// Token: 0x04000101 RID: 257
		protected HtmlInputButton btnAdd;

		// Token: 0x04000102 RID: 258
		protected Button btnSubmit;

		// Token: 0x04000103 RID: 259
		protected HtmlInputHidden inrwid;

		// Token: 0x04000104 RID: 260
		protected Panel pel;
	}
}

using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x02000004 RID: 4
	public class fb_students_list : AdminCommonJC
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00003FE4 File Offset: 0x000021E4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			if (!base.IsPostBack)
			{
				if (!(this.select_config_id != Guid.Empty))
				{
					throw new Exception("请先发布选课信息！");
				}
				this.BindClass();
				this.Bind();
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00004084 File Offset: 0x00002284
		private void BindClass()
		{
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
				this.ddlClass.DataSource = this.bllclass.GetClass(base.modelAreaUser.ColumnID, base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, model.GradeId);
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "Id";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择班级==", ""));
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00004148 File Offset: 0x00002348
		public void Bind()
		{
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
						"选课分班(查看学生)"
					});
				}
			}
			string where = this.GetWhere();
			string text = "fb_students a left join fb_class b on a.ClassId = b.Id ";
			string showField = "  a.*,b.ClassName";
			string orderField = " ClassName";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
			if (this.AspNetPager1.RecordCount > 0)
			{
				this.nextstep.Style.Add("display", "black");
			}
			else
			{
				this.nextstep.Style.Add("display", "none");
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000428C File Offset: 0x0000248C
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnID = '" + base.modelAreaUser.ColumnID + "'");
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
				stringBuilder.Append(" and a.GradeId  = '" + model.GradeId + "'");
			}
			if (this.ddlClass.SelectedValue != "")
			{
				stringBuilder.Append(" and a.ClassId = '" + this.ddlClass.SelectedValue + " '");
			}
			if (!string.IsNullOrEmpty(this.txtIdCard.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and ( a.IdCardNo like  '" + this.txtIdCard.Text.Trim() + "%' or charindex('{0}',a.StudentName)>0  ) ", DataSecurity.FilteSQLStrAll(this.txtIdCard.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000439C File Offset: 0x0000259C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					DataTable dataTable = new ZBPK.BLL.pk_Score().GetList("StudentId='" + guid + "'").Tables[0];
					DataTable dataTable2 = new ZBPK.BLL.xk_record().GetList("StudentId='" + guid + "'").Tables[0];
					this.modelstudents = this.bllstudents.GetModel(guid);
					if (dataTable.Rows.Count > 0 || dataTable2.Rows.Count > 0)
					{
						MessageBox.Show(this, "已存在成绩或选课记录，不能删除！");
					}
					else if (this.modelstudents != null)
					{
						DataTable dataTable3 = this.bllclass.GetList("Id='" + this.modelstudents.ClassId + "'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							MessageBox.Show(this, "已存班级，不能删除！");
						}
						else
						{
							this.bllstudents.Delete(guid);
							MessageBox.Show(this, "删除成功！");
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000045AC File Offset: 0x000027AC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelstudents = this.bllstudents.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.modelstudents != null)
				{
					Label label = (Label)e.Row.FindControl("lblGrade");
					Label label2 = (Label)e.Row.FindControl("lblSex");
					this.modelgrade = this.bllgrade.GetModel(this.modelstudents.GradeId);
					if (this.modelgrade != null)
					{
						label.Text = this.modelgrade.GradeName;
					}
					if (label2.Text == "1")
					{
						label2.Text = "男";
					}
					else
					{
						label2.Text = "女";
					}
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000046BB File Offset: 0x000028BB
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000046C5 File Offset: 0x000028C5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000046D0 File Offset: 0x000028D0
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
				stringBuilder.Append("<li>文件内容格式不正确！" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004804 File Offset: 0x00002A04
		protected string ImportData(DataTable dt)
		{
			int num = 0;
			int num2 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new DataTable();
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
				}
			}
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num3 = i + 2;
					string text = dt.Rows[i]["姓名"].ToString();
					if (string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("<li>excel:第" + num3 + "行,姓名：不能为空！</li>");
					}
					else
					{
						string text2 = dt.Rows[i]["身份证号"].ToString();
						if (string.IsNullOrEmpty(text2))
						{
							stringBuilder.Append("<li>excel:第" + num3 + "行,身份证号：不能为空！</li>");
						}
						else if (!PageValidate.CheckIDCard(text2))
						{
							stringBuilder.Append("<li>excel:第" + num3 + "行,身份证号：非法！</li>");
						}
						else
						{
							string text3 = dt.Rows[i]["性别"].ToString();
							if (string.IsNullOrEmpty(text3))
							{
								stringBuilder.Append("<li>excel:第" + num3 + "行,性别：不能为空！</li>");
							}
							else
							{
								string text4;
								if (text3.Trim() == "男")
								{
									text4 = "1";
								}
								else
								{
									if (!(text3.Trim() == "女"))
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>excel:第",
											num3,
											"行,性别 ",
											text3,
											"格式错误！</li>"
										}));
										goto IL_655;
									}
									text4 = "2";
								}
								dataTable.DefaultView.RowFilter = "GradeName='" + dt.Rows[i]["年级"] + "'";
								string text5 = dt.Rows[i]["年级"].ToString();
								Guid empty = Guid.Empty;
								if (string.IsNullOrEmpty(text5))
								{
									stringBuilder.Append("<li>excel:第" + num3 + "行,年级：不能为空！</li>");
								}
								else if (dataTable.DefaultView.Count == 0)
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>第",
										num3,
										"行,年级：",
										text5,
										"：不存在！</li>"
									}));
								}
								else
								{
									DataRow[] array = dataTable.Select("GradeName='" + text5 + "'");
									empty = new Guid(array[0]["Id"].ToString());
									ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
									if (model != null)
									{
										if (empty != model.GradeId)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num3,
												"行,年级：",
												text5,
												"：不是本年级！</li>"
											}));
											goto IL_655;
										}
									}
									if (this.bllstudents.ExistsByIdCardNo(text2, Guid.Empty))
									{
										this.modelstudents = this.bllstudents.GetModel(text2);
										this.modelstudents.ColumnId = base.modelAreaUser.ColumnID;
										this.modelstudents.ColumnPath = base.modelAreaUser.ColumnPath;
										this.modelstudents.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
										this.modelstudents.StudentName = text.Trim();
										this.modelstudents.IdCardNo = text2.Trim();
										this.modelstudents.Sex = text4.Trim();
										this.modelstudents.GradeId = empty;
										if (this.bllstudents.Update(this.modelstudents))
										{
											num2++;
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num3,
												"行,身份证：",
												text2,
												"：已存在，更新其他信息！</li>"
											}));
										}
									}
									else
									{
										this.modelstudents = new ZBPK.Model.fb_students();
										this.modelstudents.Id = Guid.NewGuid();
										this.modelstudents.ColumnId = base.modelAreaUser.ColumnID;
										this.modelstudents.ColumnPath = base.modelAreaUser.ColumnPath;
										this.modelstudents.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
										this.modelstudents.StudentName = text.Trim();
										this.modelstudents.IdCardNo = text2.Trim();
										this.modelstudents.Sex = text4.Trim();
										this.modelstudents.GradeId = empty;
										if (this.bllstudents.Add(this.modelstudents))
										{
											num++;
										}
									}
								}
							}
						}
					}
					IL_655:;
				}
			}
			catch
			{
				stringBuilder.Append("<li>模板错误，请重新下载模板</li>");
			}
			stringBuilder.Append(string.Concat(new object[]
			{
				"<li> 全部数据：",
				dt.Rows.Count,
				"条  导入成功：",
				num,
				"条 更新成功：",
				num2,
				"条</li> "
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x0400001A RID: 26
		private YunEdu.Model.JC_GradeInfos modelgrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400001B RID: 27
		private YunEdu.BLL.JC_GradeInfos bllgrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400001C RID: 28
		private ZBPK.Model.fb_students modelstudents = new ZBPK.Model.fb_students();

		// Token: 0x0400001D RID: 29
		private ZBPK.BLL.fb_students bllstudents = new ZBPK.BLL.fb_students();

		// Token: 0x0400001E RID: 30
		private ZBPK.Model.fb_class modelclass = new ZBPK.Model.fb_class();

		// Token: 0x0400001F RID: 31
		private ZBPK.BLL.fb_class bllclass = new ZBPK.BLL.fb_class();

		// Token: 0x04000020 RID: 32
		private YunEdu.Model.JC_StudentInfos modelstuinfo = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000021 RID: 33
		private YunEdu.BLL.JC_StudentInfos bllstuinfo = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000022 RID: 34
		public string Name = "";

		// Token: 0x04000023 RID: 35
		public Guid select_config_id = Guid.Empty;

		// Token: 0x04000024 RID: 36
		protected HtmlForm form1;

		// Token: 0x04000025 RID: 37
		protected HtmlGenericControl nextstep;

		// Token: 0x04000026 RID: 38
		protected Panel pnlPage;

		// Token: 0x04000027 RID: 39
		protected Panel Panel1;

		// Token: 0x04000028 RID: 40
		protected DropDownList ddlClass;

		// Token: 0x04000029 RID: 41
		protected TextBox txtIdCard;

		// Token: 0x0400002A RID: 42
		protected Button btnSearch;

		// Token: 0x0400002B RID: 43
		protected HtmlInputButton btnAdd;

		// Token: 0x0400002C RID: 44
		protected HtmlInputButton btnTB;

		// Token: 0x0400002D RID: 45
		protected FileUpload fuProfessor;

		// Token: 0x0400002E RID: 46
		protected Button btnImport;

		// Token: 0x0400002F RID: 47
		protected Button btnDel;

		// Token: 0x04000030 RID: 48
		protected GridView gvInfo;

		// Token: 0x04000031 RID: 49
		protected AspNetPager AspNetPager1;

		// Token: 0x04000032 RID: 50
		protected Label lblMessage;
	}
}

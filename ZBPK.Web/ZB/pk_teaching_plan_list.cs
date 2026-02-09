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
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Common;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x0200001C RID: 28
	public class pk_teaching_plan_list : AdminCommonJC
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00017378 File Offset: 0x00015578
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindSelect();
				this.Bind();
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000173A0 File Offset: 0x000155A0
		public void BindSelect()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
				}
			}
			DataTable dataSource2 = new ZBPK.BLL.pk_subjects().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			this.ddlSubject.DataSource = dataSource2;
			this.ddlSubject.DataValueField = "SubjectCode";
			this.ddlSubject.DataTextField = "SubjectName";
			this.ddlSubject.DataBind();
			this.ddlSubject.Items.Insert(0, new ListItem("==请选择==", "-1"));
			CommonEnum.DropDownList(this.ddlSubjectCategory, typeof(CommonEnum.SubjectCategory));
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			this.ddlClass.Items.Insert(1, new ListItem("走班", "0"));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000175B0 File Offset: 0x000157B0
		public void BindClass()
		{
			this.ddlClass.Items.Clear();
			if (this.ddlGrade.SelectedValue != "-1")
			{
				DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList(0, "GradeId='" + this.ddlGrade.SelectedValue + "'", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataSource;
				this.ddlClass.DataValueField = "Id";
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataBind();
			}
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			this.ddlClass.Items.Insert(1, new ListItem("走班", "0"));
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000176A0 File Offset: 0x000158A0
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("pk_teaching_plan");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField = "ColumnId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0001773C File Offset: 0x0001593C
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (this.ddlGrade.SelectedValue != "-1")
			{
				stringBuilder.Append(" and GradeId='" + this.ddlGrade.SelectedValue + "'");
			}
			if (this.ddlClass.SelectedValue != "-1")
			{
				if (this.ddlClass.SelectedValue == "0")
				{
					stringBuilder.Append(" and ClassId='" + Guid.Empty + "'");
				}
				else
				{
					stringBuilder.Append(" and ClassId='" + this.ddlClass.SelectedValue + "'");
				}
			}
			if (this.ddlSubject.SelectedValue != "-1")
			{
				stringBuilder.Append(" and SubjectCode='" + this.ddlSubject.SelectedValue + "'");
			}
			if (this.ddlSubjectCategory.SelectedValue != "-1")
			{
				stringBuilder.Append(" and SubjectCategory='" + this.ddlSubjectCategory.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND (charindex('{0}',SubjectLPNum)>0 or charindex('{0}',NumOfWeek)>0 )", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000178F3 File Offset: 0x00015AF3
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00017900 File Offset: 0x00015B00
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Teacher = this.bll_Teacher.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Teacher != null)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Teacher.GradeId);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblGrade");
						label.Text = model.GradeName;
					}
					if (this.model_Teacher.ClassId != Guid.Empty)
					{
						YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(this.model_Teacher.ClassId);
						if (model2 != null)
						{
							Label label2 = (Label)e.Row.FindControl("lblClass");
							label2.Text = model2.ClassName;
						}
					}
					ZBPK.Model.pk_subjects modelBySubjectCode = new ZBPK.BLL.pk_subjects().GetModelBySubjectCode(this.model_Teacher.SubjectCode, this.model_Teacher.ColumnId);
					if (modelBySubjectCode != null)
					{
						Label label3 = (Label)e.Row.FindControl("lblSubject");
						label3.Text = modelBySubjectCode.SubjectName;
					}
					Label label4 = (Label)e.Row.FindControl("lblCategory");
					label4.Text = CommonEnum.GetSubjectCategory(this.model_Teacher.SubjectCategory);
					YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_Teacher.TeacherId);
					if (model3 != null)
					{
						Label label5 = (Label)e.Row.FindControl("lblTeacher");
						label5.Text = model3.CName;
					}
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
					bm_Areas = bm_Areas2.GetModel(this.model_Teacher.ColumnId);
					if (bm_Areas != null)
					{
						Label label6 = (Label)e.Row.FindControl("lblSchool");
						label6.Text = bm_Areas.AreaName;
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00017B90 File Offset: 0x00015D90
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_Teacher.Delete(new Guid(g)))
				{
					this.Bind();
					MessageBox.Show(this, "删除成功!");
				}
				else
				{
					MessageBox.Show(this, "删除出错!");
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00017C1D File Offset: 0x00015E1D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00017C27 File Offset: 0x00015E27
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00017C34 File Offset: 0x00015E34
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
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00017D68 File Offset: 0x00015F68
		protected string ImportData(DataTable dt)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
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
					dataTable2 = new YunEdu.BLL.JC_ClassInfos().GetList(0, string.Concat(new object[]
					{
						" GradeId IN (SELECT GradeId FROM dbo.JC_GradeInfos WHERE SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"')"
					}), "OrderId").Tables[0];
				}
			}
			DataTable dataTable3 = new ZBPK.BLL.pk_subjects().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			DataTable dataTable4 = new YunEdu.BLL.UserInfos().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num2 = i + 2;
					dataTable.DefaultView.RowFilter = "GradeName='" + dt.Rows[i]["年级"] + "'";
					string text = dt.Rows[i]["年级"].ToString();
					Guid empty = Guid.Empty;
					if (string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("<li>excel:第" + num2 + "行,年级：不能为空！</li>");
					}
					else if (dataTable.DefaultView.Count == 0)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<li>第",
							num2,
							"行,年级：",
							text,
							"：不存在！</li>"
						}));
					}
					else
					{
						DataRow[] array = dataTable.Select("GradeName='" + text + "'");
						empty = new Guid(array[0]["Id"].ToString());
						dataTable2.DefaultView.RowFilter = "ClassName='" + dt.Rows[i]["班级"] + "'";
						string text2 = dt.Rows[i]["班级"].ToString();
						Guid empty2 = Guid.Empty;
						if (!string.IsNullOrEmpty(text2))
						{
							if (dataTable2.DefaultView.Count == 0)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>第",
									num2,
									"行,班级：",
									text2,
									"：不存在！</li>"
								}));
								goto IL_89F;
							}
							DataRow[] array2 = dataTable2.Select("ClassName='" + text2 + "'");
							empty2 = new Guid(array2[0]["Id"].ToString());
						}
						dataTable3.DefaultView.RowFilter = "SubjectName='" + dt.Rows[i]["课程"] + "'";
						string text3 = dt.Rows[i]["课程"].ToString();
						if (string.IsNullOrEmpty(text3))
						{
							stringBuilder.Append("<li>excel:第" + num2 + "行,课程：不能为空！</li>");
						}
						else if (dataTable3.DefaultView.Count == 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<li>第",
								num2,
								"行,课程：",
								text3,
								"：不存在！</li>"
							}));
						}
						else
						{
							DataRow[] array2 = dataTable3.Select("SubjectName='" + text3 + "'");
							string subjectCode = array2[0]["SubjectCode"].ToString();
							string text4 = dt.Rows[i]["课程性质"].ToString();
							if (string.IsNullOrEmpty(text4))
							{
								stringBuilder.Append("<li>excel:第" + num2 + "行,课程性质：不能为空！</li>");
							}
							else if (this.GetCategoryVal(text4) == "")
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>第",
									num2,
									"行,课程性质：",
									text4,
									"：不存在！</li>"
								}));
							}
							else
							{
								string categoryVal = this.GetCategoryVal(text4);
								string text5 = dt.Rows[i]["教师身份证"].ToString();
								dataTable4.DefaultView.RowFilter = "IdCard='" + DESEncrypt.Encrypt(text5) + "'";
								Guid empty3 = Guid.Empty;
								if (string.IsNullOrEmpty(text5))
								{
									stringBuilder.Append("<li>excel:第" + num2 + "行,教师身份证：不能为空！</li>");
								}
								else if (dataTable4.DefaultView.Count == 0)
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>第",
										num2,
										"行,教师身份证：",
										text5,
										"：不存在！</li>"
									}));
								}
								else
								{
									array2 = dataTable4.Select("IdCard='" + DESEncrypt.Encrypt(text5) + "'");
									empty3 = new Guid(array2[0]["UserID"].ToString());
									int num3 = 0;
									string text6 = dt.Rows[i]["连排节数"].ToString();
									if (!int.TryParse(text6, out num3) || num3 <= 0)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num2,
											"行,课程连排节数：",
											text6,
											",格式错误，请设为大于0的正整数！</li>"
										}));
									}
									else
									{
										num3 = Convert.ToInt32(text6);
										int num4 = 0;
										string text7 = dt.Rows[i]["周课时"].ToString();
										if (!int.TryParse(text7, out num4) || num4 <= 0)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,周课时：",
												text7,
												",格式错误，请设为大于0的正整数！</li>"
											}));
										}
										else
										{
											num4 = Convert.ToInt32(text7);
											this.model_Teacher = new ZBPK.Model.pk_teaching_plan();
											this.model_Teacher.GradeId = empty;
											this.model_Teacher.ClassId = empty2;
											this.model_Teacher.SubjectCode = subjectCode;
											this.model_Teacher.SubjectCategory = categoryVal;
											this.model_Teacher.TeacherId = empty3;
											this.model_Teacher.SubjectLPNum = num3;
											this.model_Teacher.NumOfWeek = num4;
											this.model_Teacher.ColumnId = base.modelAreaUser.ColumnID;
											this.model_Teacher.ColumnPath = base.modelAreaUser.ColumnPath;
											if (this.bll_Teacher.Add(this.model_Teacher))
											{
												num++;
											}
										}
									}
								}
							}
						}
					}
					IL_89F:;
				}
			}
			catch
			{
				stringBuilder.Append("<li>导入模板格式错误，请使用最新下载的模板</li>");
			}
			stringBuilder.Append("<li>导入设备成功" + num + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0001868C File Offset: 0x0001688C
		private string GetCategoryVal(string categoryName)
		{
			string result = "";
			string description = EnumDescription.GetDescription(CommonEnum.SubjectCategory.Elective);
			string description2 = EnumDescription.GetDescription(CommonEnum.SubjectCategory.Required);
			if (categoryName == description2)
			{
				result = Convert.ToString(1);
			}
			if (categoryName == description)
			{
				result = Convert.ToString(2);
			}
			return result;
		}

		// Token: 0x0400019D RID: 413
		private ZBPK.Model.pk_teaching_plan model_Teacher = new ZBPK.Model.pk_teaching_plan();

		// Token: 0x0400019E RID: 414
		private ZBPK.BLL.pk_teaching_plan bll_Teacher = new ZBPK.BLL.pk_teaching_plan();

		// Token: 0x0400019F RID: 415
		protected HtmlForm form1;

		// Token: 0x040001A0 RID: 416
		protected Panel Panel1;

		// Token: 0x040001A1 RID: 417
		protected Label lblGrade;

		// Token: 0x040001A2 RID: 418
		protected DropDownList ddlGrade;

		// Token: 0x040001A3 RID: 419
		protected Label lblClass;

		// Token: 0x040001A4 RID: 420
		protected DropDownList ddlClass;

		// Token: 0x040001A5 RID: 421
		protected Label lblSubject;

		// Token: 0x040001A6 RID: 422
		protected DropDownList ddlSubject;

		// Token: 0x040001A7 RID: 423
		protected Label lblType;

		// Token: 0x040001A8 RID: 424
		protected DropDownList ddlSubjectCategory;

		// Token: 0x040001A9 RID: 425
		protected TextBox txtSearch;

		// Token: 0x040001AA RID: 426
		protected Button btnSearch;

		// Token: 0x040001AB RID: 427
		protected HtmlInputButton btnAdd;

		// Token: 0x040001AC RID: 428
		protected FileUpload fuProfessor;

		// Token: 0x040001AD RID: 429
		protected Button btnImport;

		// Token: 0x040001AE RID: 430
		protected GridView gvInfo;

		// Token: 0x040001AF RID: 431
		protected AspNetPager AspNetPager1;

		// Token: 0x040001B0 RID: 432
		protected Label lblMessage;
	}
}

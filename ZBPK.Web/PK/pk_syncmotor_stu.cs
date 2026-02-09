using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x02000005 RID: 5
	public class pk_syncmotor_stu : AdminCommonJC
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00004FA8 File Offset: 0x000031A8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			if (!base.IsPostBack)
			{
				this.BindDdl();
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00005008 File Offset: 0x00003208
		private void BindDdl()
		{
			this.model_xkcfg = this.bll_xkcfg.GetModel(this.select_config_id);
			if (this.model_xkcfg != null)
			{
				this.modelgrade = this.bllgrade.GetModel(this.model_xkcfg.GradeId);
				if (this.modelgrade != null)
				{
					this.ddlGrade1.Items.Insert(0, new ListItem(this.modelgrade.GradeName ?? "", string.Concat(this.model_xkcfg.GradeId)));
					this.BindClass1();
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000050B0 File Offset: 0x000032B0
		private void BindClass1()
		{
			this.ddlClass1.DataSource = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
			{
				" SchoolId = ",
				base.modelAreaUser.ColumnID,
				" and GradeId = '",
				new Guid(this.ddlGrade1.SelectedValue),
				"'"
			}), "*", "OrderId");
			this.ddlClass1.DataTextField = "ClassName";
			this.ddlClass1.DataValueField = "Id";
			this.ddlClass1.DataBind();
			this.ddlClass1.Items.Insert(0, new ListItem("==全部==", ""));
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00005180 File Offset: 0x00003380
		protected void btnCheckSubmit_Click(object sender, EventArgs e)
		{
			this.modelstudents = new ZBPK.Model.fb_students();
			this.modelstudents.ColumnId = base.modelAreaUser.ColumnID;
			this.modelstudents.ColumnPath = base.modelAreaUser.ColumnPath;
			this.modelstudents.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ddlGrade1.SelectedValue != "0")
			{
				if (this.ddlClass1.SelectedValue != "")
				{
					DataTable dataTable = this.bllstuinfo.GetList(string.Concat(new object[]
					{
						"ColumnId = ",
						base.modelAreaUser.ColumnID,
						" and SchoolYear = '",
						base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
						"' and ClassId = '",
						new Guid(this.ddlClass1.SelectedValue),
						"'"
					})).Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable != null)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.modelstudents.Id = new Guid(dataRow["Id"].ToString());
							this.modelstudents.GradeId = new Guid(this.ddlGrade1.SelectedValue);
							this.modelstudents.StudentName = dataRow["StudentName"].ToString();
							this.modelstudents.IdCardNo = dataRow["IdCardNo"].ToString();
							this.modelstudents.Sex = dataRow["Sex"].ToString();
							if (!this.bllstudents.Exists(new Guid(dataRow["Id"].ToString())))
							{
								if (this.bllstudents.Add(this.modelstudents))
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('同步成功！',{time: 2000}, function(){ColseWindow(); });</script>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>同步成功,姓名：",
										dataRow["StudentName"].ToString(),
										"，身份证：",
										dataRow["IdCardNo"].ToString(),
										"</li>"
									}));
								}
								else
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('同步失败！');</script>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li style='color:red;'>同步失败,姓名：",
										dataRow["StudentName"].ToString(),
										"，身份证：",
										dataRow["IdCardNo"].ToString(),
										"</li>"
									}));
								}
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li style='color:red;'>同步失败,姓名：",
									dataRow["StudentName"].ToString(),
									"，身份证：",
									dataRow["IdCardNo"].ToString(),
									"已存在！</li>"
								}));
							}
						}
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('无可同步的学生！');</script>");
					}
				}
				else
				{
					DataTable dataTable = this.bllstuinfo.GetList(string.Concat(new object[]
					{
						"ColumnId = ",
						base.modelAreaUser.ColumnID,
						" and SchoolYear = '",
						base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
						"' and GradeId = '",
						new Guid(this.ddlGrade1.SelectedValue),
						"'"
					})).Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable != null)
					{
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							this.modelstudents.Id = new Guid(dataRow["Id"].ToString());
							this.modelstudents.GradeId = new Guid(this.ddlGrade1.SelectedValue);
							this.modelstudents.StudentName = dataRow["StudentName"].ToString();
							this.modelstudents.IdCardNo = dataRow["IdCardNo"].ToString();
							this.modelstudents.Sex = dataRow["Sex"].ToString();
							if (!this.bllstudents.Exists(new Guid(dataRow["Id"].ToString())))
							{
								if (this.bllstudents.Add(this.modelstudents))
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('同步成功！',{time: 2000}, function(){ColseWindow(); });</script>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>同步成功,姓名：",
										dataRow["StudentName"].ToString(),
										"，身份证：",
										dataRow["IdCardNo"].ToString(),
										"</li>"
									}));
								}
								else
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('同步失败！');</script>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li style='color:red;'>同步失败,姓名：",
										dataRow["StudentName"].ToString(),
										"，身份证：",
										dataRow["IdCardNo"].ToString(),
										"</li>"
									}));
								}
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li style='color:red;'>同步失败,姓名：",
									dataRow["StudentName"].ToString(),
									"，身份证：",
									dataRow["IdCardNo"].ToString(),
									"已存在！</li>"
								}));
							}
						}
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('无可同步的学生！');</script>");
					}
				}
			}
			else
			{
				DataTable dataTable = this.bllstuinfo.GetList(string.Concat(new object[]
				{
					"ColumnId = ",
					base.modelAreaUser.ColumnID,
					" and SchoolYear = '",
					base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
					"'"
				})).Tables[0];
				if (dataTable.Rows.Count > 0 && dataTable != null)
				{
					foreach (object obj3 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj3;
						this.modelstudents.Id = new Guid(dataRow["Id"].ToString());
						this.modelstudents.GradeId = new Guid(dataRow["GradeId"].ToString());
						this.modelstudents.StudentName = dataRow["StudentName"].ToString();
						this.modelstudents.IdCardNo = dataRow["IdCardNo"].ToString();
						this.modelstudents.Sex = dataRow["Sex"].ToString();
						if (!this.bllstudents.Exists(new Guid(dataRow["Id"].ToString())))
						{
							if (this.bllstudents.Add(this.modelstudents))
							{
								base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('同步成功！',{time: 2000}, function(){ColseWindow(); });</script>");
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>同步成功,姓名：",
									dataRow["StudentName"].ToString(),
									"，身份证：",
									dataRow["IdCardNo"].ToString(),
									"</li>"
								}));
							}
							else
							{
								base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('同步失败！');</script>");
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li style='color:red;'>同步失败,姓名：",
									dataRow["StudentName"].ToString(),
									"，身份证：",
									dataRow["IdCardNo"].ToString(),
									"</li>"
								}));
							}
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li style='color:red;'>同步失败,姓名：",
								dataRow["StudentName"].ToString(),
								"，身份证：",
								dataRow["IdCardNo"].ToString(),
								"已存在！</li>"
							}));
						}
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('无可同步的学生！');</script>");
				}
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x04000033 RID: 51
		private YunEdu.Model.JC_GradeInfos modelgrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000034 RID: 52
		private YunEdu.BLL.JC_GradeInfos bllgrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000035 RID: 53
		private ZBPK.Model.fb_students modelstudents = new ZBPK.Model.fb_students();

		// Token: 0x04000036 RID: 54
		private ZBPK.BLL.fb_students bllstudents = new ZBPK.BLL.fb_students();

		// Token: 0x04000037 RID: 55
		private ZBPK.Model.fb_class modelclass = new ZBPK.Model.fb_class();

		// Token: 0x04000038 RID: 56
		private ZBPK.BLL.fb_class bllclass = new ZBPK.BLL.fb_class();

		// Token: 0x04000039 RID: 57
		private YunEdu.Model.JC_StudentInfos modelstuinfo = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400003A RID: 58
		private YunEdu.BLL.JC_StudentInfos bllstuinfo = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400003B RID: 59
		private ZBPK.Model.xk_select_config model_xkcfg = new ZBPK.Model.xk_select_config();

		// Token: 0x0400003C RID: 60
		private ZBPK.BLL.xk_select_config bll_xkcfg = new ZBPK.BLL.xk_select_config();

		// Token: 0x0400003D RID: 61
		private Guid select_config_id = Guid.Empty;

		// Token: 0x0400003E RID: 62
		protected HtmlForm form1;

		// Token: 0x0400003F RID: 63
		protected DropDownList ddlGrade1;

		// Token: 0x04000040 RID: 64
		protected DropDownList ddlClass1;

		// Token: 0x04000041 RID: 65
		protected Button btnCheckSubmit;

		// Token: 0x04000042 RID: 66
		protected Label lblMessage;
	}
}

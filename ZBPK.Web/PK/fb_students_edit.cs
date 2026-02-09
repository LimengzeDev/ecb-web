using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x02000003 RID: 3
	public class fb_students_edit : AdminCommonJC
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00003A00 File Offset: 0x00001C00
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.Id);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.Show();
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003AA8 File Offset: 0x00001CA8
		public void BindGrade()
		{
			this.ddlGrade.DataSource = this.bllgrade.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataBind();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003B10 File Offset: 0x00001D10
		public void Show()
		{
			this.modelstudents = this.bllstudents.GetModel(this.Id);
			if (this.modelstudents != null)
			{
				this.txtName.Text = this.modelstudents.StudentName;
				this.txtIDCradNo.Text = this.modelstudents.IdCardNo.ToString();
				this.ddlGrade.SelectedValue = this.modelstudents.GradeId.ToString();
				this.ddlSex.SelectedValue = this.modelstudents.Sex.ToString();
			}
			this.model_xkcfg = this.bll_xkcfg.GetModel(this.select_config_id);
			if (this.model_xkcfg != null)
			{
				this.ddlGrade.SelectedValue = this.model_xkcfg.GradeId.ToString();
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003C04 File Offset: 0x00001E04
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.modelstudents = this.bllstudents.GetModel(this.Id);
				this.modelstudents.ColumnId = base.modelAreaUser.ColumnID;
				this.modelstudents.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_xkcfg = this.bll_xkcfg.GetModel(this.select_config_id);
				if (this.model_xkcfg != null)
				{
					this.modelstudents.GradeId = this.model_xkcfg.GradeId;
					this.modelstudents.TermId = this.model_xkcfg.TermId;
				}
				this.modelstudents.StudentName = this.txtName.Text.Trim();
				this.modelstudents.IdCardNo = this.txtIDCradNo.Text.Trim();
				this.modelstudents.Sex = this.ddlSex.SelectedValue;
				if (!this.bllstudents.ExistsByIdCardNo(this.txtIDCradNo.Text.Trim(), this.Id))
				{
					if (this.bllstudents.Update(this.modelstudents))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('修改成功！',{time: 2000}, function(){ColseWindow(); });</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('修改失败！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtIDCradNo.Text.Trim() + "已存在！');</script>");
				}
			}
			else
			{
				this.modelstudents = new ZBPK.Model.fb_students();
				this.modelstudents.Id = Guid.NewGuid();
				this.modelstudents.ColumnId = base.modelAreaUser.ColumnID;
				this.modelstudents.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_xkcfg = this.bll_xkcfg.GetModel(this.select_config_id);
				if (this.model_xkcfg != null)
				{
					this.modelstudents.GradeId = this.model_xkcfg.GradeId;
					this.modelstudents.TermId = this.model_xkcfg.TermId;
				}
				this.modelstudents.StudentName = this.txtName.Text.Trim();
				this.modelstudents.IdCardNo = this.txtIDCradNo.Text.Trim();
				this.modelstudents.Sex = this.ddlSex.SelectedValue;
				if (!this.bllstudents.ExistsByIdCardNo(this.txtIDCradNo.Text.Trim(), this.Id))
				{
					if (this.bllstudents.Add(this.modelstudents))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('新增成功！',{time: 2000}, function(){ColseWindow(); });</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('新增失败！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtIDCradNo.Text.Trim() + "已存在！');</script>");
				}
			}
		}

		// Token: 0x0400000B RID: 11
		private YunEdu.Model.JC_GradeInfos modelgrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400000C RID: 12
		private YunEdu.BLL.JC_GradeInfos bllgrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400000D RID: 13
		private ZBPK.Model.fb_students modelstudents = new ZBPK.Model.fb_students();

		// Token: 0x0400000E RID: 14
		private ZBPK.BLL.fb_students bllstudents = new ZBPK.BLL.fb_students();

		// Token: 0x0400000F RID: 15
		private ZBPK.Model.xk_select_config model_xkcfg = new ZBPK.Model.xk_select_config();

		// Token: 0x04000010 RID: 16
		private ZBPK.BLL.xk_select_config bll_xkcfg = new ZBPK.BLL.xk_select_config();

		// Token: 0x04000011 RID: 17
		public Guid Id = Guid.Empty;

		// Token: 0x04000012 RID: 18
		public Guid select_config_id = Guid.Empty;

		// Token: 0x04000013 RID: 19
		protected HtmlForm form1;

		// Token: 0x04000014 RID: 20
		protected DropDownList ddlGrade;

		// Token: 0x04000015 RID: 21
		protected TextBox txtName;

		// Token: 0x04000016 RID: 22
		protected TextBox txtIDCradNo;

		// Token: 0x04000017 RID: 23
		protected DropDownList ddlSex;

		// Token: 0x04000018 RID: 24
		protected Button btnSubmit;

		// Token: 0x04000019 RID: 25
		protected Button btnExit;
	}
}

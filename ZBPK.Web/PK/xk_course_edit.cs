using System;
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
	// Token: 0x02000008 RID: 8
	public class xk_course_edit : AdminCommonJC
	{
		// Token: 0x0600002D RID: 45 RVA: 0x000065B8 File Offset: 0x000047B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.Show();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00006620 File Offset: 0x00004820
		public void BindGrade()
		{
			this.ddlGrade.DataSource = this.bllgrade.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataBind();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00006688 File Offset: 0x00004888
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnID = '" + base.modelAreaUser.ColumnID + "'");
			return stringBuilder.ToString();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000066C8 File Offset: 0x000048C8
		public void Show()
		{
			this.model_xkcourse = this.bll_xkcourse.GetModel(this.Id);
			if (this.model_xkcourse != null)
			{
				this.txtName.Text = this.model_xkcourse.Name.ToString();
				this.txtMaxNum.Text = this.model_xkcourse.MaxNum.Value.ToString();
				this.txtMinNum.Text = this.model_xkcourse.MinNum.Value.ToString();
				this.modelgrade = this.bllgrade.GetModel(this.model_xkcourse.GradeId);
				if (this.modelgrade != null)
				{
					this.ddlGrade.SelectedValue = this.modelgrade.ID.ToString();
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000067BC File Offset: 0x000049BC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.txtMinNum.Text.Trim().Length <= 4 && this.txtMaxNum.Text.Trim().Length <= 4)
			{
				if (this.Id != Guid.Empty)
				{
					this.model_xkcourse = this.bll_xkcourse.GetModel(this.Id);
					this.model_xkcourse.Name = this.txtName.Text.Trim();
					this.model_xkcourse.MaxNum = new int?(Convert.ToInt32(this.txtMaxNum.Text.ToString()));
					this.model_xkcourse.MinNum = new int?(Convert.ToInt32(this.txtMinNum.Text.Trim()));
					this.model_xkcourse.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
					this.model_xkcourse.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_xkcourse.ColumnPath = base.modelAreaUser.ColumnPath;
					if (!this.bll_xkcourse.ExistsbyName(this.Id, this.txtName.Text.Trim(), base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, base.modelAreaUser.ColumnID, new Guid(this.ddlGrade.SelectedValue)))
					{
						if (this.bll_xkcourse.Update(this.model_xkcourse))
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
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtName.Text.Trim() + "已存在！');</script>");
					}
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('最大值或最小值超出界限9999');</script>");
			}
		}

		// Token: 0x04000059 RID: 89
		private ZBPK.Model.xk_course model_xkcourse = new ZBPK.Model.xk_course();

		// Token: 0x0400005A RID: 90
		private ZBPK.BLL.xk_course bll_xkcourse = new ZBPK.BLL.xk_course();

		// Token: 0x0400005B RID: 91
		private ZBPK.Model.pk_subjects model_pksubject = new ZBPK.Model.pk_subjects();

		// Token: 0x0400005C RID: 92
		private ZBPK.BLL.pk_subjects bll_pxsubject = new ZBPK.BLL.pk_subjects();

		// Token: 0x0400005D RID: 93
		private YunEdu.Model.JC_GradeInfos modelgrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400005E RID: 94
		private YunEdu.BLL.JC_GradeInfos bllgrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400005F RID: 95
		public Guid Id = Guid.Empty;

		// Token: 0x04000060 RID: 96
		protected HtmlForm form1;

		// Token: 0x04000061 RID: 97
		protected DropDownList ddlGrade;

		// Token: 0x04000062 RID: 98
		protected TextBox txtName;

		// Token: 0x04000063 RID: 99
		protected TextBox txtMaxNum;

		// Token: 0x04000064 RID: 100
		protected TextBox txtMinNum;

		// Token: 0x04000065 RID: 101
		protected Button btnSubmit;

		// Token: 0x04000066 RID: 102
		protected Button btnExit;
	}
}

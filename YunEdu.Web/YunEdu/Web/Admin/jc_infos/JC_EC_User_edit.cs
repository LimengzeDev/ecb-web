using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000146 RID: 326
	public class JC_EC_User_edit : Page
	{
		// Token: 0x0600090E RID: 2318 RVA: 0x000C5314 File Offset: 0x000C3514
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Show();
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000C5370 File Offset: 0x000C3570
		private void Show()
		{
			this.model = new YunEdu.BLL.JC_EC_User().GetModel(new Guid(this.id));
			this.lblStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.model.UserId).StudentName;
			this.ddlType.SelectedValue = this.model.Rank.ToString();
			this.txtRemarks.Text = this.model.Remarks;
			this.txtContent.Text = this.model.Evaluate;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x000C5410 File Offset: 0x000C3610
		private void Edit()
		{
			this.model = new YunEdu.BLL.JC_EC_User().GetModel(new Guid(this.id));
			this.model.Rank = new int?(int.Parse(this.ddlType.SelectedValue));
			this.model.Remarks = this.txtRemarks.Text;
			this.model.Evaluate = this.txtContent.Text;
			new YunEdu.BLL.JC_EC_User().Update(this.model);
			MessageBox.ShowAndRedirect(this, "保存成功！", "JC_EC_User_list.aspx?&id=" + base.Request.QueryString["ecid"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x000C54D9 File Offset: 0x000C36D9
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.Edit();
		}

		// Token: 0x04001123 RID: 4387
		private string id = string.Empty;

		// Token: 0x04001124 RID: 4388
		private YunEdu.Model.JC_EC_User model = new YunEdu.Model.JC_EC_User();

		// Token: 0x04001125 RID: 4389
		protected HtmlForm form1;

		// Token: 0x04001126 RID: 4390
		protected Label lblStudent;

		// Token: 0x04001127 RID: 4391
		protected DropDownList ddlType;

		// Token: 0x04001128 RID: 4392
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001129 RID: 4393
		protected TextBox txtRemarks;

		// Token: 0x0400112A RID: 4394
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x0400112B RID: 4395
		protected TextBox txtContent;

		// Token: 0x0400112C RID: 4396
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400112D RID: 4397
		protected Button btnSubmit;
	}
}

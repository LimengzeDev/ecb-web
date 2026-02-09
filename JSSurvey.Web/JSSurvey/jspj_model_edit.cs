using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x02000004 RID: 4
	public class jspj_model_edit : AdminCommonJC
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000040C0 File Offset: 0x000022C0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004139 File Offset: 0x00002339
		private void Show()
		{
			base.CheckIsHistory(false);
			this.modelModel = this.bllModel.GetModel(this.id);
			this.txtName.Text = this.modelModel.Name;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004174 File Offset: 0x00002374
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.id != Guid.Empty)
			{
				this.modelModel = this.bllModel.GetModel(this.id);
				if (this.bllModel.GetRecordCount(string.Concat(new string[]
				{
					"Name='",
					this.txtName.Text.Trim(),
					"' and Name != '",
					this.modelModel.Name,
					"'"
				})) > 0)
				{
					MessageBox.Show(this, "保存失败：该值已存在！");
					return;
				}
				this.modelModel.Name = this.txtName.Text.Trim();
				this.bllModel.Update(this.modelModel);
			}
			else
			{
				if (this.bllModel.GetRecordCount("Name='" + this.txtName.Text.Trim() + "'") > 0)
				{
					MessageBox.Show(this, "保存失败：该值已存在！");
					return;
				}
				this.modelModel.Id = Guid.NewGuid();
				this.modelModel.Name = this.txtName.Text.Trim();
				this.bllModel.Add(this.modelModel);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x0400000B RID: 11
		private JSSurvey.BLL.jspj_model bllModel = new JSSurvey.BLL.jspj_model();

		// Token: 0x0400000C RID: 12
		private JSSurvey.Model.jspj_model modelModel = new JSSurvey.Model.jspj_model();

		// Token: 0x0400000D RID: 13
		private Guid id = Guid.Empty;

		// Token: 0x0400000E RID: 14
		protected HtmlForm form1;

		// Token: 0x0400000F RID: 15
		protected TextBox txtName;

		// Token: 0x04000010 RID: 16
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000011 RID: 17
		protected Button btnSubmit;
	}
}

using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000018 RID: 24
	public class nxwrz_prizes_edit : AdminCommonJC
	{
		// Token: 0x0600009A RID: 154 RVA: 0x0000FD4E File Offset: 0x0000DF4E
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.Bind();
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000FD7C File Offset: 0x0000DF7C
		private void Bind()
		{
			Guid empty = Guid.Empty;
			if (Guid.TryParse(base.Request.QueryString["id"].ToString(), out empty))
			{
				this.model_prizes = this.bll_prizes.GetModel(empty);
				this.hidId.Value = this.model_prizes.Id.ToString();
				this.txtName.Text = this.model_prizes.Name;
				this.txtOrderId.Text = this.model_prizes.OrderId.ToString();
				if (this.model_prizes.IsShowWinner)
				{
					this.btnTrue.Checked = true;
					return;
				}
				this.btnFalse.Checked = true;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000FE4C File Offset: 0x0000E04C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				if (this.bll_prizes.GetRecordCount("Name='" + this.txtName.Text.Trim() + "'") > 0)
				{
					MessageBox.ResponseScript(this, "layer.msg('已经存在相同奖项')");
					return;
				}
				this.model_prizes.Name = this.txtName.Text.Trim();
				if (this.btnTrue.Checked)
				{
					this.model_prizes.IsShowWinner = true;
				}
				if (this.btnFalse.Checked)
				{
					this.model_prizes.IsShowWinner = false;
				}
				int num = 0;
				if (int.TryParse(this.txtOrderId.Text, out num))
				{
					this.model_prizes.OrderId = new int?(int.Parse(this.txtOrderId.Text));
				}
				this.model_prizes.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_prizes.ColumnPath = this.model_prizes.ColumnPath;
				if (this.bll_prizes.Add(this.model_prizes))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!');ColseWindow()</script>");
					return;
				}
				MessageBox.ResponseScript(this, "layer.msg('新增失败，请检查数据是否正确!!');");
				return;
			}
			else
			{
				this.model_prizes = this.bll_prizes.GetModel(new Guid(base.Request.QueryString["id"]));
				this.model_prizes.Name = this.txtName.Text;
				if (this.btnTrue.Checked)
				{
					this.model_prizes.IsShowWinner = true;
				}
				if (this.btnFalse.Checked)
				{
					this.model_prizes.IsShowWinner = false;
				}
				int num2 = 0;
				if (int.TryParse(this.txtOrderId.Text, out num2))
				{
					this.model_prizes.OrderId = new int?(int.Parse(this.txtOrderId.Text));
				}
				this.model_prizes.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_prizes.ColumnPath = this.model_prizes.ColumnPath;
				if (this.bll_prizes.Update(this.model_prizes))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑成功!');ColseWindow()</script>");
					return;
				}
				MessageBox.ResponseScript(this, "layer.msg('编辑失败，请检查数据是否正确!!');");
				return;
			}
		}

		// Token: 0x04000102 RID: 258
		private NXWRZ.BLL.nxwrz_prizes bll_prizes = new NXWRZ.BLL.nxwrz_prizes();

		// Token: 0x04000103 RID: 259
		private NXWRZ.Model.nxwrz_prizes model_prizes = new NXWRZ.Model.nxwrz_prizes();

		// Token: 0x04000104 RID: 260
		public string str_id;

		// Token: 0x04000105 RID: 261
		protected HtmlForm form1;

		// Token: 0x04000106 RID: 262
		protected TextBox txtName;

		// Token: 0x04000107 RID: 263
		protected RadioButton btnTrue;

		// Token: 0x04000108 RID: 264
		protected RadioButton btnFalse;

		// Token: 0x04000109 RID: 265
		protected TextBox txtOrderId;

		// Token: 0x0400010A RID: 266
		protected Button btnSubmit;

		// Token: 0x0400010B RID: 267
		protected HiddenField hidId;
	}
}

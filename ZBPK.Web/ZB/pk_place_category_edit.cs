using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000013 RID: 19
	public class pk_place_category_edit : AdminCommonJC
	{
		// Token: 0x06000080 RID: 128 RVA: 0x00010F0C File Offset: 0x0000F10C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00010F6C File Offset: 0x0000F16C
		public void Show()
		{
			this.model_pkpc = this.bll_pkpc.GetModel(this.Id);
			if (this.model_pkpc != null)
			{
				this.txtName.Text = this.model_pkpc.CategoryName;
				this.txtCode.Text = this.model_pkpc.CategoryCode;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00010FD0 File Offset: 0x0000F1D0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model_pkpc = this.bll_pkpc.GetModel(this.Id);
				this.model_pkpc.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_pkpc.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_pkpc.CategoryName = this.txtName.Text.Trim();
				this.model_pkpc.CategoryCode = this.txtCode.Text.Trim();
				if (!this.bll_pkpc.ExistsByNameCode(this.Id, this.txtCode.Text.Trim(), this.txtName.Text.Trim(), base.modelAreaUser.ColumnID))
				{
					if (this.bll_pkpc.Update(this.model_pkpc))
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
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", string.Concat(new string[]
					{
						"<script>layer.msg('",
						this.txtName.Text.Trim(),
						" 或",
						this.txtCode.Text.Trim(),
						"已存在！');</script>"
					}));
				}
			}
			else
			{
				this.model_pkpc = new ZBPK.Model.pk_place_category();
				this.model_pkpc.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_pkpc.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_pkpc.CategoryName = this.txtName.Text.Trim();
				this.model_pkpc.CategoryCode = this.txtCode.Text.Trim();
				if (!this.bll_pkpc.ExistsByNameCode(this.Id, this.txtCode.Text.Trim(), this.txtName.Text.Trim(), base.modelAreaUser.ColumnID))
				{
					if (this.bll_pkpc.Add(this.model_pkpc))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加成功！',{time: 2000}, function(){ColseWindow(); });</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加失败！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", string.Concat(new string[]
					{
						"<script>layer.msg('",
						this.txtName.Text.Trim(),
						" 或",
						this.txtCode.Text.Trim(),
						"已存在！');</script>"
					}));
				}
			}
		}

		// Token: 0x04000105 RID: 261
		private ZBPK.Model.pk_place_category model_pkpc = new ZBPK.Model.pk_place_category();

		// Token: 0x04000106 RID: 262
		private ZBPK.BLL.pk_place_category bll_pkpc = new ZBPK.BLL.pk_place_category();

		// Token: 0x04000107 RID: 263
		public Guid Id = Guid.Empty;

		// Token: 0x04000108 RID: 264
		protected HtmlForm form1;

		// Token: 0x04000109 RID: 265
		protected TextBox txtName;

		// Token: 0x0400010A RID: 266
		protected TextBox txtCode;

		// Token: 0x0400010B RID: 267
		protected Button btnSubmit;

		// Token: 0x0400010C RID: 268
		protected Button btnExit;
	}
}

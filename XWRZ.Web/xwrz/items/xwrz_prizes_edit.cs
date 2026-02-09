using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XWRZ.BLL;
using XWRZ.Model;
using YunEdu.Authority;

namespace XWRZ.Web.xwrz.items
{
	// Token: 0x0200000A RID: 10
	public class xwrz_prizes_edit : AdminCommonJC
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00003B4A File Offset: 0x00001D4A
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.Bind();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003B78 File Offset: 0x00001D78
		private void Bind()
		{
			int num = 0;
			if (int.TryParse(base.Request.QueryString["id"].ToString(), out num))
			{
				this.model_prizes = this.bll_prizes.GetModel(int.Parse(base.Request.QueryString["id"].ToString()));
				this.hidId.Value = this.model_prizes.Id.ToString();
				this.txtName.Text = this.model_prizes.name;
				this.txtOrderId.Text = this.model_prizes.OrderId.ToString();
				if (this.model_prizes.Category == "1")
				{
					this.btnWeek.Checked = true;
				}
				if (this.model_prizes.Category == "2")
				{
					this.btnMonth.Checked = true;
				}
				if (this.model_prizes.IsShowWinner)
				{
					this.btnTrue.Checked = true;
					return;
				}
				this.btnFalse.Checked = true;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003C9C File Offset: 0x00001E9C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidId.Value))
			{
				this.model_prizes.name = this.txtName.Text;
				if (this.btnWeek.Checked)
				{
					this.model_prizes.Category = "1";
				}
				if (this.btnMonth.Checked)
				{
					this.model_prizes.Category = "2";
				}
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
					this.model_prizes.OrderId = int.Parse(this.txtOrderId.Text);
				}
				this.model_prizes.ColumnId = base.modelAreaUser.ColumnID;
				this.model_prizes.ColumnPath = this.model_prizes.ColumnPath;
				if (this.bll_prizes.Add(this.model_prizes) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!');ColseWindow()</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增失败，请检查数据是否正确!');</script>");
				return;
			}
			else
			{
				this.model_prizes.Id = int.Parse(this.hidId.Value);
				this.model_prizes.name = this.txtName.Text;
				if (this.btnWeek.Checked)
				{
					this.model_prizes.Category = "1";
				}
				if (this.btnMonth.Checked)
				{
					this.model_prizes.Category = "2";
				}
				if (this.btnTrue.Checked)
				{
					this.model_prizes.IsShowWinner = true;
				}
				if (this.btnFalse.Checked)
				{
					this.model_prizes.IsShowWinner = false;
				}
				int orderId = this.model_prizes.OrderId;
				if (int.TryParse(this.txtOrderId.Text, out orderId))
				{
					this.model_prizes.OrderId = int.Parse(this.txtOrderId.Text);
				}
				this.model_prizes.ColumnId = base.modelAreaUser.ColumnID;
				this.model_prizes.ColumnPath = this.model_prizes.ColumnPath;
				if (this.bll_prizes.Update(this.model_prizes))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑成功!');ColseWindow()</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑失败，请检查数据是否正确!');</script>");
				return;
			}
		}

		// Token: 0x04000045 RID: 69
		private XWRZ.BLL.xwrz_prizes bll_prizes = new XWRZ.BLL.xwrz_prizes();

		// Token: 0x04000046 RID: 70
		private XWRZ.Model.xwrz_prizes model_prizes = new XWRZ.Model.xwrz_prizes();

		// Token: 0x04000047 RID: 71
		public string str_id;

		// Token: 0x04000048 RID: 72
		protected HtmlForm form1;

		// Token: 0x04000049 RID: 73
		protected TextBox txtName;

		// Token: 0x0400004A RID: 74
		protected RadioButton btnWeek;

		// Token: 0x0400004B RID: 75
		protected RadioButton btnMonth;

		// Token: 0x0400004C RID: 76
		protected RadioButton btnTrue;

		// Token: 0x0400004D RID: 77
		protected RadioButton btnFalse;

		// Token: 0x0400004E RID: 78
		protected TextBox txtOrderId;

		// Token: 0x0400004F RID: 79
		protected Button btnSubmit;

		// Token: 0x04000050 RID: 80
		protected HiddenField hidId;
	}
}

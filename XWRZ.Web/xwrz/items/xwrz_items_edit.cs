using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XWRZ.BLL;
using XWRZ.Model;
using YunEdu.Authority;

namespace XWRZ.Web.xwrz.items
{
	// Token: 0x02000008 RID: 8
	public class xwrz_items_edit : AdminCommonJC
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00003519 File Offset: 0x00001719
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.Bind();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003548 File Offset: 0x00001748
		private void Bind()
		{
			int num = 0;
			if (int.TryParse(base.Request.QueryString["id"].ToString(), out num))
			{
				this.model_items = this.bll_items.GetModel(int.Parse(base.Request.QueryString["id"].ToString()));
				this.txtDescription.Text = this.model_items.Description;
				this.txtMaxScore.Text = this.model_items.MaxScore.ToString();
				this.txtOrderId.Text = this.model_items.OrderId.ToString();
				this.txtRule.Text = this.model_items.Rule;
				this.hidId.Value = this.model_items.Id.ToString();
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003634 File Offset: 0x00001834
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidId.Value))
			{
				this.model_items.Description = this.txtDescription.Text;
				int num = 10;
				if (int.TryParse(this.txtMaxScore.Text, out num))
				{
					this.model_items.MaxScore = int.Parse(this.txtMaxScore.Text);
				}
				int num2 = 0;
				if (int.TryParse(this.txtOrderId.Text, out num2))
				{
					this.model_items.OrderId = int.Parse(this.txtOrderId.Text);
				}
				this.model_items.Rule = this.txtRule.Text;
				this.model_items.ColumnId = base.modelAreaUser.ColumnID;
				this.model_items.ColumnPath = this.model_items.ColumnPath;
				if (this.bll_items.Add(this.model_items) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!');ColseWindow()</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增失败，请检查数据是否正确!');</script>");
				return;
			}
			else
			{
				this.model_items.Id = int.Parse(this.hidId.Value);
				this.model_items.Description = this.txtDescription.Text;
				int maxScore = this.model_items.MaxScore;
				if (int.TryParse(this.txtMaxScore.Text, out maxScore))
				{
					this.model_items.MaxScore = int.Parse(this.txtMaxScore.Text);
				}
				int orderId = this.model_items.OrderId;
				if (int.TryParse(this.txtOrderId.Text, out orderId))
				{
					this.model_items.OrderId = int.Parse(this.txtOrderId.Text);
				}
				this.model_items.Rule = this.txtRule.Text;
				this.model_items.ColumnId = base.modelAreaUser.ColumnID;
				this.model_items.ColumnPath = this.model_items.ColumnPath;
				if (this.bll_items.Update(this.model_items))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑成功!');ColseWindow()</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑失败，请检查数据是否正确!');</script>");
				return;
			}
		}

		// Token: 0x0400002F RID: 47
		private XWRZ.BLL.xwrz_items bll_items = new XWRZ.BLL.xwrz_items();

		// Token: 0x04000030 RID: 48
		private XWRZ.Model.xwrz_items model_items = new XWRZ.Model.xwrz_items();

		// Token: 0x04000031 RID: 49
		public string str_id;

		// Token: 0x04000032 RID: 50
		protected HtmlForm form1;

		// Token: 0x04000033 RID: 51
		protected TextBox txtMaxScore;

		// Token: 0x04000034 RID: 52
		protected TextBox txtOrderId;

		// Token: 0x04000035 RID: 53
		protected TextBox txtDescription;

		// Token: 0x04000036 RID: 54
		protected TextBox txtRule;

		// Token: 0x04000037 RID: 55
		protected Button btnSubmit;

		// Token: 0x04000038 RID: 56
		protected HiddenField hidId;
	}
}

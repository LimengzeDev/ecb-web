using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.Authority;

namespace KCAP.Web.kcap
{
	// Token: 0x0200000F RID: 15
	public class kcap_rooms_edit : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x000073A4 File Offset: 0x000055A4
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

		// Token: 0x0600003F RID: 63 RVA: 0x00007404 File Offset: 0x00005604
		public void Show()
		{
			this.model_kcap_rooms = this.bll_kcap_rooms.GetModel(this.Id);
			if (this.model_kcap_rooms != null)
			{
				this.txtName.Text = this.model_kcap_rooms.Name;
				this.txtSort.Text = this.model_kcap_rooms.Sort.ToString();
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00007470 File Offset: 0x00005670
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model_kcap_rooms = this.bll_kcap_rooms.GetModel(this.Id);
				this.model_kcap_rooms.Name = this.txtName.Text.Trim();
				this.model_kcap_rooms.Sort = Convert.ToInt32(this.txtSort.Text);
				if (!this.bll_kcap_rooms.Exists(this.Id, this.txtName.Text.Trim(), base.modelAreaUser.ColumnID))
				{
					if (this.bll_kcap_rooms.Update(this.model_kcap_rooms))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');ColseWindow();</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改失败！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('" + this.txtName.Text.Trim() + "已存在！');</script>");
				}
			}
			else
			{
				this.model_kcap_rooms = new KCAP.Model.kcap_rooms();
				this.model_kcap_rooms.Name = this.txtName.Text.Trim();
				this.model_kcap_rooms.Sort = Convert.ToInt32(this.txtSort.Text);
				this.model_kcap_rooms.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_kcap_rooms.Columnpath = base.modelAreaUser.ColumnPath;
				if (!this.bll_kcap_rooms.Exists(this.Id, this.txtName.Text.Trim(), base.modelAreaUser.ColumnID))
				{
					if (this.bll_kcap_rooms.Add(this.model_kcap_rooms))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('新增成功！');ColseWindow();</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('新增失败！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('" + this.txtName.Text.Trim() + "已存在！');</script>");
				}
			}
		}

		// Token: 0x04000082 RID: 130
		private KCAP.Model.kcap_rooms model_kcap_rooms = new KCAP.Model.kcap_rooms();

		// Token: 0x04000083 RID: 131
		private KCAP.BLL.kcap_rooms bll_kcap_rooms = new KCAP.BLL.kcap_rooms();

		// Token: 0x04000084 RID: 132
		private Guid Id = Guid.Empty;

		// Token: 0x04000085 RID: 133
		protected HtmlForm form1;

		// Token: 0x04000086 RID: 134
		protected TextBox txtName;

		// Token: 0x04000087 RID: 135
		protected TextBox txtSort;

		// Token: 0x04000088 RID: 136
		protected Button btnSubmit;

		// Token: 0x04000089 RID: 137
		protected Button btnExit;
	}
}

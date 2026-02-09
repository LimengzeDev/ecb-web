using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000011 RID: 17
	public class commentItems_edit : AdminCommonJC
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00007E70 File Offset: 0x00006070
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this.id))
				{
					this.Show();
					return;
				}
				if (base.modelAreaUser.ColumnDepth <= 3)
				{
					throw new Exception("您没有所属学校 , 只有校级用户可操作");
				}
				this.txtOrder.Text = this.bllCommentItems.GetRecordCount("SchoolColumnId=" + base.modelAreaUser.ColumnID).ToString();
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00007F1C File Offset: 0x0000611C
		private void Show()
		{
			this.modelCommentItems = this.bllCommentItems.GetModel(new Guid(this.id));
			this.txtName.Text = this.modelCommentItems.Name;
			this.txtOrder.Text = this.modelCommentItems.OrderId.ToString();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00007F80 File Offset: 0x00006180
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			int value = 0;
			if (!int.TryParse(this.txtOrder.Text, out value))
			{
				this.txtOrder.Focus();
				MessageBox.Show(this, "排序：请输入整数！");
				return;
			}
			if (!string.IsNullOrEmpty(this.id))
			{
				this.modelCommentItems = this.bllCommentItems.GetModel(new Guid(this.id));
				this.modelCommentItems.Name = this.txtName.Text.Trim();
				this.modelCommentItems.OrderId = new int?(value);
				this.modelCommentItems.ModifyUserId = new Guid(base.UserId);
				this.modelCommentItems.ModifyTime = new DateTime?(DateTime.Now);
				this.bllCommentItems.Update(this.modelCommentItems);
			}
			else
			{
				this.modelCommentItems.Name = this.txtName.Text.Trim();
				this.modelCommentItems.OrderId = new int?(value);
				this.modelCommentItems.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelCommentItems.CreatorUserId = new Guid(base.UserId);
				this.modelCommentItems.CreateTime = new DateTime?(DateTime.Now);
				this.bllCommentItems.Add(this.modelCommentItems);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x04000070 RID: 112
		private XSDA.Model.DA_ZD_CommentItems modelCommentItems = new XSDA.Model.DA_ZD_CommentItems();

		// Token: 0x04000071 RID: 113
		private XSDA.BLL.DA_ZD_CommentItems bllCommentItems = new XSDA.BLL.DA_ZD_CommentItems();

		// Token: 0x04000072 RID: 114
		private string id = string.Empty;

		// Token: 0x04000073 RID: 115
		protected HtmlForm form1;

		// Token: 0x04000074 RID: 116
		protected TextBox txtName;

		// Token: 0x04000075 RID: 117
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000076 RID: 118
		protected TextBox txtOrder;

		// Token: 0x04000077 RID: 119
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000078 RID: 120
		protected Button btnSubmit;
	}
}

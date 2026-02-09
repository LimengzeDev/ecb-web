using System;
using System.Drawing;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x0200007B RID: 123
	public class mail_type_edit : AdminCommonJC
	{
		// Token: 0x060002CF RID: 719 RVA: 0x00037F18 File Offset: 0x00036118
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.id = base.Request.QueryString["id"].Trim();
			}
			this.txtModuleColor.Attributes.Add("readonly", "true");
			this.txtSelectColor.Attributes.Add("readonly", "true");
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this.id))
				{
					if (this.bllMailType.Exists(int.Parse(this.id)))
					{
						this.ShowInfo();
						return;
					}
					MessageBox.ShowAndRedirect(this, "参数有误！", "mail_type_list.aspx?MenuId=" + base.Request.QueryString["MenuId"], "error", "错误");
					return;
				}
				else
				{
					this.txtTypeName.Focus();
				}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0003800C File Offset: 0x0003620C
		private void ShowInfo()
		{
			int num = 0;
			if (int.TryParse(this.id, out num))
			{
				this.modelMailType = this.bllMailType.GetModel(int.Parse(this.id));
				if (this.modelMailType != null)
				{
					this.txtTypeName.Value = this.modelMailType.TypeName;
					this.txtModuleColor.Text = this.modelMailType.Color;
					this.txtSelectColor.BackColor = Color.FromName(this.modelMailType.Color);
					this.ddlType.SelectedValue = this.modelMailType.Rank.ToString();
					this.chkUsed.Checked = this.modelMailType.IsUsed;
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000380D8 File Offset: 0x000362D8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.txtSelectColor.BackColor = Color.FromName(this.txtModuleColor.Text.Trim());
			if (string.IsNullOrEmpty(this.txtTypeName.Value.Trim()))
			{
				MessageBox.Show(this, "分类名称不能为空！", "warning", "提示");
				return;
			}
			if (string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				MessageBox.Show(this, "请选择重要程度！", "warning", "提示");
				return;
			}
			if (string.IsNullOrEmpty(this.txtModuleColor.Text.Trim()))
			{
				MessageBox.Show(this, "请选择标记颜色！", "warning", "提示");
				return;
			}
			this.modelMailType.TypeName = this.txtTypeName.Value.Trim();
			this.modelMailType.Color = this.txtModuleColor.Text.Trim();
			this.modelMailType.Rank = new int?(int.Parse(this.ddlType.SelectedValue.Trim()));
			this.modelMailType.IsUsed = this.chkUsed.Checked;
			this.modelMailType.CreateUser = Guid.Parse(base.UserId);
			this.modelMailType.CreateTime = new DateTime?(DateTime.Now);
			if (!string.IsNullOrEmpty(this.id))
			{
				this.modelMailType.TypeID = int.Parse(this.id);
				this.bllMailType.Update(this.modelMailType);
			}
			else
			{
				this.bllMailType.Add(this.modelMailType);
			}
			MessageBox.ShowAndRedirect(this, "提交成功！", "mail_type_list.aspx?MenuId=" + base.Request.QueryString["MenuId"], "succeed", "");
		}

		// Token: 0x04000630 RID: 1584
		private OA.Model.OA_MailTypes modelMailType = new OA.Model.OA_MailTypes();

		// Token: 0x04000631 RID: 1585
		private OA.BLL.OA_MailTypes bllMailType = new OA.BLL.OA_MailTypes();

		// Token: 0x04000632 RID: 1586
		private string id = string.Empty;

		// Token: 0x04000633 RID: 1587
		protected HtmlForm form1;

		// Token: 0x04000634 RID: 1588
		protected HtmlInputText txtTypeName;

		// Token: 0x04000635 RID: 1589
		protected TextBox txtModuleColor;

		// Token: 0x04000636 RID: 1590
		protected TextBox txtSelectColor;

		// Token: 0x04000637 RID: 1591
		protected DropDownList ddlType;

		// Token: 0x04000638 RID: 1592
		protected HtmlInputCheckBox chkUsed;

		// Token: 0x04000639 RID: 1593
		protected Button btnSubmit;
	}
}

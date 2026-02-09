using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.common
{
	// Token: 0x0200001A RID: 26
	public class commonType_edit : AdminCommonJC
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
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
				this.txtOrder.Text = this.bllCommonType.GetRecordCount("SchoolColumnId=" + base.modelAreaUser.ColumnID).ToString();
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000D27C File Offset: 0x0000B47C
		private void Show()
		{
			this.modelCommonType = this.bllCommonType.GetModel(new Guid(this.id));
			this.txtText.Text = this.modelCommonType.TypeText;
			this.txtValue.Text = this.modelCommonType.TypeValue;
			this.txtOrder.Text = this.modelCommonType.OrderId.ToString();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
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
				this.modelCommonType = this.bllCommonType.GetModel(new Guid(this.id));
				if (this.bllCommonType.GetRecordCount(string.Concat(new string[]
				{
					"TypeValue='",
					this.txtValue.Text.Trim(),
					"' and TypeValue != '",
					this.modelCommonType.TypeValue,
					"'"
				})) > 0)
				{
					MessageBox.Show(this, "保存失败：该值已存在！");
					return;
				}
				this.modelCommonType.TypeText = this.txtText.Text.Trim();
				this.modelCommonType.TypeValue = this.txtValue.Text.Trim();
				this.modelCommonType.OrderId = new int?(value);
				this.modelCommonType.ModifyUserId = new Guid(base.UserId);
				this.modelCommonType.ModifyTime = new DateTime?(DateTime.Now);
				this.bllCommonType.Update(this.modelCommonType);
			}
			else
			{
				if (this.bllCommonType.GetRecordCount("TypeValue='" + this.txtValue.Text.Trim() + "'") > 0)
				{
					MessageBox.Show(this, "保存失败：该值已存在！");
					return;
				}
				this.modelCommonType.TypeText = this.txtText.Text;
				this.modelCommonType.TypeValue = this.txtValue.Text;
				this.modelCommonType.OrderId = new int?(value);
				this.modelCommonType.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelCommonType.CreatorUserId = new Guid(base.UserId);
				this.modelCommonType.CreateTime = new DateTime?(DateTime.Now);
				this.bllCommonType.Add(this.modelCommonType);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x0400011D RID: 285
		private XSDA.BLL.DA_ZD_CommonType bllCommonType = new XSDA.BLL.DA_ZD_CommonType();

		// Token: 0x0400011E RID: 286
		private XSDA.Model.DA_ZD_CommonType modelCommonType = new XSDA.Model.DA_ZD_CommonType();

		// Token: 0x0400011F RID: 287
		private string id = string.Empty;

		// Token: 0x04000120 RID: 288
		protected HtmlForm form1;

		// Token: 0x04000121 RID: 289
		protected TextBox txtText;

		// Token: 0x04000122 RID: 290
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000123 RID: 291
		protected TextBox txtValue;

		// Token: 0x04000124 RID: 292
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000125 RID: 293
		protected TextBox txtOrder;

		// Token: 0x04000126 RID: 294
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000127 RID: 295
		protected Button btnSubmit;
	}
}

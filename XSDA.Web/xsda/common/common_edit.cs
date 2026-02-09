using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.common
{
	// Token: 0x0200001C RID: 28
	public class common_edit : AdminCommonJC
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x0000D944 File Offset: 0x0000BB44
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlType, new XSDA.BLL.DA_ZD_CommonType().GetList("").Tables[0], "", "TypeText", "ID", "请选择类别", "");
				if (!string.IsNullOrEmpty(this.id))
				{
					this.Show();
				}
				else
				{
					if (!base.RoleLevel.Contains(4.ToString()) && !base.RoleLevel.Contains(1.ToString()))
					{
						throw new Exception("你没有权限");
					}
					this.ddlType.SelectedValue = base.Request.QueryString["Type"];
				}
			}
			if (string.IsNullOrEmpty(this.id) && !string.IsNullOrEmpty(base.modelAreaUser.ColumnID.ToString()) && !string.IsNullOrEmpty(this.ddlType.SelectedValue) && string.IsNullOrEmpty(this.txtOrder.Text))
			{
				this.txtOrder.Text = this.bllCommon.GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId=",
					base.modelAreaUser.ColumnID,
					" and CommonTypeId='",
					this.ddlType.SelectedValue,
					"'"
				})).ToString();
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
		private void Show()
		{
			this.modelCommon = this.bllCommon.GetModel(new Guid(this.id));
			this.ddlType.SelectedValue = this.modelCommon.CommonTypeId.ToString();
			this.txtText.Text = this.modelCommon.ItemText;
			this.txtValue.Text = this.modelCommon.ItemValue;
			this.txtOrder.Text = this.modelCommon.OrderId.ToString();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000DB90 File Offset: 0x0000BD90
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			int value = 0;
			if (!int.TryParse(this.txtOrder.Text, out value))
			{
				this.txtOrder.Focus();
				MessageBox.Show(this, "排序：请输入整数！");
				return;
			}
			if (string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				this.ddlType.Focus();
				MessageBox.Show(this, "请选择类别！");
				return;
			}
			if (!string.IsNullOrEmpty(this.id))
			{
				this.modelCommon = this.bllCommon.GetModel(new Guid(this.id));
				if (this.bllCommon.GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId=",
					this.modelCommon.SchoolColumnId,
					" and CommonTypeId='",
					this.ddlType.SelectedValue,
					"'and ItemValue='",
					this.txtValue.Text.Trim(),
					"'and ItemValue!='",
					this.modelCommon.ItemValue,
					"'"
				})) > 0)
				{
					MessageBox.Show(this, "保存失败：该值已存在！");
					return;
				}
				this.modelCommon.CommonTypeId = new Guid(this.ddlType.SelectedValue);
				this.modelCommon.ItemText = this.txtText.Text.Trim();
				this.modelCommon.ItemValue = this.txtValue.Text.Trim();
				this.modelCommon.OrderId = new int?(value);
				this.modelCommon.ModifyUserId = new Guid(base.UserId);
				this.modelCommon.ModifyTime = new DateTime?(DateTime.Now);
				this.bllCommon.Update(this.modelCommon);
			}
			else
			{
				if (this.bllCommon.GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId=",
					base.modelAreaUser.ColumnID,
					" and CommonTypeId='",
					this.ddlType.SelectedValue,
					"'and ItemValue='",
					this.txtValue.Text.Trim(),
					"'"
				})) > 0)
				{
					MessageBox.Show(this, "保存失败：该值已存在！");
					return;
				}
				this.modelCommon.CommonTypeId = new Guid(this.ddlType.SelectedValue);
				this.modelCommon.ItemText = this.txtText.Text;
				this.modelCommon.ItemValue = this.txtValue.Text;
				this.modelCommon.OrderId = new int?(value);
				this.modelCommon.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelCommon.CreatorUserId = new Guid(base.UserId);
				this.modelCommon.CreateTime = new DateTime?(DateTime.Now);
				this.bllCommon.Add(this.modelCommon);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x04000137 RID: 311
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000138 RID: 312
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000139 RID: 313
		private XSDA.BLL.DA_ZD_Common bllCommon = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x0400013A RID: 314
		private XSDA.Model.DA_ZD_Common modelCommon = new XSDA.Model.DA_ZD_Common();

		// Token: 0x0400013B RID: 315
		private string id = string.Empty;

		// Token: 0x0400013C RID: 316
		protected HtmlForm form1;

		// Token: 0x0400013D RID: 317
		protected DropDownList ddlType;

		// Token: 0x0400013E RID: 318
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400013F RID: 319
		protected TextBox txtText;

		// Token: 0x04000140 RID: 320
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000141 RID: 321
		protected TextBox txtValue;

		// Token: 0x04000142 RID: 322
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000143 RID: 323
		protected TextBox txtOrder;

		// Token: 0x04000144 RID: 324
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000145 RID: 325
		protected Button btnSubmit;
	}
}

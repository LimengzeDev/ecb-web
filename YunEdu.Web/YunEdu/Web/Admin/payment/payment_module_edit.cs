using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200008A RID: 138
	public class payment_module_edit : AdminCommonJC
	{
		// Token: 0x06000344 RID: 836 RVA: 0x0003A570 File Offset: 0x00038770
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (base.Request.QueryString["act"] != null && base.Request.QueryString["id"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (!base.IsPostBack && this._id != Guid.Empty)
			{
				this.ShowInfo(this._id);
				return;
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0003A638 File Offset: 0x00038838
		private void ShowInfo(Guid id)
		{
			this.model_payment = this.bll_payment.GetModel(id);
			if (this.model_payment != null)
			{
				this.txtModuleName.Text = this.model_payment.ModuleName;
				this.txtPrice.Text = this.model_payment.Price.ToString();
				this.chkIsFree.Checked = this.model_payment.IsFree;
				this.chkIsTry.Checked = this.model_payment.IsTry;
				this.txtTryDays.Text = this.model_payment.TryDays.ToString();
				this.chkIsEnabled.Checked = this.model_payment.IsEnable;
				this.txtDescription.Text = this.model_payment.Description;
				this.txtTryTimes.Text = this.model_payment.TryTimes.ToString();
				this.hidFilePath.Value = this.model_payment.Img;
				this.paymentImage.Src = this.model_payment.Img;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0003A768 File Offset: 0x00038968
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.model_payment = this.bll_payment.GetModel(this._id);
			}
			this.model_payment.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.model_payment.ColumnPath = base.modelAreaUser.ColumnPath;
			this.model_payment.Description = this.txtDescription.Text.Trim();
			this.model_payment.IsEnable = this.chkIsEnabled.Checked;
			this.model_payment.IsFree = this.chkIsFree.Checked;
			this.model_payment.IsTry = this.chkIsTry.Checked;
			this.model_payment.ModuleName = this.txtModuleName.Text.Trim();
			this.model_payment.Img = this.hidFilePath.Value;
			decimal value;
			if (!string.IsNullOrEmpty(this.txtPrice.Text.Trim()) && decimal.TryParse(this.txtPrice.Text.Trim(), out value))
			{
				this.model_payment.Price = new decimal?(value);
			}
			if (this.chkIsTry.Checked)
			{
				int value2;
				if (!string.IsNullOrEmpty(this.txtTryDays.Text.Trim()) && int.TryParse(this.txtTryDays.Text.Trim(), out value2))
				{
					this.model_payment.TryDays = new int?(value2);
				}
				else
				{
					this.model_payment.TryDays = new int?(0);
				}
				int value3;
				if (!string.IsNullOrEmpty(this.txtTryTimes.Text.Trim()) && int.TryParse(this.txtTryTimes.Text.Trim(), out value3))
				{
					this.model_payment.TryTimes = new int?(value3);
				}
				else
				{
					this.model_payment.TryTimes = new int?(0);
				}
			}
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				string maxModuleCode = this.bll_payment.GetMaxModuleCode();
				int num = int.Parse(maxModuleCode);
				if (num >= 99)
				{
					MessageBox.Show(this, "已到达数量上限！");
					return;
				}
				num++;
				this.model_payment.ModuleCode = string.Format("{0:d2}", num);
				this.model_payment.ParentCode = "0";
				this.bll_payment.Add(this.model_payment);
				MessageBox.Show(this, "添加成功！");
			}
			else
			{
				this.bll_payment.Update(this.model_payment);
				MessageBox.Show(this, "保存成功！");
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>close();</script>");
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0003AA23 File Offset: 0x00038C23
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x040006A8 RID: 1704
		private YunEdu.BLL.Payment_Module bll_payment = new YunEdu.BLL.Payment_Module();

		// Token: 0x040006A9 RID: 1705
		private YunEdu.Model.Payment_Module model_payment = new YunEdu.Model.Payment_Module();

		// Token: 0x040006AA RID: 1706
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040006AB RID: 1707
		private Guid _id;

		// Token: 0x040006AC RID: 1708
		protected HtmlForm form1;

		// Token: 0x040006AD RID: 1709
		protected TextBox txtModuleName;

		// Token: 0x040006AE RID: 1710
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040006AF RID: 1711
		protected TextBox txtPrice;

		// Token: 0x040006B0 RID: 1712
		protected CheckBox chkIsFree;

		// Token: 0x040006B1 RID: 1713
		protected CheckBox chkIsTry;

		// Token: 0x040006B2 RID: 1714
		protected TextBox txtTryDays;

		// Token: 0x040006B3 RID: 1715
		protected TextBox txtTryTimes;

		// Token: 0x040006B4 RID: 1716
		protected CheckBox chkIsEnabled;

		// Token: 0x040006B5 RID: 1717
		protected HtmlImage paymentImage;

		// Token: 0x040006B6 RID: 1718
		protected HiddenField hidFilePath;

		// Token: 0x040006B7 RID: 1719
		protected TextBox txtDescription;

		// Token: 0x040006B8 RID: 1720
		protected Button btnSubmit;

		// Token: 0x040006B9 RID: 1721
		protected HiddenField hidSchoolId;

		// Token: 0x040006BA RID: 1722
		protected HiddenField hidChildSchool;

		// Token: 0x040006BB RID: 1723
		protected HiddenField hid_old_DomainName;
	}
}

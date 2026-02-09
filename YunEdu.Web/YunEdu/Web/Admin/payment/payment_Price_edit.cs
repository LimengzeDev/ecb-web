using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200007C RID: 124
	public class payment_Price_edit : AdminCommonJC
	{
		// Token: 0x06000300 RID: 768 RVA: 0x00036D50 File Offset: 0x00034F50
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				int.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["moduleid"]))
			{
				Guid.TryParse(base.Request.QueryString["moduleid"], out this.moduleId);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00036DE8 File Offset: 0x00034FE8
		private void Bind()
		{
			YunEdu.Model.Payment_Price model = new YunEdu.BLL.Payment_Price().GetModel(this.id);
			if (model != null)
			{
				this.txtName.Text = model.Name;
				this.txtCount.Text = model.MonthCount.ToString();
				this.txtPrice.Text = model.Price.ToString();
				YunEdu.Model.Payment_GroupModule model2 = new YunEdu.BLL.Payment_GroupModule().GetModel(model.ModuleId);
				if (model2 != null)
				{
					this.hidModule.Value = model2.Id.ToString();
					this.txtModuleName.Text = model2.GroupName;
				}
				else
				{
					YunEdu.Model.Payment_Module model3 = new YunEdu.BLL.Payment_Module().GetModel(model.ModuleId);
					if (model3 != null)
					{
						this.hidModule.Value = model3.Id.ToString();
						this.txtModuleName.Text = model3.ModuleName;
					}
				}
				if (model.ModuleId == this.moduleId)
				{
					this.btnSelect.Visible = false;
					return;
				}
			}
			else if (this.moduleId != Guid.Empty)
			{
				this.btnSelect.Visible = false;
				YunEdu.Model.Payment_GroupModule model4 = new YunEdu.BLL.Payment_GroupModule().GetModel(this.moduleId);
				if (model4 != null)
				{
					this.hidModule.Value = model4.Id.ToString();
					this.txtModuleName.Text = model4.GroupName;
					return;
				}
				YunEdu.Model.Payment_Module model5 = new YunEdu.BLL.Payment_Module().GetModel(this.moduleId);
				if (model5 != null)
				{
					this.hidModule.Value = model5.Id.ToString();
					this.txtModuleName.Text = model5.ModuleName;
				}
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00036FBC File Offset: 0x000351BC
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			if (int.Parse(this.txtCount.Text.Trim()) < 1)
			{
				MessageBox.Show(this, "【包月数】必须大于1");
				return;
			}
			if (double.Parse(this.txtPrice.Text.Trim()) < 0.01)
			{
				MessageBox.Show(this, "【价格】必须大于0");
				return;
			}
			YunEdu.Model.Payment_Price payment_Price = new YunEdu.BLL.Payment_Price().GetModel(this.id);
			if (payment_Price == null)
			{
				payment_Price = new YunEdu.Model.Payment_Price();
				payment_Price.Name = this.txtName.Text.Trim();
				payment_Price.ModuleId = new Guid(this.hidModule.Value);
				payment_Price.MonthCount = new int?(int.Parse(this.txtCount.Text.Trim()));
				payment_Price.Price = new decimal?(decimal.Parse(this.txtPrice.Text.Trim()));
				payment_Price.Sortid = new int?(int.Parse(this.txtSort.Text.Trim()));
				payment_Price.Creator = new Guid(base.UserId);
				payment_Price.CreateTime = new DateTime?(DateTime.Now);
				new YunEdu.BLL.Payment_Price().Add(payment_Price);
			}
			else
			{
				payment_Price.Name = this.txtName.Text.Trim();
				payment_Price.ModuleId = new Guid(this.hidModule.Value);
				payment_Price.MonthCount = new int?(int.Parse(this.txtCount.Text.Trim()));
				payment_Price.Price = new decimal?(decimal.Parse(this.txtPrice.Text.Trim()));
				payment_Price.Sortid = new int?(int.Parse(this.txtSort.Text.Trim()));
				new YunEdu.BLL.Payment_Price().Update(payment_Price);
			}
			MessageBox.ResponseScript(this, "alert('保存成功!');Close('refresh');");
		}

		// Token: 0x040005E7 RID: 1511
		private Guid moduleId = Guid.Empty;

		// Token: 0x040005E8 RID: 1512
		private int id;

		// Token: 0x040005E9 RID: 1513
		protected HtmlForm form1;

		// Token: 0x040005EA RID: 1514
		protected TextBox txtName;

		// Token: 0x040005EB RID: 1515
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040005EC RID: 1516
		protected TextBox txtModuleName;

		// Token: 0x040005ED RID: 1517
		protected HtmlInputButton btnSelect;

		// Token: 0x040005EE RID: 1518
		protected CustomValidator CustomValidator1;

		// Token: 0x040005EF RID: 1519
		protected HiddenField hidModule;

		// Token: 0x040005F0 RID: 1520
		protected TextBox txtCount;

		// Token: 0x040005F1 RID: 1521
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040005F2 RID: 1522
		protected RangeValidator RangeValidator1;

		// Token: 0x040005F3 RID: 1523
		protected TextBox txtPrice;

		// Token: 0x040005F4 RID: 1524
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040005F5 RID: 1525
		protected RangeValidator RangeValidator2;

		// Token: 0x040005F6 RID: 1526
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x040005F7 RID: 1527
		protected TextBox txtSort;

		// Token: 0x040005F8 RID: 1528
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040005F9 RID: 1529
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x040005FA RID: 1530
		protected Button btnSubimt;
	}
}

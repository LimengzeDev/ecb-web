using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000085 RID: 133
	public class payment_detai : Page
	{
		// Token: 0x06000323 RID: 803 RVA: 0x00038858 File Offset: 0x00036A58
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.module = new YunEdu.BLL.Payment_Module().GetModel(new Guid(this.id));
				if (this.module != null)
				{
					this.type = "0";
					this.price = this.module.Price.Value;
					this.paymentImg.Src = this.module.Img;
					this.paymentTitle.InnerText = ((this.module.ModuleName.Length > 17) ? (this.module.ModuleName.Substring(0, 17) + "...") : this.module.ModuleName);
					this.paymentTitle.Attributes["title"] = this.module.ModuleName;
					this.paymentContent.InnerText = this.module.Description;
					return;
				}
				this.groupModule = new YunEdu.BLL.Payment_GroupModule().GetModel(new Guid(this.id));
				if (this.groupModule != null)
				{
					this.type = "1";
					this.price = this.groupModule.Price.Value;
					this.paymentImg.Src = this.groupModule.Img;
					this.paymentTitle.InnerText = ((this.groupModule.GroupName.Length > 15) ? (this.groupModule.GroupName.Substring(0, 7) + "...") : this.groupModule.GroupName);
					this.paymentTitle.InnerText = ((this.groupModule.GroupName.Length > 15) ? (this.groupModule.GroupName.Substring(0, 15) + "...") : this.groupModule.GroupName);
					this.paymentTitle.InnerText = ((this.groupModule.GroupName.Length > 17) ? (this.groupModule.GroupName.Substring(0, 17) + "...") : this.groupModule.GroupName);
					this.paymentTitle.Attributes["title"] = this.groupModule.GroupName;
					this.paymentContent.InnerText = this.groupModule.Description;
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00038B08 File Offset: 0x00036D08
		protected void btnPayment_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.id))
			{
				this.module = new YunEdu.BLL.Payment_Module().GetModel(new Guid(this.id));
				if (this.module != null)
				{
					this.price = ((this.module.Price == null) ? 0m : this.module.Price.Value);
					return;
				}
				this.groupModule = new YunEdu.BLL.Payment_GroupModule().GetModel(new Guid(this.id));
				if (this.groupModule == null)
				{
					MessageBox.Show(this, "您购买的商品无效!");
					return;
				}
				this.price = ((this.groupModule.Price == null) ? 0m : this.groupModule.Price.Value);
			}
		}

		// Token: 0x04000656 RID: 1622
		private string id = string.Empty;

		// Token: 0x04000657 RID: 1623
		public int defaultNumber = 1;

		// Token: 0x04000658 RID: 1624
		public decimal price;

		// Token: 0x04000659 RID: 1625
		private string type = "0";

		// Token: 0x0400065A RID: 1626
		private YunEdu.Model.Payment_Module module = new YunEdu.Model.Payment_Module();

		// Token: 0x0400065B RID: 1627
		private YunEdu.Model.Payment_GroupModule groupModule = new YunEdu.Model.Payment_GroupModule();

		// Token: 0x0400065C RID: 1628
		private YunEdu.BLL.Payment_Records bllPayRecord = new YunEdu.BLL.Payment_Records();

		// Token: 0x0400065D RID: 1629
		private YunEdu.Model.Payment_Records modelPayRecord = new YunEdu.Model.Payment_Records();

		// Token: 0x0400065E RID: 1630
		private YunEdu.BLL.SMS_BuyModule bllBuyModule = new YunEdu.BLL.SMS_BuyModule();

		// Token: 0x0400065F RID: 1631
		private YunEdu.Model.SMS_BuyModule modelBuyModule = new YunEdu.Model.SMS_BuyModule();

		// Token: 0x04000660 RID: 1632
		protected HtmlForm form1;

		// Token: 0x04000661 RID: 1633
		protected HtmlImage paymentImg;

		// Token: 0x04000662 RID: 1634
		protected HtmlGenericControl paymentTitle;

		// Token: 0x04000663 RID: 1635
		protected HtmlGenericControl paymentContent;
	}
}

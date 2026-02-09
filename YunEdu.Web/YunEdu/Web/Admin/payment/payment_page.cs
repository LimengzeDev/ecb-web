using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.API.Payment.alipay;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000088 RID: 136
	public class payment_page : Page
	{
		// Token: 0x0600033C RID: 828 RVA: 0x00039DC8 File Offset: 0x00037FC8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._backurl = base.Request.QueryString["backurl"];
			if (!base.User.Identity.IsAuthenticated)
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
				return;
			}
			bool flag = false;
			this._order_no = base.Request.QueryString["orderno"];
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			if (!string.IsNullOrEmpty(this._order_no))
			{
				this.model_order = this.bll_pay_order.GetModel(this._order_no);
				if (this.model_order != null && this.model_order.UserId == new Guid(this._ac.UserId) && this.model_order.Status == 0.ToString())
				{
					flag = true;
					if (!base.IsPostBack)
					{
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
						YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
						YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
						YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
						YunEdu.BLL.Payment_Price payment_Price = new YunEdu.BLL.Payment_Price();
						if (this._ac.RoleLevel.Contains(8.ToString()))
						{
							YunEdu.Model.JC_FamilyInfos modelByUserId = jc_FamilyInfos.GetModelByUserId(this._ac.UserId);
							if (modelByUserId != null)
							{
								YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(modelByUserId.StudentId);
								if (model != null)
								{
									text2 = model.StudentName;
									text3 = (string.IsNullOrEmpty(model.StudentCode) ? "未填写学籍号" : model.StudentCode);
								}
							}
						}
						text = aspnet_Users.GetCName(new Guid(this._ac.UserId));
						YunEdu.Model.Payment_GroupModule model2 = payment_GroupModule.GetModel(this.model_order.ModuleId);
						if (model2 != null && !string.IsNullOrEmpty(model2.GroupName))
						{
							text4 = model2.GroupName;
						}
						else
						{
							YunEdu.Model.Payment_Module model3 = payment_Module.GetModel(this.model_order.ModuleId);
							if (model3 != null && !string.IsNullOrEmpty(model3.ModuleName))
							{
								text4 = model3.ModuleName;
							}
							else
							{
								flag = false;
							}
						}
						YunEdu.Model.Payment_Price model4 = payment_Price.GetModel(this.model_order.PayPriceId);
						if (model4 != null)
						{
							text5 = model4.Name;
						}
						if (this.model_order.Total == 0m)
						{
							flag = false;
						}
						else
						{
							text6 = this.model_order.Total.ToString();
						}
					}
				}
				else if (this.model_order.Status == 1.ToString())
				{
					YunEdu.Model.Payment_Records model5 = this.bll_pay_record.GetModel(this.model_order.OrderNo);
					if (model5 != null && model5.IsCharge)
					{
						base.Response.Redirect("payment_result.aspx?orderno=" + this._order_no);
					}
				}
			}
			if (!flag)
			{
				this.btnPay.Visible = false;
				this.lblTips.Visible = true;
				this.btnBack.Visible = true;
				return;
			}
			this.lblUserCName.Text = text;
			this.lblServiceFor.Text = text2;
			this.lblStudentCode.Text = text3;
			this.lblOrderName.Text = text4;
			this.lblOrderType.Text = text5;
			this.lblPrice.Text = text6;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0003A144 File Offset: 0x00038344
		private void DoAlipay()
		{
			YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
			YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
			if (this.model_order != null)
			{
				string orderNo = this.model_order.OrderNo;
				YunEdu.Model.Payment_GroupModule model = payment_GroupModule.GetModel(this.model_order.ModuleId);
				string value;
				string description;
				if (model != null && !string.IsNullOrEmpty(model.GroupName))
				{
					value = model.GroupName;
					description = model.Description;
				}
				else
				{
					YunEdu.Model.Payment_Module model2 = payment_Module.GetModel(this.model_order.ModuleId);
					if (model2 == null || string.IsNullOrEmpty(model2.ModuleName))
					{
						MessageBox.ResponseScript(this, "ShowMessage('支付失败，你要购买的商品不存在！',0)");
						return;
					}
					value = model2.ModuleName;
					description = model2.Description;
				}
				string value2 = this.model_order.Total.ToString();
				SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
				sortedDictionary.Add("service", AliPayConfig.Service);
				sortedDictionary.Add("partner", AliPayConfig.Partner);
				sortedDictionary.Add("seller_id", AliPayConfig.Seller_id);
				sortedDictionary.Add("_input_charset", AliPayConfig.Input_charset.ToLower());
				sortedDictionary.Add("payment_type", AliPayConfig.Payment_type);
				sortedDictionary.Add("notify_url", "http://" + base.Request.Url.Authority + AliPayConfig.Notify_url);
				sortedDictionary.Add("return_url", "http://" + base.Request.Url.Authority + AliPayConfig.Return_url);
				sortedDictionary.Add("anti_phishing_key", AliPayConfig.Anti_phishing_key);
				sortedDictionary.Add("exter_invoke_ip", AliPayConfig.Exter_invoke_ip);
				sortedDictionary.Add("out_trade_no", orderNo);
				sortedDictionary.Add("subject", value);
				sortedDictionary.Add("total_fee", value2);
				sortedDictionary.Add("body", description);
				HttpCookie httpCookie = base.Request.Cookies["PayBackUrl"];
				if (httpCookie == null)
				{
					httpCookie = new HttpCookie("PayBackUrl");
				}
				httpCookie.Expires = DateTime.Now.AddHours(20.0);
				base.Response.Cookies.Add(httpCookie);
				string s = AliPaySubmit.BuildRequest(sortedDictionary, "post", "确认");
				base.Response.Write(s);
				return;
			}
			MessageBox.ResponseScript(this, "ShowMessage('支付失败，请确认订单是否存在！',0)");
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0003A3A5 File Offset: 0x000385A5
		private void DoWxpay()
		{
			if (this.model_order != null)
			{
				base.Response.Redirect("/Admin/payment/payment_wxpay_page.aspx?orderno=" + this._order_no);
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0003A3CC File Offset: 0x000385CC
		protected void btnPay_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidMethod.Value) && (this.hidMethod.Value == "1" || this.hidMethod.Value == "2"))
			{
				string value;
				if ((value = this.hidMethod.Value) != null)
				{
					if (value == "1")
					{
						this.DoAlipay();
						return;
					}
					if (value == "2")
					{
						this.DoWxpay();
						return;
					}
				}
				this.DoAlipay();
				return;
			}
			MessageBox.ResponseScript(this, "ShowMessage('请选择支付方式！',0)");
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0003A464 File Offset: 0x00038664
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("payment_show.aspx");
		}

		// Token: 0x04000693 RID: 1683
		private string _order_no = string.Empty;

		// Token: 0x04000694 RID: 1684
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000695 RID: 1685
		private YunEdu.BLL.Payment_Orders bll_pay_order = new YunEdu.BLL.Payment_Orders();

		// Token: 0x04000696 RID: 1686
		private YunEdu.BLL.Payment_Records bll_pay_record = new YunEdu.BLL.Payment_Records();

		// Token: 0x04000697 RID: 1687
		private YunEdu.Model.Payment_Orders model_order;

		// Token: 0x04000698 RID: 1688
		private string _backurl = string.Empty;

		// Token: 0x04000699 RID: 1689
		protected HtmlForm form1;

		// Token: 0x0400069A RID: 1690
		protected Panel pnlPay;

		// Token: 0x0400069B RID: 1691
		protected Label lblUserCName;

		// Token: 0x0400069C RID: 1692
		protected Label lblServiceFor;

		// Token: 0x0400069D RID: 1693
		protected Label lblStudentCode;

		// Token: 0x0400069E RID: 1694
		protected Label lblOrderName;

		// Token: 0x0400069F RID: 1695
		protected Label lblOrderType;

		// Token: 0x040006A0 RID: 1696
		protected Label lblPrice;

		// Token: 0x040006A1 RID: 1697
		protected Button btnPay;

		// Token: 0x040006A2 RID: 1698
		protected Button btnBack;

		// Token: 0x040006A3 RID: 1699
		protected Label lblTips;

		// Token: 0x040006A4 RID: 1700
		protected HiddenField hidMethod;
	}
}

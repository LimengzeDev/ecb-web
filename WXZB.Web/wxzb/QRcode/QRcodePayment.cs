using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000010 RID: 16
	public class QRcodePayment : Page
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00006634 File Offset: 0x00004834
		protected void Page_Load(object sender, EventArgs e)
		{
			this.type = base.Request.QueryString["type"];
			if (base.User.Identity.IsAuthenticated)
			{
				this.QRcodePrice = ConfigHelper.GetConfigDecimal("QRcodePrice");
				if (this.QRcodePrice == 0m)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"参数错误,请稍后重试\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
				}
				else
				{
					this.lblUnitPrice.Text = this.QRcodePrice.ToString() + " 元/个";
					this.lblUserCName.Text = new aspnet_Users().GetCName(new Guid(this._ac.UserId));
					if (this.type == "2")
					{
						this.aModuleType.InnerHtml = "未绑定装备";
						this.pnlNum.Visible = true;
						this.lblNum.Visible = false;
					}
					else if (this.type == "1")
					{
						this.aModuleType.InnerHtml = "已绑定装备";
						this.pnlNum.Visible = false;
						this.lblNum.Visible = true;
						this._listDevice = DataCache.Get<List<Guid>>(this._ac.UserId + "_DeviceId");
						if (this._listDevice != null)
						{
							this.txtNum.Text = this._listDevice.Count.ToString();
							this.lblNum.Text = this._listDevice.Count + "个";
							this.lblPrice.Text = (this.QRcodePrice * this._listDevice.Count).ToString("0.00");
						}
					}
					else
					{
						this.pnlNum.Visible = false;
						this.lblNum.Visible = false;
					}
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00006898 File Offset: 0x00004A98
		protected void btnPay_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (!int.TryParse(this.txtNum.Text, out num) && num > 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"输入的二维码个数有误,请核对后付款\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
			}
			else if (this.type == "2")
			{
				this.modelOrders.id = Guid.NewGuid();
				this.modelOrders.ColumnId = this._ac.modelAreaUser.ColumnID;
				this.modelOrders.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.modelOrders.Count = new int?(num);
				this.modelOrders.OrderNo = QRcodePayment.GenerateOutTradeNo();
				this.modelOrders.OrderStatus = 0.ToString();
				this.modelOrders.OrderTime = new DateTime?(DateTime.Now);
				this.modelOrders.Price = new decimal?(this.QRcodePrice);
				this.modelOrders.QrCodeType = "2";
				this.modelOrders.UserId = new Guid(this._ac.UserId);
				this.modelOrders.Total = new decimal?(this.QRcodePrice * num);
				if (this.bllOrders.Add(this.modelOrders))
				{
					WXZB.Model.ZB_Qrcode_Buy_Records zb_Qrcode_Buy_Records = new WXZB.Model.ZB_Qrcode_Buy_Records();
					WXZB.BLL.ZB_Qrcode_Buy_Records zb_Qrcode_Buy_Records2 = new WXZB.BLL.ZB_Qrcode_Buy_Records();
					zb_Qrcode_Buy_Records.ColumnId = this.modelOrders.ColumnId;
					zb_Qrcode_Buy_Records.ColumnPath = this.modelOrders.ColumnPath;
					zb_Qrcode_Buy_Records.OrderNo = this.modelOrders.OrderNo;
					for (int i = 0; i < num; i++)
					{
						zb_Qrcode_Buy_Records.Id = Guid.NewGuid();
						zb_Qrcode_Buy_Records.QRCode = CommonEnum.GetQRCodeNo(8);
						if (!zb_Qrcode_Buy_Records2.Add(zb_Qrcode_Buy_Records))
						{
							zb_Qrcode_Buy_Records2.DeleteByOrder(this.modelOrders.OrderNo);
							this.bllOrders.Delete(this.modelOrders.id);
							MessageBox.ResponseScript(this, "layer.alert(\"网络错误,请重新下单\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
							return;
						}
					}
					base.Response.Redirect("/wxzb/payment/payment_pay.aspx?orderno=" + this.modelOrders.OrderNo);
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.alert(\"网络错误,请重新下单\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
				}
			}
			else if (this.type == "1")
			{
				if (this._listDevice != null && this._listDevice.Count > 0)
				{
					this.modelOrders = new WXZB.Model.ZB_Qrcode_Order();
					this.modelOrders.id = Guid.NewGuid();
					this.modelOrders.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.modelOrders.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.modelOrders.Count = new int?(num);
					this.modelOrders.OrderNo = QRcodePayment.GenerateOutTradeNo();
					this.modelOrders.OrderStatus = 0.ToString();
					this.modelOrders.OrderTime = new DateTime?(DateTime.Now);
					this.modelOrders.Price = new decimal?(this.QRcodePrice);
					this.modelOrders.QrCodeType = "1";
					this.modelOrders.UserId = new Guid(this._ac.UserId);
					this.modelOrders.Total = new decimal?(this.QRcodePrice * num);
					if (this.bllOrders.Add(this.modelOrders))
					{
						WXZB.Model.ZB_Qrcode_Buy_Records zb_Qrcode_Buy_Records3 = new WXZB.Model.ZB_Qrcode_Buy_Records();
						WXZB.BLL.ZB_Qrcode_Buy_Records zb_Qrcode_Buy_Records4 = new WXZB.BLL.ZB_Qrcode_Buy_Records();
						zb_Qrcode_Buy_Records3.ColumnId = this.modelOrders.ColumnId;
						zb_Qrcode_Buy_Records3.ColumnPath = this.modelOrders.ColumnPath;
						zb_Qrcode_Buy_Records3.OrderNo = this.modelOrders.OrderNo;
						try
						{
							foreach (Guid guid in this._listDevice)
							{
								zb_Qrcode_Buy_Records3.Id = Guid.NewGuid();
								zb_Qrcode_Buy_Records3.DeviceId = guid;
								WXZB.Model.ZB_DeviceInfo model = this.bllDeviceInfo.GetModel(guid);
								if (model != null && !string.IsNullOrEmpty(model.QRCodeNo))
								{
									zb_Qrcode_Buy_Records3.QRCode = model.QRCodeNo;
									zb_Qrcode_Buy_Records4.Add(zb_Qrcode_Buy_Records3);
								}
								else if (model != null)
								{
									zb_Qrcode_Buy_Records3.QRCode = CommonEnum.GetQRCodeNo(8);
									if (zb_Qrcode_Buy_Records4.Add(zb_Qrcode_Buy_Records3))
									{
										model.QRCodeNo = zb_Qrcode_Buy_Records3.QRCode;
										new WXZB.BLL.ZB_DeviceInfo().Update(model);
									}
								}
							}
						}
						catch
						{
							this.bllOrders.Delete(this.modelOrders.id);
							zb_Qrcode_Buy_Records4.DeleteByOrder(this.modelOrders.OrderNo);
							MessageBox.ResponseScript(this, "layer.alert(\"网络错误,请重新下单\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
						}
						finally
						{
							HttpRuntime.Cache.Remove(this._ac.UserId + "_DeviceId");
							base.Response.Redirect("/wxzb/payment/payment_pay.aspx?orderno=" + this.modelOrders.OrderNo);
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "layer.alert(\"网络错误,请重新下单\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
					}
				}
				else
				{
					HttpRuntime.Cache.Remove(this._ac.UserId + "_DeviceId");
					MessageBox.ResponseScript(this, "layer.alert(\"下单无效,请重新申请绑定二维码\",{icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']},function(){top.topManager.closePage();});");
				}
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006EC0 File Offset: 0x000050C0
		public static string GenerateOutTradeNo()
		{
			Random random = new Random();
			return string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), random.Next(999));
		}

		// Token: 0x04000062 RID: 98
		private string _order_no = string.Empty;

		// Token: 0x04000063 RID: 99
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000064 RID: 100
		private WXZB.BLL.ZB_Qrcode_Order bllOrders = new WXZB.BLL.ZB_Qrcode_Order();

		// Token: 0x04000065 RID: 101
		private WXZB.Model.ZB_Qrcode_Order modelOrders = new WXZB.Model.ZB_Qrcode_Order();

		// Token: 0x04000066 RID: 102
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000067 RID: 103
		public decimal QRcodePrice = 1m;

		// Token: 0x04000068 RID: 104
		private string type;

		// Token: 0x04000069 RID: 105
		private List<Guid> _listDevice = new List<Guid>();

		// Token: 0x0400006A RID: 106
		private Random rnd = new Random();

		// Token: 0x0400006B RID: 107
		protected HtmlForm form1;

		// Token: 0x0400006C RID: 108
		protected HtmlAnchor aModuleName;

		// Token: 0x0400006D RID: 109
		protected HtmlAnchor aModuleType;

		// Token: 0x0400006E RID: 110
		protected Label lblNum;

		// Token: 0x0400006F RID: 111
		protected Panel pnlNum;

		// Token: 0x04000070 RID: 112
		protected TextBox txtNum;

		// Token: 0x04000071 RID: 113
		protected Label lblUnitPrice;

		// Token: 0x04000072 RID: 114
		protected Label lblUserCName;

		// Token: 0x04000073 RID: 115
		protected Label lblPrice;

		// Token: 0x04000074 RID: 116
		protected Button btnPay;

		// Token: 0x04000075 RID: 117
		protected HiddenField hidMethod;
	}
}

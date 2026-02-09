using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.API.Payment.alipay;
using YunEdu.API.Payment.weixinpay;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace Wechat.Web.m.ajax
{
	// Token: 0x02000045 RID: 69
	public class payment : IHttpHandler
	{
		// Token: 0x060001BD RID: 445 RVA: 0x000271E0 File Offset: 0x000253E0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			if (!string.IsNullOrEmpty(text) && context.User.Identity.IsAuthenticated)
			{
				string text2 = text;
				switch (text2)
				{
				case "GetModuleId":
					this.GetModuleId(context);
					break;
				case "GetModuleInfo":
					this.GetModuleInfo(context);
					break;
				case "Order":
					this.Order(context);
					break;
				case "QueryWxOrder":
					this.QueryWxOrder(context);
					break;
				case "wxpay":
					this.WxPay(context);
					break;
				case "getorderinfo":
					this.GetOrderInfo(context);
					break;
				}
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00027304 File Offset: 0x00025504
		private void GetOrderInfo(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("name", "");
			dictionary.Add("pricetype", "");
			dictionary.Add("title", "");
			dictionary.Add("result", "");
			dictionary.Add("errormsg", "");
			string text = context.Request.QueryString["orderno"];
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.BLL.Payment_Orders payment_Orders = new YunEdu.BLL.Payment_Orders();
				YunEdu.BLL.Payment_Records payment_Records = new YunEdu.BLL.Payment_Records();
				YunEdu.Model.Payment_Orders model = payment_Orders.GetModel(text);
				if (model != null && model.ColumnId.Value == this._ac.modelAreaUser.ColumnID)
				{
					YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
					YunEdu.BLL.Payment_Price payment_Price = new YunEdu.BLL.Payment_Price();
					YunEdu.Model.Payment_GroupModule model2 = payment_GroupModule.GetModel(model.ModuleId);
					if (model2 != null && !string.IsNullOrEmpty(model2.GroupName))
					{
						dictionary["name"] = model2.GroupName;
					}
					YunEdu.Model.Payment_Price model3 = payment_Price.GetModel(model.PayPriceId);
					if (model3 != null)
					{
						dictionary["pricetype"] = model3.Name;
					}
					if (model.Status == 1.ToString())
					{
						YunEdu.Model.Payment_Records model4 = payment_Records.GetModel(model.OrderNo);
						if (model4 != null && model4.IsCharge)
						{
							dictionary["code"] = "0";
							dictionary["title"] = "恭喜您支付成功！";
							dictionary["result"] = "支付成功";
						}
						else
						{
							dictionary["code"] = "4";
							dictionary["title"] = "对不起支付失败！";
							dictionary["result"] = "支付失败";
						}
					}
					else if (model.Status == 0.ToString())
					{
						dictionary["code"] = "2";
						dictionary["title"] = "对不起支付失败！";
						dictionary["result"] = "";
					}
					else if (model.Status == 2.ToString())
					{
						dictionary["code"] = "3";
						dictionary["title"] = "订单已取消！";
						dictionary["result"] = "已取消订单";
					}
					else if (model.Status == 9.ToString())
					{
					}
				}
				else
				{
					dictionary["code"] = "1";
					dictionary["errormsg"] = "无效的订单！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["errormsg"] = "无效的订单！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0002765C File Offset: 0x0002585C
		private void GetModuleId(HttpContext context)
		{
			DataSet list = new YunEdu.BLL.Payment_GroupModule().GetList(1, string.Format("IsEnable=1 and StartTime<='{0}' and EndTime>='{0}' and ColumnId=" + this._ac.modelAreaUser.ColumnID, DateTime.Now), "Sortid");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				context.Response.Write(list.Tables[0].Rows[0]["Id"].ToString());
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00027714 File Offset: 0x00025914
		private void GetModuleInfo(HttpContext context)
		{
			Guid id;
			if (!string.IsNullOrEmpty(context.Request.QueryString["id"]) && Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				YunEdu.Model.Payment_GroupModule model = new YunEdu.BLL.Payment_GroupModule().GetModel(id);
				if (model != null)
				{
					dictionary.Add("ModuleName", model.GroupName);
					YunEdu.BLL.Payment_Price payment_Price = new YunEdu.BLL.Payment_Price();
					List<payment.Price> list = new List<payment.Price>();
					DataSet list2 = payment_Price.GetList("ModuleId='" + model.Id.ToString() + "' order by sortid");
					if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							payment.Price price = new payment.Price();
							price.Id = dataRow["id"].ToString();
							price.Name = dataRow["name"].ToString();
							if (int.Parse(dataRow["MonthCount"].ToString()) <= 1)
							{
								price.Total = decimal.Parse(dataRow["price"].ToString()) + "元/月";
							}
							else
							{
								price.Total = decimal.Parse(dataRow["price"].ToString()) + "元";
								price.UnitPrice = (decimal.Parse(dataRow["price"].ToString()) / int.Parse(dataRow["MonthCount"].ToString())).ToString("0.00") + "(元/月)";
							}
							list.Add(price);
						}
					}
					dictionary.Add("Types", list);
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000279D0 File Offset: 0x00025BD0
		private void QueryWxOrder(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			string text = context.Request.QueryString["orderno"];
			string text2 = context.Request.QueryString["out_trade_no"];
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
			{
				WxPayData wxPayData = new WxPayData();
				wxPayData.SetValue("out_trade_no", text2);
				WxPayData wxPayData2 = WxPayApi.OrderQuery(wxPayData, 6);
				if (wxPayData2.GetValue("return_code").ToString() == "SUCCESS" && wxPayData2.GetValue("result_code").ToString() == "SUCCESS")
				{
					YunEdu.BLL.Payment_Orders payment_Orders = new YunEdu.BLL.Payment_Orders();
					string payaccount = string.Empty;
					if (wxPayData2.IsSet("openid"))
					{
						payaccount = wxPayData2.GetValue("openid").ToString();
					}
					string text3 = wxPayData2.GetValue("trade_state").ToString();
					if (text3 == "SUCCESS")
					{
						dictionary["code"] = "success";
						dictionary["msg"] = "/m/payment/m_payment_result.html?orderno=" + text;
						payment_Orders.ProcessOrder(text, 2.ToString(), payaccount, text2, text3, true);
					}
				}
				else
				{
					dictionary["code"] = "fail";
					dictionary["msg"] = "查询订单失败！";
				}
			}
			else
			{
				dictionary["code"] = "fail";
				dictionary["msg"] = "查询订单失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00027BB8 File Offset: 0x00025DB8
		private void Order(HttpContext context)
		{
			int id = 0;
			string text = context.Request.QueryString["paytype"];
			Guid id2;
			if (!string.IsNullOrEmpty(context.Request.QueryString["id"]) && Guid.TryParse(context.Request.QueryString["id"], out id2) && !string.IsNullOrEmpty(context.Request.QueryString["priceId"]) && int.TryParse(context.Request.QueryString["priceId"], out id) && !string.IsNullOrEmpty(text))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("code", "");
				dictionary.Add("orderno", "");
				dictionary.Add("msg", "");
				YunEdu.Model.Payment_GroupModule model = new YunEdu.BLL.Payment_GroupModule().GetModel(id2);
				YunEdu.Model.Payment_Price model2 = new YunEdu.BLL.Payment_Price().GetModel(id);
				if (model != null)
				{
					if (model2 != null)
					{
						YunEdu.Model.Payment_Orders payment_Orders = new YunEdu.Model.Payment_Orders();
						payment_Orders.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
						payment_Orders.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						payment_Orders.ModuleId = model.Id;
						payment_Orders.OrderTime = DateTime.Now;
						payment_Orders.UserId = new Guid(this._ac.UserId);
						payment_Orders.Count = new int?(model2.MonthCount.Value);
						payment_Orders.Price = model2.Price.Value / model2.MonthCount.Value;
						payment_Orders.Total = model2.Price.Value;
						payment_Orders.PayPriceId = model2.Id;
						payment_Orders.Status = 0.ToString();
						payment_Orders.OrderNo = WxPayApi.GenerateOutTradeNo();
						if (new YunEdu.BLL.Payment_Orders().Add(payment_Orders))
						{
							dictionary["code"] = "0";
							dictionary["orderno"] = payment_Orders.OrderNo;
							if (text == 1.ToString())
							{
								try
								{
									YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
									YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
									string orderNo = payment_Orders.OrderNo;
									string groupName = model.GroupName;
									string description = model.Description;
									string value = payment_Orders.Total.ToString();
									string value2 = AliPaySubmit.BuildRequestForWeiXin(new SortedDictionary<string, string>
									{
										{
											"service",
											AliPayConfig.Service
										},
										{
											"partner",
											AliPayConfig.Partner
										},
										{
											"seller_id",
											AliPayConfig.Seller_id
										},
										{
											"_input_charset",
											AliPayConfig.Input_charset.ToLower()
										},
										{
											"payment_type",
											AliPayConfig.Payment_type
										},
										{
											"notify_url",
											"http://" + context.Request.Url.Authority + AliPayConfig.Notify_url
										},
										{
											"return_url",
											"http://" + context.Request.Url.Authority + "/m/payment/m_payment_alipay_return.aspx"
										},
										{
											"anti_phishing_key",
											AliPayConfig.Anti_phishing_key
										},
										{
											"exter_invoke_ip",
											AliPayConfig.Exter_invoke_ip
										},
										{
											"out_trade_no",
											orderNo
										},
										{
											"subject",
											groupName
										},
										{
											"total_fee",
											value
										},
										{
											"body",
											description
										}
									}, "post", "确认");
									dictionary.Add("alpay", value2);
								}
								catch (Exception)
								{
									dictionary["code"] = "3";
									dictionary["msg"] = "创建支付宝支付失败！";
								}
							}
							else if (text == 2.ToString())
							{
							}
						}
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "商品价格不正确！";
					}
				}
				else
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "未找到要购买的商品！";
				}
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00028078 File Offset: 0x00026278
		private void WxPay(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("errromsg", "");
			dictionary.Add("url", "");
			string text = context.Request.QueryString["orderno"];
			bool flag = false;
			string description = "";
			int totalfee = 0;
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.BLL.Payment_Orders payment_Orders = new YunEdu.BLL.Payment_Orders();
				YunEdu.BLL.Payment_Records payment_Records = new YunEdu.BLL.Payment_Records();
				YunEdu.Model.Payment_Orders model = payment_Orders.GetModel(text);
				if (model != null && model.UserId == new Guid(this._ac.UserId) && model.Status == 0.ToString())
				{
					flag = true;
					YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
					YunEdu.BLL.Payment_Price payment_Price = new YunEdu.BLL.Payment_Price();
					YunEdu.Model.Payment_GroupModule model2 = payment_GroupModule.GetModel(model.ModuleId);
					if (model2 != null && !string.IsNullOrEmpty(model2.GroupName))
					{
						description = model2.GroupName;
					}
					else
					{
						flag = false;
					}
					if (model.Total == 0m)
					{
						flag = false;
					}
					else
					{
						totalfee = Convert.ToInt32(model.Total * 100m);
					}
				}
				else if (model.Status == 1.ToString())
				{
					YunEdu.Model.Payment_Records model3 = payment_Records.GetModel(model.OrderNo);
					if (model3 != null && model3.IsCharge)
					{
						dictionary["code"] = "1";
						dictionary["errromsg"] = "当前订单已完成支付";
						dictionary["url"] = "/m/payment/m_payment_result.html?orderno=" + text;
					}
				}
				if (flag)
				{
					try
					{
						WxNativePay wxNativePay = new WxNativePay();
						string text2 = WxPayApi.GenerateOutTradeNo();
						string payUrl = wxNativePay.GetPayUrl(text, text2, description, "", totalfee);
						if (payUrl == "OUT_TRADE_NO_USED")
						{
							dictionary["code"] = "3";
							dictionary["errromsg"] = "订单无效！";
							dictionary["url"] = "/m/m_module_desription.html";
						}
						else
						{
							dictionary["code"] = "0";
							dictionary.Add("out_trade_no", text2);
							dictionary["url"] = "/Admin/payment/MakeQRCode.aspx?data=" + HttpUtility.UrlEncode(payUrl);
						}
					}
					catch (Exception)
					{
						dictionary["code"] = "4";
						dictionary["errromsg"] = "创建微信支付失败，请尝试刷新页面！";
					}
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["errromsg"] = "订单无效！";
					dictionary["url"] = "/m/m_module_desription.html";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000283A8 File Offset: 0x000265A8
		private string MakeSign(string str)
		{
			MD5 md = MD5.Create();
			byte[] array = md.ComputeHash(Encoding.UTF8.GetBytes(str));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString().ToUpper();
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00028420 File Offset: 0x00026620
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000124 RID: 292
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x02000046 RID: 70
		private class Price
		{
			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x00028448 File Offset: 0x00026648
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x0002845F File Offset: 0x0002665F
			public string Id { get; set; }

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x00028468 File Offset: 0x00026668
			// (set) Token: 0x060001CA RID: 458 RVA: 0x0002847F File Offset: 0x0002667F
			public string Name { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x060001CB RID: 459 RVA: 0x00028488 File Offset: 0x00026688
			// (set) Token: 0x060001CC RID: 460 RVA: 0x0002849F File Offset: 0x0002669F
			public string Total { get; set; }

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060001CD RID: 461 RVA: 0x000284A8 File Offset: 0x000266A8
			// (set) Token: 0x060001CE RID: 462 RVA: 0x000284BF File Offset: 0x000266BF
			public string UnitPrice { get; set; }
		}
	}
}

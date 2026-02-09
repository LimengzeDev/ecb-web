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

namespace YunEdu.Web.m.ajax
{
	// Token: 0x0200021A RID: 538
	public class payment : IHttpHandler
	{
		// Token: 0x06000FC9 RID: 4041 RVA: 0x0014C340 File Offset: 0x0014A540
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string key;
			if (!string.IsNullOrEmpty(text) && context.User.Identity.IsAuthenticated && (key = text) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000fbd-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000fbd-1 = new Dictionary<string, int>(6)
					{
						{
							"GetModuleId",
							0
						},
						{
							"GetModuleInfo",
							1
						},
						{
							"Order",
							2
						},
						{
							"QueryWxOrder",
							3
						},
						{
							"wxpay",
							4
						},
						{
							"getorderinfo",
							5
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000fbd-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.GetModuleId(context);
						return;
					case 1:
						this.GetModuleInfo(context);
						return;
					case 2:
						this.Order(context);
						return;
					case 3:
						this.QueryWxOrder(context);
						return;
					case 4:
						this.WxPay(context);
						return;
					case 5:
						this.GetOrderInfo(context);
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0014C448 File Offset: 0x0014A648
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

		// Token: 0x06000FCB RID: 4043 RVA: 0x0014C72C File Offset: 0x0014A92C
		private void GetModuleId(HttpContext context)
		{
			DataSet list = new YunEdu.BLL.Payment_GroupModule().GetList(1, string.Format("IsEnable=1 and StartTime<='{0}' and EndTime>='{0}' and ColumnId=" + this._ac.modelAreaUser.ColumnID, DateTime.Now), "Sortid");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				context.Response.Write(list.Tables[0].Rows[0]["Id"].ToString());
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0014C7D4 File Offset: 0x0014A9D4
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

		// Token: 0x06000FCD RID: 4045 RVA: 0x0014CA50 File Offset: 0x0014AC50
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

		// Token: 0x06000FCE RID: 4046 RVA: 0x0014CC08 File Offset: 0x0014AE08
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
									new YunEdu.BLL.Payment_Module();
									new YunEdu.BLL.Payment_GroupModule();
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
									goto IL_428;
								}
								catch (Exception)
								{
									dictionary["code"] = "3";
									dictionary["msg"] = "创建支付宝支付失败！";
									goto IL_428;
								}
							}
							if (text == 2.ToString())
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
				IL_428:
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0014D06C File Offset: 0x0014B26C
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
					new YunEdu.BLL.Payment_Price();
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
						goto IL_28F;
					}
					catch (Exception)
					{
						dictionary["code"] = "4";
						dictionary["errromsg"] = "创建微信支付失败，请尝试刷新页面！";
						goto IL_28F;
					}
				}
				dictionary["code"] = "2";
				dictionary["errromsg"] = "订单无效！";
				dictionary["url"] = "/m/m_module_desription.html";
			}
			IL_28F:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0014D32C File Offset: 0x0014B52C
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0014D391 File Offset: 0x0014B591
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001FBC RID: 8124
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0200021B RID: 539
		private class Price
		{
			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0014D3A7 File Offset: 0x0014B5A7
			// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x0014D3AF File Offset: 0x0014B5AF
			public string Id { get; set; }

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0014D3B8 File Offset: 0x0014B5B8
			// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0014D3C0 File Offset: 0x0014B5C0
			public string Name { get; set; }

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0014D3C9 File Offset: 0x0014B5C9
			// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0014D3D1 File Offset: 0x0014B5D1
			public string Total { get; set; }

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0014D3DA File Offset: 0x0014B5DA
			// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0014D3E2 File Offset: 0x0014B5E2
			public string UnitPrice { get; set; }
		}
	}
}

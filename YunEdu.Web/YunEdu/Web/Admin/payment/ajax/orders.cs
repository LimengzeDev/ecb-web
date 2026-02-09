using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment.ajax
{
	// Token: 0x02000072 RID: 114
	public class orders : IHttpHandler
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x00034980 File Offset: 0x00032B80
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (!(a == "cancel"))
				{
					return;
				}
				this.CancelOrder(context);
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000349C8 File Offset: 0x00032BC8
		private void CancelOrder(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["orderno"];
				if (!string.IsNullOrEmpty(text))
				{
					YunEdu.BLL.Payment_Orders payment_Orders = new YunEdu.BLL.Payment_Orders();
					YunEdu.Model.Payment_Orders model = payment_Orders.GetModel(text);
					if (model != null)
					{
						model.Status = 2.ToString();
						if (payment_Orders.Update(model))
						{
							dictionary["code"] = "success";
						}
					}
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				dictionary["code"] = "overtime";
				dictionary["msg"] = "/login.aspx?ReturnUrl=/Admin/payment/payment_my_orders.aspx";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00034AB2 File Offset: 0x00032CB2
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

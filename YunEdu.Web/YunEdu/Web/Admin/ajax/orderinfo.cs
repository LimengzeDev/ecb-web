using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200003A RID: 58
	public class orderinfo : IHttpHandler
	{
		// Token: 0x0600013E RID: 318 RVA: 0x00012B08 File Offset: 0x00010D08
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string a;
			if ((a = text) != null)
			{
				if (!(a == "getorderinfo"))
				{
					return;
				}
				this.GetOrderInfo(context);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00012B48 File Offset: 0x00010D48
		private void GetOrderInfo(HttpContext context)
		{
			string text = context.Request.QueryString["orderno"];
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.Payment_Orders model = new YunEdu.BLL.Payment_Orders().GetModel(text);
				if (model != null)
				{
					YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
					YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("orderno", model.OrderNo);
					dictionary.Add("tradeno", model.Out_trade_no);
					dictionary.Add("cname", new YunEdu.BLL.aspnet_Users().GetCName(model.UserId));
					dictionary.Add("ordertime", model.OrderTime.ToString("yyyy/MM/dd HH:mm:ss"));
					dictionary.Add("module", "");
					YunEdu.Model.Payment_GroupModule model2 = payment_GroupModule.GetModel(model.ModuleId);
					if (model2 != null)
					{
						dictionary["module"] = model2.GroupName;
					}
					else
					{
						YunEdu.Model.Payment_Module model3 = payment_Module.GetModel(model.ModuleId);
						if (model3 != null)
						{
							dictionary["module"] = model3.ModuleName;
						}
					}
					dictionary.Add("count", model.Count.ToString());
					dictionary.Add("price", model.Price.ToString());
					dictionary.Add("amount", model.Total.ToString());
					dictionary.Add("status", EnumDescription.GetFieldText(Enum.Parse(typeof(CodeTable.OrdersStatus), model.Status)));
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00012CE7 File Offset: 0x00010EE7
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

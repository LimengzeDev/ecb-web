using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200002D RID: 45
	public class A_system_usage : IHttpHandler
	{
		// Token: 0x060000FD RID: 253 RVA: 0x0000E2DC File Offset: 0x0000C4DC
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["Action"]) != null)
			{
				if (a == "GetSystemUsage")
				{
					this.GetSystemUsage(context);
					return;
				}
				if (!(a == "GetModuleUsage"))
				{
					return;
				}
				this.GetModuleUsage(context);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000E32C File Offset: 0x0000C52C
		private void GetSystemUsage(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			List<string> list = new List<string>();
			dictionary.Add("xAxis", list);
			string columnPath = context.Request.QueryString["columnPath"];
			string text = context.Request.QueryString["isSelf"];
			string beginDate = context.Request.QueryString["beginDate"];
			string endDate = context.Request.QueryString["endDate"];
			aspnet_AccessRecords aspnet_AccessRecords = new aspnet_AccessRecords();
			DataSet systemUsage = aspnet_AccessRecords.GetSystemUsage(columnPath, text.Equals("true"), beginDate, endDate);
			if (systemUsage != null)
			{
				foreach (object obj in systemUsage.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["name"].ToString());
				}
			}
			dictionary.Add("seriesData", systemUsage.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000E468 File Offset: 0x0000C668
		private void GetModuleUsage(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			List<string> list = new List<string>();
			dictionary.Add("xAxis", list);
			string columnPath = context.Request.QueryString["columnPath"];
			string text = context.Request.QueryString["isSelf"];
			string beginDate = context.Request.QueryString["beginDate"];
			string endDate = context.Request.QueryString["endDate"];
			string g = context.Request.QueryString["AppId"];
			aspnet_AccessRecords aspnet_AccessRecords = new aspnet_AccessRecords();
			DataSet moduleUsage = aspnet_AccessRecords.GetModuleUsage(new Guid(g), columnPath, text.Equals("true"), beginDate, endDate);
			if (moduleUsage != null)
			{
				foreach (object obj in moduleUsage.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["name"].ToString());
				}
			}
			dictionary.Add("seriesData", moduleUsage.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

using System;
using System.Data;
using System.Web;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200002A RID: 42
	public class feedback_manager : IHttpHandler
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x00025658 File Offset: 0x00023858
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "getList")
				{
					this.GetFeedBackList(context);
				}
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0002569C File Offset: 0x0002389C
		private void GetFeedBackList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["page"];
			string text3 = DataSecurity.FilteSQLStr(context.Request.QueryString["keyword"]);
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out num);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageIndex);
			}
			string showField = "a.*,b.CName";
			string text4 = "xy_Feedback a left join aspnet_Membership b on a.CreatUser=b.UserId";
			string text5 = " b.UserId is not null";
			if (!string.IsNullOrEmpty(text3))
			{
				text5 = text5 + " and b.CName like '%" + text3 + "%'";
			}
			string orderField = "a.CreatTime desc";
			int count = GetRecordByPageOrder.GetCount(text4, text5, null);
			int pageCount = (int)Math.Ceiling((double)count / (double)num);
			DataTable dataTable = GetRecordByPageOrder.GetList(text4, num, pageIndex, showField, text5, orderField, null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.data = dataTable;
				actionResult.pageCount = pageCount;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0002584C File Offset: 0x00023A4C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

using System;
using System.Web;
using WPSL.BLL;
using WPSL.Model;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x0200000D RID: 13
	public class wpsl_flows : IHttpHandler
	{
		// Token: 0x06000074 RID: 116 RVA: 0x0000D860 File Offset: 0x0000BA60
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request.QueryString["Method"]))
			{
				string text = context.Request.QueryString["Method"];
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "FlowlistDel")
					{
						this.FlowlistDel(context);
					}
				}
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000D8D4 File Offset: 0x0000BAD4
		private void FlowlistDel(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["flowlistId"], out empty);
			WPSL.Model.wpsl_flow_detail model = new WPSL.BLL.wpsl_flow_detail().GetModel(empty);
			if (model != null)
			{
				new WPSL.BLL.wpsl_flow_detail().Delete(model.Id);
				new WPSL.BLL.wpsl_flow_checker().Delete(model.FlowId, model.FlowCode);
			}
			context.Response.Write("1");
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000D954 File Offset: 0x0000BB54
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

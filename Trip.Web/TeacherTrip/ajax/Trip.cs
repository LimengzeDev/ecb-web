using System;
using System.Web;
using Trip.BLL;
using Trip.Model;

namespace Trip.Web.TeacherTrip.ajax
{
	// Token: 0x02000007 RID: 7
	public class Trip : IHttpHandler
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00004BBC File Offset: 0x00002DBC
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

		// Token: 0x0600001A RID: 26 RVA: 0x00004C30 File Offset: 0x00002E30
		private void FlowlistDel(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["flowlistId"], out empty);
			Trip.Model.Trip_Flow_list model = new Trip.BLL.Trip_Flow_list().GetModel(empty);
			if (model != null)
			{
				new Trip.BLL.Trip_Flow_list().Delete(model.Id);
				new Trip.BLL.Trip_check_user().Delete(model.FlowGroupId, model.FlowCode);
			}
			context.Response.Write("1");
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00004CB0 File Offset: 0x00002EB0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

using System;
using System.Web;
using Leave.BLL;
using Leave.Model;

namespace Leave.Web.TeacherLeave.ajax
{
	// Token: 0x02000007 RID: 7
	public class leave : IHttpHandler
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00004FB0 File Offset: 0x000031B0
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

		// Token: 0x0600001B RID: 27 RVA: 0x00005024 File Offset: 0x00003224
		private void FlowlistDel(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["flowlistId"], out empty);
			Leave.Model.Leave_Flow_list model = new Leave.BLL.Leave_Flow_list().GetModel(empty);
			if (model != null)
			{
				new Leave.BLL.Leave_Flow_list().Delete(model.Id);
				new Leave.BLL.Leave_check_user().Delete(model.FlowGroupId, model.FlowCode);
			}
			context.Response.Write("1");
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000050A4 File Offset: 0x000032A4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

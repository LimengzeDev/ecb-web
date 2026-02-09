using System;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000029 RID: 41
	public class application_manage : IHttpHandler
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x0000C700 File Offset: 0x0000A900
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated && this._ac.RoleLevel.Contains(1.ToString()))
			{
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetAppList")
					{
						this.GetAppList(context);
						return;
					}
					if (a == "MoveTo")
					{
						this.MoveTo(context);
						return;
					}
					if (!(a == "GetAllAppList"))
					{
						return;
					}
					this.GetAllAppList(context);
				}
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000C794 File Offset: 0x0000A994
		private void GetAppList(HttpContext context)
		{
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			DataSet treeList = aspnet_Applications.GetTreeList("IsEnable=1 AND IsSystem=0");
			context.Response.Write(JsonConvert.SerializeObject(treeList));
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000C7C4 File Offset: 0x0000A9C4
		private void GetAllAppList(HttpContext context)
		{
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			DataSet treeList = aspnet_Applications.GetTreeList("IsEnable=1");
			context.Response.Write(JsonConvert.SerializeObject(treeList));
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		private void MoveTo(HttpContext context)
		{
			Guid applicationId = new Guid(context.Request.Form["appId"]);
			Guid guid = new Guid(context.Request.Form["targetId"]);
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			YunEdu.Model.aspnet_Applications model = aspnet_Applications.GetModel(applicationId);
			if (guid != Guid.Empty)
			{
				YunEdu.Model.aspnet_Applications model2 = aspnet_Applications.GetModel(guid);
				model.ParentId = model2.ApplicationId;
				model.Depth = model2.Depth + 1;
			}
			else
			{
				model.ParentId = Guid.Empty;
				model.Depth = 1;
			}
			aspnet_Applications.Update(model);
			context.Response.Write("success");
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000C8A5 File Offset: 0x0000AAA5
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000258 RID: 600
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}

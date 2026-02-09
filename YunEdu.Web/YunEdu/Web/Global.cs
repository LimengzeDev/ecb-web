using System;
using System.ComponentModel;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace YunEdu.Web
{
	// Token: 0x020001F5 RID: 501
	public class Global : HttpApplication
	{
		// Token: 0x06000EAA RID: 3754 RVA: 0x00136DB1 File Offset: 0x00134FB1
		public Global()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00136EDC File Offset: 0x001350DC
		protected void Application_Start(object sender, EventArgs e)
		{
			RouteTable.Routes.MapHttpRoute("DataSyncApi", "sync/{controller}/{action}/{id}", new
			{
				action = RouteParameter.Optional,
				id = RouteParameter.Optional
			});
			RouteTable.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}/{id}", new
			{
				action = RouteParameter.Optional,
				id = RouteParameter.Optional
			});
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00136F31 File Offset: 0x00135131
		protected void Session_Start(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00136F33 File Offset: 0x00135133
		protected void Application_BeginRequest(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00136F35 File Offset: 0x00135135
		protected void Application_EndRequest(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00136F37 File Offset: 0x00135137
		protected void Application_AuthenticateRequest(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00136F39 File Offset: 0x00135139
		protected void Application_Error(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00136F3B File Offset: 0x0013513B
		protected void Session_End(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00136F3D File Offset: 0x0013513D
		protected void Application_End(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00136F3F File Offset: 0x0013513F
		private void InitializeComponent()
		{
			this.components = new Container();
		}

		// Token: 0x04001F14 RID: 7956
		private IContainer components;
	}
}

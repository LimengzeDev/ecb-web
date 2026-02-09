using System;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace OA.Web.oa.Handler
{
	// Token: 0x020000F8 RID: 248
	public class logout : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x060005CD RID: 1485 RVA: 0x00073594 File Offset: 0x00071794
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			if (context.User.Identity.IsAuthenticated)
			{
				Membership.GetUser(context.User.Identity.Name).ProviderUserKey.ToString();
			}
			FormsAuthentication.SignOut();
			context.Session.Clear();
			int count = context.Request.Cookies.Count;
			for (int i = 0; i < count; i++)
			{
				string name = context.Request.Cookies[i].Name;
				HttpCookie httpCookie = new HttpCookie(name);
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
				context.Response.Cookies.Add(httpCookie);
			}
			string str = context.Request["callbackparam"];
			context.Response.Write(str + "([ { result:\"success\"}])");
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00073685 File Offset: 0x00071885
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

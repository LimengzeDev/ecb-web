using System;
using System.Web;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000E5 RID: 229
	public class ChangePassword : IHttpHandler
	{
		// Token: 0x0600063C RID: 1596 RVA: 0x00088E00 File Offset: 0x00087000
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Write("Hello World");
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00088E22 File Offset: 0x00087022
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

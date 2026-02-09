using System;
using System.Web;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000002 RID: 2
	public class ChangePassword : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Write("Hello World");
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002078 File Offset: 0x00000278
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}

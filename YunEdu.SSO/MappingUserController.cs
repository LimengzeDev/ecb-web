using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000009 RID: 9
	public class MappingUserController : ApiController
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002420 File Offset: 0x00000620
		public string GetHomePage([FromUri] Mapping v)
		{
			return LoginApp.MappingUser(v.appKey, v.appSecret, v.token, v.UserId, v.UserName);
		}
	}
}

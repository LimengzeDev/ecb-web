using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000008 RID: 8
	public class ValidateMappingController : ApiController
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000023C0 File Offset: 0x000005C0
		public string GetHomePage([FromUri] ValidateModel v)
		{
			return LoginApp.ValidateToken(v.appKey, v.appSecret, v.token);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023EC File Offset: 0x000005EC
		[HttpPost]
		public string ValidateToken(ValidateModel v)
		{
			return LoginApp.ValidateToken(v.appKey, v.appSecret, v.token);
		}
	}
}

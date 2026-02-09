using System;
using System.Configuration;
using System.Net;
using System.Text;
using YunEdu.SSO;

namespace YunEdu.Web.webservice
{
	// Token: 0x0200030C RID: 780
	public class AuthService : IAuthService
	{
		// Token: 0x06001618 RID: 5656 RVA: 0x0015DB74 File Offset: 0x0015BD74
		public bool SignOut()
		{
			WebClient webClient = new WebClient();
			string address = ConfigurationManager.AppSettings["SiteUrl"] + "SignOut.aspx";
			byte[] bytes = webClient.DownloadData(address);
			Encoding.UTF8.GetString(bytes);
			return true;
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0015DBB6 File Offset: 0x0015BDB6
		public AuthResult ValidateToken(string appKey, string token)
		{
			return LoginApp.GetUserByToken(appKey, "", token);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x0015DBC4 File Offset: 0x0015BDC4
		public bool RefreshTokenTime(string appKey, string token)
		{
			return LoginApp.RefreshTokenTime(token);
		}
	}
}

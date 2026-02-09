using System;
using System.Web;

namespace YunEdu.SSO
{
	// Token: 0x0200002E RID: 46
	public class IPHelper
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00003600 File Offset: 0x00001800
		public string GetLocalIPAddress(HttpContext hc)
		{
			string result;
			try
			{
				string userHostAddress = hc.Request.UserHostAddress;
				result = userHostAddress;
			}
			catch (Exception)
			{
				result = hc.Request.UserHostAddress;
			}
			return result;
		}
	}
}

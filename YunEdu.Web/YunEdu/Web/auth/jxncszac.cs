using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Security;
using System.Web.UI;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.auth
{
	// Token: 0x020000E3 RID: 227
	public class jxncszac : Page
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x000882C3 File Offset: 0x000864C3
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.Form["action"] == "check")
			{
				this.AuthUser();
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000882EC File Offset: 0x000864EC
		protected void AuthUser()
		{
			string text = base.Request.Form["UserName"].Trim();
			string password = base.Request.Form["Pwd"].Trim();
			string s = string.Format("{{\"code\":\"1\",\"msg\":\"{0}\"}}", "OK！");
			try
			{
				if (Membership.ValidateUser(text, password))
				{
					MembershipUser user = Membership.GetUser(text);
					string g = user.ProviderUserKey.ToString();
					Guid userId = new Guid(g);
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(userId);
					string password2 = model.Password;
					string s2 = string.Format("\r\n                        <aruba command=\"user_authenticate\">\r\n                            <ipaddr>{2}</ipaddr>\r\n                            <macaddr></macaddr>\r\n                            <name>{0}</name>\r\n                            <password>{1}</password>\r\n                            <key>aruba123</key>\r\n                            <authentication></authentication> \r\n                            <version>1.0</version>\r\n                        </aruba>", text, password2, base.Request.UserHostAddress);
					string requestUriString = "https://59.55.140.151/auth/command.xml";
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
					httpWebRequest.Method = "POST";
					ASCIIEncoding asciiencoding = new ASCIIEncoding();
					byte[] bytes = asciiencoding.GetBytes(s2);
					httpWebRequest.ContentType = "text/xml";
					httpWebRequest.ContentLength = (long)bytes.Length;
					Stream requestStream = httpWebRequest.GetRequestStream();
					requestStream.Write(bytes, 0, bytes.Length);
					requestStream.Close();
				}
				else
				{
					s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "用户名或密码错误！");
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", ex.Message);
			}
			finally
			{
				base.Response.Write(s);
				base.Response.End();
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0008846C File Offset: 0x0008666C
		private void PostData(string postStr)
		{
			string requestUriString = "https://59.55.140.151/auth/command.xml";
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.Method = "POST";
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			byte[] bytes = asciiencoding.GetBytes(postStr);
			httpWebRequest.ContentType = "text/xml";
			httpWebRequest.ContentLength = (long)bytes.Length;
			Stream requestStream = httpWebRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
		}
	}
}

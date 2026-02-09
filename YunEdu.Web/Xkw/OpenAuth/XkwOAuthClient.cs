using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web.Script.Serialization;

namespace Xkw.OpenAuth
{
	// Token: 0x0200023D RID: 573
	public class XkwOAuthClient : OpenAuthClient
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x00152D59 File Offset: 0x00150F59
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x00152D61 File Offset: 0x00150F61
		public string AUTH_HOST { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x00152D6A File Offset: 0x00150F6A
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x00152D72 File Offset: 0x00150F72
		public string AUTH_URL { get; set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x00152D7B File Offset: 0x00150F7B
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x00152D83 File Offset: 0x00150F83
		public string TOKEN_URL { get; set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x00152D8C File Offset: 0x00150F8C
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x00152D94 File Offset: 0x00150F94
		public string PROFILE_URL { get; set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x00152D9D File Offset: 0x00150F9D
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x00152DA5 File Offset: 0x00150FA5
		public string SERVICE_URL { get; set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x00152DAE File Offset: 0x00150FAE
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x00152DB6 File Offset: 0x00150FB6
		public string OpenId { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00152DBF File Offset: 0x00150FBF
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x00152DC7 File Offset: 0x00150FC7
		public string UserId { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00152DD0 File Offset: 0x00150FD0
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x00152DD8 File Offset: 0x00150FD8
		public string ErrorMessage { get; set; }

		// Token: 0x060010D3 RID: 4307 RVA: 0x00152DE4 File Offset: 0x00150FE4
		public XkwOAuthClient(string appKey, string appSecret, string redirectUrl, string oauthHost, string accessToken = null, string openid = null, string userId = null) : base(appKey, appSecret, redirectUrl, accessToken)
		{
			base.ClientName = "Xkw Client";
			this.OpenId = openid;
			this.UserId = userId;
			this.AUTH_HOST = oauthHost;
			this.AUTH_URL = this.AUTH_HOST + "authorize";
			this.TOKEN_URL = this.AUTH_HOST + "accessToken";
			this.PROFILE_URL = this.AUTH_HOST + "profile";
			if (!string.IsNullOrEmpty(accessToken) || !string.IsNullOrEmpty(openid))
			{
				this.isAccessTokenSet = true;
			}
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00152E7C File Offset: 0x0015107C
		public override string GetAuthorizationUrl()
		{
			string text = "";
			if (!string.IsNullOrEmpty(this.OpenId))
			{
				text = CryptoUtils.EncryptAES(this.OpenId, base.AppSecret);
			}
			string text2 = CryptoUtils.EncryptAES(this.GetTimeStamp(), base.AppSecret);
			string text3 = string.Format(this.AUTH_URL + "?client_id={0}&open_id={1}&service={2}&redirect_uri={3}&timespan={4}", new object[]
			{
				base.AppKey,
				text,
				this.SERVICE_URL,
				base.RedirectUrl,
				text2
			});
			string text4 = text3 + "&signature=" + SignatureHelper.GenerateSignature(text3, base.AppSecret);
			return text4.Replace("+", "%2B");
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00152F34 File Offset: 0x00151134
		public override void GetAccessTokenByCode(string code)
		{
			WebClient webClient = new WebClient();
			webClient.Encoding = Encoding.UTF8;
			string text = "";
			string text2 = "";
			try
			{
				ServicePointManager.ServerCertificateValidationCallback = ((object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors) => true);
				string text3 = string.Format(this.TOKEN_URL + "?client_id={0}&code={1}&redirect_uri={2}", base.AppKey, code, base.RedirectUrl);
				text = text3 + "&signature=" + SignatureHelper.GenerateSignature(text3, base.AppSecret);
				string input = webClient.DownloadString(text);
				IDictionary<string, string> dictionary = XkwOAuthClient.serializer.Deserialize<Dictionary<string, string>>(input);
				if (dictionary.ContainsKey("access_token"))
				{
					base.AccessToken = dictionary["access_token"];
				}
				text2 = string.Format(this.PROFILE_URL + "?access_token={0}", base.AccessToken);
				string input2 = webClient.DownloadString(text2);
				IDictionary<string, string> dictionary2 = XkwOAuthClient.serializer.Deserialize<Dictionary<string, string>>(input2);
				if (dictionary2.ContainsKey("open_id"))
				{
					this.OpenId = dictionary2["open_id"];
				}
				if (!string.IsNullOrEmpty(this.OpenId))
				{
					this.isAccessTokenSet = true;
				}
				else if (dictionary2.ContainsKey("error"))
				{
					this.ErrorMessage = dictionary2["error"];
				}
			}
			catch (Exception ex)
			{
				this.ErrorMessage = string.Concat(new string[]
				{
					"服务器异常:",
					ex.Message,
					"retUrl:",
					text,
					" userProfileUrl:",
					text2
				});
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x001530E4 File Offset: 0x001512E4
		private string GetTimeStamp()
		{
			TimeSpan timeSpan = new TimeSpan(DateTime.UtcNow.Ticks - new DateTime(1970, 1, 1, 0, 0, 0).Ticks);
			return ((long)timeSpan.TotalMilliseconds).ToString();
		}

		// Token: 0x04002032 RID: 8242
		private static JavaScriptSerializer serializer = new JavaScriptSerializer();
	}
}

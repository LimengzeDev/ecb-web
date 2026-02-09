using System;
using System.Globalization;
using System.Text;

namespace System.Net
{
	// Token: 0x02000195 RID: 405
	internal class BasicClient : IAuthenticationModule
	{
		// Token: 0x06000FA4 RID: 4004 RVA: 0x00051E38 File Offset: 0x00050038
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			if (credentials == null || credentials is SystemNetworkCredential)
			{
				return null;
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest == null || httpWebRequest.ChallengedUri == null)
			{
				return null;
			}
			int num = AuthenticationManager.FindSubstringNotInQuotes(challenge, BasicClient.Signature);
			if (num < 0)
			{
				return null;
			}
			return this.Lookup(httpWebRequest, credentials);
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00051E86 File Offset: 0x00050086
		public bool CanPreAuthenticate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00051E8C File Offset: 0x0005008C
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			if (credentials == null || credentials is SystemNetworkCredential)
			{
				return null;
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest == null)
			{
				return null;
			}
			return this.Lookup(httpWebRequest, credentials);
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x00051EBA File Offset: 0x000500BA
		public string AuthenticationType
		{
			get
			{
				return "Basic";
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00051EC4 File Offset: 0x000500C4
		private Authorization Lookup(HttpWebRequest httpWebRequest, ICredentials credentials)
		{
			NetworkCredential credential = credentials.GetCredential(httpWebRequest.ChallengedUri, BasicClient.Signature);
			if (credential == null)
			{
				return null;
			}
			ICredentialPolicy credentialPolicy = AuthenticationManager.CredentialPolicy;
			if (credentialPolicy != null && !credentialPolicy.ShouldSendCredential(httpWebRequest.ChallengedUri, httpWebRequest, credential, this))
			{
				return null;
			}
			string text = credential.InternalGetUserName();
			string text2 = credential.InternalGetDomain();
			if (ValidationHelper.IsBlankString(text))
			{
				return null;
			}
			string rawString = ((!ValidationHelper.IsBlankString(text2)) ? (text2 + "\\") : "") + text + ":" + credential.InternalGetPassword();
			byte[] inArray = BasicClient.EncodingRightGetBytes(rawString);
			string token = "Basic " + Convert.ToBase64String(inArray);
			return new Authorization(token, true);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00051F70 File Offset: 0x00050170
		internal static byte[] EncodingRightGetBytes(string rawString)
		{
			byte[] bytes = Encoding.Default.GetBytes(rawString);
			string @string = Encoding.Default.GetString(bytes);
			if (string.Compare(rawString, @string, StringComparison.Ordinal) != 0)
			{
				throw ExceptionHelper.MethodNotSupportedException;
			}
			return bytes;
		}

		// Token: 0x040012C5 RID: 4805
		internal const string AuthType = "Basic";

		// Token: 0x040012C6 RID: 4806
		internal static string Signature = "Basic".ToLower(CultureInfo.InvariantCulture);

		// Token: 0x040012C7 RID: 4807
		internal static int SignatureSize = BasicClient.Signature.Length;
	}
}

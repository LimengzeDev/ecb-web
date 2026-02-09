using System;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x020001C8 RID: 456
	internal class NegotiateClient : ISessionAuthenticationModule, IAuthenticationModule
	{
		// Token: 0x06001213 RID: 4627 RVA: 0x00060746 File Offset: 0x0005E946
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return this.DoAuthenticate(challenge, webRequest, credentials, false);
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x00060754 File Offset: 0x0005E954
		private Authorization DoAuthenticate(string challenge, WebRequest webRequest, ICredentials credentials, bool preAuthenticate)
		{
			if (credentials == null)
			{
				return null;
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			NTAuthentication ntauthentication = null;
			string text = null;
			bool flag = false;
			if (!preAuthenticate)
			{
				int num = NegotiateClient.GetSignatureIndex(challenge, out flag);
				if (num < 0)
				{
					return null;
				}
				int num2 = num + (flag ? "nego2".Length : "negotiate".Length);
				if (challenge.Length > num2 && challenge[num2] != ',')
				{
					num2++;
				}
				else
				{
					num = -1;
				}
				if (num >= 0 && challenge.Length > num2)
				{
					num = challenge.IndexOf(',', num2);
					if (num != -1)
					{
						text = challenge.Substring(num2, num - num2);
					}
					else
					{
						text = challenge.Substring(num2);
					}
				}
				ntauthentication = httpWebRequest.CurrentAuthenticationState.GetSecurityContext(this);
			}
			if (ntauthentication == null)
			{
				NetworkCredential credential = credentials.GetCredential(httpWebRequest.ChallengedUri, "negotiate");
				string empty = string.Empty;
				if (credential == null || (!(credential is SystemNetworkCredential) && credential.InternalGetUserName().Length == 0))
				{
					return null;
				}
				ICredentialPolicy credentialPolicy = AuthenticationManager.CredentialPolicy;
				if (credentialPolicy != null && !credentialPolicy.ShouldSendCredential(httpWebRequest.ChallengedUri, httpWebRequest, credential, this))
				{
					return null;
				}
				SpnToken computeSpn = httpWebRequest.CurrentAuthenticationState.GetComputeSpn(httpWebRequest);
				ChannelBinding channelBinding = null;
				if (httpWebRequest.CurrentAuthenticationState.TransportContext != null)
				{
					channelBinding = httpWebRequest.CurrentAuthenticationState.TransportContext.GetChannelBinding(ChannelBindingKind.Endpoint);
				}
				ntauthentication = new NTAuthentication("Negotiate", credential, computeSpn, httpWebRequest, channelBinding);
				httpWebRequest.CurrentAuthenticationState.SetSecurityContext(ntauthentication, this);
			}
			string outgoingBlob = ntauthentication.GetOutgoingBlob(text);
			if (outgoingBlob == null)
			{
				return null;
			}
			bool unsafeOrProxyAuthenticatedConnectionSharing = httpWebRequest.UnsafeOrProxyAuthenticatedConnectionSharing;
			if (unsafeOrProxyAuthenticatedConnectionSharing)
			{
				httpWebRequest.LockConnection = true;
			}
			httpWebRequest.NtlmKeepAlive = (text == null && ntauthentication.IsValidContext && !ntauthentication.IsKerberos);
			return AuthenticationManager.GetGroupAuthorization(this, (flag ? "Nego2" : "Negotiate") + " " + outgoingBlob, ntauthentication.IsCompleted, ntauthentication, unsafeOrProxyAuthenticatedConnectionSharing, ntauthentication.IsKerberos);
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x00060930 File Offset: 0x0005EB30
		public bool CanPreAuthenticate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x00060933 File Offset: 0x0005EB33
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return this.DoAuthenticate(null, webRequest, credentials, true);
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x0006093F File Offset: 0x0005EB3F
		public string AuthenticationType
		{
			get
			{
				return "Negotiate";
			}
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x00060948 File Offset: 0x0005EB48
		public bool Update(string challenge, WebRequest webRequest)
		{
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			NTAuthentication securityContext = httpWebRequest.CurrentAuthenticationState.GetSecurityContext(this);
			if (securityContext == null)
			{
				return true;
			}
			if (!securityContext.IsCompleted && httpWebRequest.CurrentAuthenticationState.StatusCodeMatch == httpWebRequest.ResponseStatusCode)
			{
				return false;
			}
			if (!httpWebRequest.UnsafeOrProxyAuthenticatedConnectionSharing)
			{
				httpWebRequest.ServicePoint.ReleaseConnectionGroup(httpWebRequest.GetConnectionGroupLine());
			}
			bool flag = true;
			int num = (challenge == null) ? -1 : NegotiateClient.GetSignatureIndex(challenge, out flag);
			if (num >= 0)
			{
				int num2 = num + (flag ? "nego2".Length : "negotiate".Length);
				string incomingBlob = null;
				if (challenge.Length > num2 && challenge[num2] != ',')
				{
					num2++;
				}
				else
				{
					num = -1;
				}
				if (num >= 0 && challenge.Length > num2)
				{
					incomingBlob = challenge.Substring(num2);
				}
				string outgoingBlob = securityContext.GetOutgoingBlob(incomingBlob);
				httpWebRequest.CurrentAuthenticationState.Authorization.MutuallyAuthenticated = securityContext.IsMutualAuthFlag;
			}
			httpWebRequest.ServicePoint.SetCachedChannelBinding(httpWebRequest.ChallengedUri, securityContext.ChannelBinding);
			this.ClearSession(httpWebRequest);
			return true;
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x00060A54 File Offset: 0x0005EC54
		public void ClearSession(WebRequest webRequest)
		{
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			httpWebRequest.CurrentAuthenticationState.ClearSession();
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x00060A73 File Offset: 0x0005EC73
		public bool CanUseDefaultCredentials
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x00060A78 File Offset: 0x0005EC78
		private static int GetSignatureIndex(string challenge, out bool useNego2)
		{
			useNego2 = true;
			int num = -1;
			if (ComNetOS.IsWin7orLater)
			{
				num = AuthenticationManager.FindSubstringNotInQuotes(challenge, "nego2");
			}
			if (num < 0)
			{
				useNego2 = false;
				num = AuthenticationManager.FindSubstringNotInQuotes(challenge, "negotiate");
			}
			return num;
		}

		// Token: 0x04001466 RID: 5222
		internal const string AuthType = "Negotiate";

		// Token: 0x04001467 RID: 5223
		private const string negotiateHeader = "Negotiate";

		// Token: 0x04001468 RID: 5224
		private const string negotiateSignature = "negotiate";

		// Token: 0x04001469 RID: 5225
		private const string nego2Header = "Nego2";

		// Token: 0x0400146A RID: 5226
		private const string nego2Signature = "nego2";
	}
}

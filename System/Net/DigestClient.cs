using System;
using System.Globalization;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x020001AB RID: 427
	internal class DigestClient : ISessionAuthenticationModule, IAuthenticationModule
	{
		// Token: 0x060010BD RID: 4285 RVA: 0x00059E31 File Offset: 0x00058031
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return this.DoAuthenticate(challenge, webRequest, credentials, false);
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x00059E40 File Offset: 0x00058040
		private Authorization DoAuthenticate(string challenge, WebRequest webRequest, ICredentials credentials, bool preAuthenticate)
		{
			if (credentials == null)
			{
				return null;
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			NetworkCredential credential = credentials.GetCredential(httpWebRequest.ChallengedUri, DigestClient.Signature);
			if (credential is SystemNetworkCredential)
			{
				if (DigestClient.WDigestAvailable)
				{
					return this.XPDoAuthenticate(challenge, httpWebRequest, credentials, preAuthenticate);
				}
				return null;
			}
			else
			{
				HttpDigestChallenge httpDigestChallenge;
				if (!preAuthenticate)
				{
					int num = AuthenticationManager.FindSubstringNotInQuotes(challenge, DigestClient.Signature);
					if (num < 0)
					{
						return null;
					}
					httpDigestChallenge = HttpDigest.Interpret(challenge, num, httpWebRequest);
				}
				else
				{
					httpDigestChallenge = (DigestClient.challengeCache.Lookup(httpWebRequest.ChallengedUri.AbsoluteUri) as HttpDigestChallenge);
				}
				if (httpDigestChallenge == null)
				{
					return null;
				}
				if (!DigestClient.CheckQOP(httpDigestChallenge))
				{
					if (Logging.On)
					{
						Logging.PrintError(Logging.Web, SR.GetString("net_log_digest_qop_not_supported", new object[]
						{
							httpDigestChallenge.QualityOfProtection
						}));
					}
					return null;
				}
				if (preAuthenticate)
				{
					httpDigestChallenge = httpDigestChallenge.CopyAndIncrementNonce();
					httpDigestChallenge.SetFromRequest(httpWebRequest);
				}
				if (credential == null)
				{
					return null;
				}
				ICredentialPolicy credentialPolicy = AuthenticationManager.CredentialPolicy;
				if (credentialPolicy != null && !credentialPolicy.ShouldSendCredential(httpWebRequest.ChallengedUri, httpWebRequest, credential, this))
				{
					return null;
				}
				SpnToken computeSpn = httpWebRequest.CurrentAuthenticationState.GetComputeSpn(httpWebRequest);
				ChannelBinding binding = null;
				if (httpWebRequest.CurrentAuthenticationState.TransportContext != null)
				{
					binding = httpWebRequest.CurrentAuthenticationState.TransportContext.GetChannelBinding(ChannelBindingKind.Endpoint);
				}
				Authorization authorization = HttpDigest.Authenticate(httpDigestChallenge, credential, computeSpn.Spn, binding);
				if (!preAuthenticate && webRequest.PreAuthenticate && authorization != null)
				{
					string[] array;
					if (httpDigestChallenge.Domain != null)
					{
						array = httpDigestChallenge.Domain.Split(DigestClient.singleSpaceArray);
					}
					else
					{
						(array = new string[1])[0] = httpWebRequest.ChallengedUri.GetParts(UriComponents.SchemeAndServer, UriFormat.UriEscaped);
					}
					string[] array2 = array;
					authorization.ProtectionRealm = ((httpDigestChallenge.Domain == null) ? null : array2);
					for (int i = 0; i < array2.Length; i++)
					{
						DigestClient.challengeCache.Add(array2[i], httpDigestChallenge);
					}
				}
				return authorization;
			}
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x00059FF8 File Offset: 0x000581F8
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return this.DoAuthenticate(null, webRequest, credentials, true);
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0005A004 File Offset: 0x00058204
		public bool CanPreAuthenticate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0005A007 File Offset: 0x00058207
		public string AuthenticationType
		{
			get
			{
				return "Digest";
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0005A010 File Offset: 0x00058210
		internal static bool CheckQOP(HttpDigestChallenge challenge)
		{
			if (challenge.QopPresent)
			{
				for (int i = 0; i >= 0; i += "auth".Length)
				{
					i = challenge.QualityOfProtection.IndexOf("auth", i);
					if (i < 0)
					{
						return false;
					}
					if ((i == 0 || ", \"'\t\r\n".IndexOf(challenge.QualityOfProtection[i - 1]) >= 0) && (i + "auth".Length == challenge.QualityOfProtection.Length || ", \"'\t\r\n".IndexOf(challenge.QualityOfProtection[i + "auth".Length]) >= 0))
					{
						break;
					}
				}
			}
			return true;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0005A0B8 File Offset: 0x000582B8
		public bool Update(string challenge, WebRequest webRequest)
		{
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest.CurrentAuthenticationState.GetSecurityContext(this) != null)
			{
				return this.XPUpdate(challenge, httpWebRequest);
			}
			if (httpWebRequest.ResponseStatusCode != httpWebRequest.CurrentAuthenticationState.StatusCodeMatch)
			{
				ChannelBinding binding = null;
				if (httpWebRequest.CurrentAuthenticationState.TransportContext != null)
				{
					binding = httpWebRequest.CurrentAuthenticationState.TransportContext.GetChannelBinding(ChannelBindingKind.Endpoint);
				}
				httpWebRequest.ServicePoint.SetCachedChannelBinding(httpWebRequest.ChallengedUri, binding);
				return true;
			}
			int num = (challenge == null) ? -1 : AuthenticationManager.FindSubstringNotInQuotes(challenge, DigestClient.Signature);
			if (num < 0)
			{
				return true;
			}
			int num2 = num + DigestClient.SignatureSize;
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
				string text = challenge.Substring(num2);
			}
			HttpDigestChallenge httpDigestChallenge = HttpDigest.Interpret(challenge, num, httpWebRequest);
			return httpDigestChallenge == null || !httpDigestChallenge.Stale;
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0005A19C File Offset: 0x0005839C
		public bool CanUseDefaultCredentials
		{
			get
			{
				return DigestClient.WDigestAvailable;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0005A1A3 File Offset: 0x000583A3
		internal static bool WDigestAvailable
		{
			get
			{
				return DigestClient._WDigestAvailable;
			}
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0005A1AC File Offset: 0x000583AC
		public void ClearSession(WebRequest webRequest)
		{
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			httpWebRequest.CurrentAuthenticationState.ClearSession();
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0005A1CC File Offset: 0x000583CC
		private Authorization XPDoAuthenticate(string challenge, HttpWebRequest httpWebRequest, ICredentials credentials, bool preAuthenticate)
		{
			NTAuthentication ntauthentication = null;
			string text;
			if (!preAuthenticate)
			{
				int num = AuthenticationManager.FindSubstringNotInQuotes(challenge, DigestClient.Signature);
				if (num < 0)
				{
					return null;
				}
				ntauthentication = httpWebRequest.CurrentAuthenticationState.GetSecurityContext(this);
				text = DigestClient.RefineDigestChallenge(challenge, num);
			}
			else
			{
				HttpDigestChallenge httpDigestChallenge = DigestClient.challengeCache.Lookup(httpWebRequest.ChallengedUri.AbsoluteUri) as HttpDigestChallenge;
				if (httpDigestChallenge == null)
				{
					return null;
				}
				httpDigestChallenge = httpDigestChallenge.CopyAndIncrementNonce();
				httpDigestChallenge.SetFromRequest(httpWebRequest);
				text = httpDigestChallenge.ToBlob();
			}
			Uri uri = httpWebRequest.GetRemoteResourceUri();
			UriComponents uriParts;
			if (httpWebRequest.CurrentMethod.ConnectRequest)
			{
				uriParts = UriComponents.HostAndPort;
				uri = httpWebRequest.RequestUri;
			}
			else
			{
				uriParts = UriComponents.PathAndQuery;
			}
			string parts = uri.GetParts(uriParts, UriFormat.UriEscaped);
			if (ntauthentication == null)
			{
				NetworkCredential credential = credentials.GetCredential(httpWebRequest.ChallengedUri, DigestClient.Signature);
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
				ntauthentication = new NTAuthentication("WDigest", credential, computeSpn, httpWebRequest, channelBinding);
				httpWebRequest.CurrentAuthenticationState.SetSecurityContext(ntauthentication, this);
			}
			SecurityStatus securityStatus;
			string outgoingDigestBlob = ntauthentication.GetOutgoingDigestBlob(text, httpWebRequest.CurrentMethod.Name, parts, null, false, false, out securityStatus);
			if (outgoingDigestBlob == null)
			{
				return null;
			}
			Authorization authorization = new Authorization("Digest " + outgoingDigestBlob, ntauthentication.IsCompleted, string.Empty, ntauthentication.IsMutualAuthFlag);
			if (!preAuthenticate && httpWebRequest.PreAuthenticate)
			{
				HttpDigestChallenge httpDigestChallenge2 = HttpDigest.Interpret(text, -1, httpWebRequest);
				string[] array;
				if (httpDigestChallenge2.Domain != null)
				{
					array = httpDigestChallenge2.Domain.Split(DigestClient.singleSpaceArray);
				}
				else
				{
					(array = new string[1])[0] = httpWebRequest.ChallengedUri.GetParts(UriComponents.SchemeAndServer, UriFormat.UriEscaped);
				}
				string[] array2 = array;
				authorization.ProtectionRealm = ((httpDigestChallenge2.Domain == null) ? null : array2);
				for (int i = 0; i < array2.Length; i++)
				{
					DigestClient.challengeCache.Add(array2[i], httpDigestChallenge2);
				}
			}
			return authorization;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0005A3F0 File Offset: 0x000585F0
		private bool XPUpdate(string challenge, HttpWebRequest httpWebRequest)
		{
			NTAuthentication securityContext = httpWebRequest.CurrentAuthenticationState.GetSecurityContext(this);
			if (securityContext == null)
			{
				return false;
			}
			int num = (challenge == null) ? -1 : AuthenticationManager.FindSubstringNotInQuotes(challenge, DigestClient.Signature);
			if (num < 0)
			{
				httpWebRequest.ServicePoint.SetCachedChannelBinding(httpWebRequest.ChallengedUri, securityContext.ChannelBinding);
				this.ClearSession(httpWebRequest);
				return true;
			}
			if (httpWebRequest.ResponseStatusCode != httpWebRequest.CurrentAuthenticationState.StatusCodeMatch)
			{
				httpWebRequest.ServicePoint.SetCachedChannelBinding(httpWebRequest.ChallengedUri, securityContext.ChannelBinding);
				this.ClearSession(httpWebRequest);
				return true;
			}
			string incomingBlob = DigestClient.RefineDigestChallenge(challenge, num);
			SecurityStatus securityStatus;
			string outgoingDigestBlob = securityContext.GetOutgoingDigestBlob(incomingBlob, httpWebRequest.CurrentMethod.Name, null, null, false, true, out securityStatus);
			httpWebRequest.CurrentAuthenticationState.Authorization.MutuallyAuthenticated = securityContext.IsMutualAuthFlag;
			return securityContext.IsCompleted;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0005A4B8 File Offset: 0x000586B8
		private static string RefineDigestChallenge(string challenge, int index)
		{
			int num = index + DigestClient.SignatureSize;
			if (challenge.Length > num && challenge[num] != ',')
			{
				num++;
			}
			else
			{
				index = -1;
			}
			if (index >= 0 && challenge.Length > num)
			{
				string text = challenge.Substring(num);
				int num2 = 0;
				int num3 = num2;
				bool flag = true;
				HttpDigestChallenge httpDigestChallenge = new HttpDigestChallenge();
				int num4;
				for (;;)
				{
					num4 = num3;
					index = AuthenticationManager.SplitNoQuotes(text, ref num4);
					if (num4 < 0)
					{
						break;
					}
					string name = text.Substring(num3, num4 - num3);
					string value;
					if (index < 0)
					{
						value = HttpDigest.unquote(text.Substring(num4 + 1));
					}
					else
					{
						value = HttpDigest.unquote(text.Substring(num4 + 1, index - num4 - 1));
					}
					flag = httpDigestChallenge.defineAttribute(name, value);
					if (index < 0 || !flag)
					{
						break;
					}
					index = (num3 = index + 1);
				}
				if ((!flag || num4 < 0) && num3 < text.Length)
				{
					text = ((num3 > 0) ? text.Substring(0, num3 - 1) : "");
				}
				return text;
			}
			Logging.PrintError(Logging.Web, SR.GetString("net_log_auth_invalid_challenge", new object[]
			{
				"Digest"
			}));
			return string.Empty;
		}

		// Token: 0x04001394 RID: 5012
		internal const string AuthType = "Digest";

		// Token: 0x04001395 RID: 5013
		internal static string Signature = "Digest".ToLower(CultureInfo.InvariantCulture);

		// Token: 0x04001396 RID: 5014
		internal static int SignatureSize = DigestClient.Signature.Length;

		// Token: 0x04001397 RID: 5015
		private static PrefixLookup challengeCache = new PrefixLookup();

		// Token: 0x04001398 RID: 5016
		private static readonly char[] singleSpaceArray = new char[]
		{
			' '
		};

		// Token: 0x04001399 RID: 5017
		private static bool _WDigestAvailable = SSPIWrapper.GetVerifyPackageInfo(GlobalSSPI.SSPIAuth, "WDigest") != null;
	}
}

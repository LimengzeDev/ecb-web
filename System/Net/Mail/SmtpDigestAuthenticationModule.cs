using System;
using System.Collections;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x02000289 RID: 649
	internal class SmtpDigestAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x0600183A RID: 6202 RVA: 0x0007B7D7 File Offset: 0x000799D7
		internal SmtpDigestAuthenticationModule()
		{
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0007B7EC File Offset: 0x000799EC
		[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Authorization Authenticate(string challenge, NetworkCredential credential, object sessionCookie, string spn, ChannelBinding channelBindingToken)
		{
			Hashtable obj = this.sessions;
			Authorization result;
			lock (obj)
			{
				NTAuthentication ntauthentication = this.sessions[sessionCookie] as NTAuthentication;
				if (ntauthentication == null)
				{
					if (credential == null)
					{
						return null;
					}
					ntauthentication = (this.sessions[sessionCookie] = new NTAuthentication(false, "WDigest", credential, spn, ContextFlags.Connection, channelBindingToken));
				}
				string outgoingBlob = ntauthentication.GetOutgoingBlob(challenge);
				if (!ntauthentication.IsCompleted)
				{
					result = new Authorization(outgoingBlob, false);
				}
				else
				{
					this.sessions.Remove(sessionCookie);
					result = new Authorization(outgoingBlob, true);
				}
			}
			return result;
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x0007B898 File Offset: 0x00079A98
		public string AuthenticationType
		{
			get
			{
				return "WDigest";
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0007B89F File Offset: 0x00079A9F
		public void CloseContext(object sessionCookie)
		{
		}

		// Token: 0x0400183A RID: 6202
		private Hashtable sessions = new Hashtable();
	}
}

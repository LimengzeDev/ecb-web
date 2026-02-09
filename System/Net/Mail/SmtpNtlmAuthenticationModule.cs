using System;
using System.Collections;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200028F RID: 655
	internal class SmtpNtlmAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x06001868 RID: 6248 RVA: 0x0007C19C File Offset: 0x0007A39C
		internal SmtpNtlmAuthenticationModule()
		{
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0007C1B0 File Offset: 0x0007A3B0
		[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Authorization Authenticate(string challenge, NetworkCredential credential, object sessionCookie, string spn, ChannelBinding channelBindingToken)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, this, "Authenticate", null);
			}
			Authorization result;
			try
			{
				Hashtable obj = this.sessions;
				lock (obj)
				{
					NTAuthentication ntauthentication = this.sessions[sessionCookie] as NTAuthentication;
					if (ntauthentication == null)
					{
						if (credential == null)
						{
							return null;
						}
						ntauthentication = (this.sessions[sessionCookie] = new NTAuthentication(false, "Ntlm", credential, spn, ContextFlags.Connection, channelBindingToken));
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
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, this, "Authenticate", null);
				}
			}
			return result;
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x0007C29C File Offset: 0x0007A49C
		public string AuthenticationType
		{
			get
			{
				return "ntlm";
			}
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0007C2A3 File Offset: 0x0007A4A3
		public void CloseContext(object sessionCookie)
		{
		}

		// Token: 0x04001841 RID: 6209
		private Hashtable sessions = new Hashtable();
	}
}

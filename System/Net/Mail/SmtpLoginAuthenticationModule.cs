using System;
using System.Collections;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x0200028D RID: 653
	internal class SmtpLoginAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x0600185F RID: 6239 RVA: 0x0007BE57 File Offset: 0x0007A057
		internal SmtpLoginAuthenticationModule()
		{
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0007BE6C File Offset: 0x0007A06C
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
					NetworkCredential networkCredential = this.sessions[sessionCookie] as NetworkCredential;
					if (networkCredential == null)
					{
						if (credential == null || credential is SystemNetworkCredential)
						{
							result = null;
						}
						else
						{
							this.sessions[sessionCookie] = credential;
							string text = credential.UserName;
							string domain = credential.Domain;
							if (domain != null && domain.Length > 0)
							{
								text = domain + "\\" + text;
							}
							result = new Authorization(Convert.ToBase64String(Encoding.UTF8.GetBytes(text)), false);
						}
					}
					else
					{
						this.sessions.Remove(sessionCookie);
						result = new Authorization(Convert.ToBase64String(Encoding.UTF8.GetBytes(networkCredential.Password)), true);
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

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x0007BF8C File Offset: 0x0007A18C
		public string AuthenticationType
		{
			get
			{
				return "login";
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0007BF93 File Offset: 0x0007A193
		public void CloseContext(object sessionCookie)
		{
		}

		// Token: 0x0400183F RID: 6207
		private Hashtable sessions = new Hashtable();
	}
}

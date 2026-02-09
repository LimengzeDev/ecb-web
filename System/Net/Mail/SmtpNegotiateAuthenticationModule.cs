using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200028E RID: 654
	internal class SmtpNegotiateAuthenticationModule : ISmtpAuthenticationModule
	{
		// Token: 0x06001863 RID: 6243 RVA: 0x0007BF95 File Offset: 0x0007A195
		internal SmtpNegotiateAuthenticationModule()
		{
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0007BFA8 File Offset: 0x0007A1A8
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
						ntauthentication = (this.sessions[sessionCookie] = new NTAuthentication(false, "Negotiate", credential, spn, ContextFlags.Connection | ContextFlags.AcceptStream, channelBindingToken));
					}
					string token = null;
					if (!ntauthentication.IsCompleted)
					{
						byte[] incomingBlob = null;
						if (challenge != null)
						{
							incomingBlob = Convert.FromBase64String(challenge);
						}
						SecurityStatus securityStatus;
						byte[] outgoingBlob = ntauthentication.GetOutgoingBlob(incomingBlob, false, out securityStatus);
						if (outgoingBlob != null)
						{
							token = Convert.ToBase64String(outgoingBlob);
						}
					}
					else
					{
						token = this.GetSecurityLayerOutgoingBlob(challenge, ntauthentication);
					}
					result = new Authorization(token, ntauthentication.IsCompleted);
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

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x0007C0B0 File Offset: 0x0007A2B0
		public string AuthenticationType
		{
			get
			{
				return "gssapi";
			}
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0007C0B8 File Offset: 0x0007A2B8
		public void CloseContext(object sessionCookie)
		{
			NTAuthentication ntauthentication = null;
			Hashtable obj = this.sessions;
			lock (obj)
			{
				ntauthentication = (this.sessions[sessionCookie] as NTAuthentication);
				if (ntauthentication != null)
				{
					this.sessions.Remove(sessionCookie);
				}
			}
			if (ntauthentication != null)
			{
				ntauthentication.CloseContext();
			}
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0007C120 File Offset: 0x0007A320
		private string GetSecurityLayerOutgoingBlob(string challenge, NTAuthentication clientContext)
		{
			if (challenge == null)
			{
				return null;
			}
			byte[] array = Convert.FromBase64String(challenge);
			int num;
			try
			{
				num = clientContext.VerifySignature(array, 0, array.Length);
			}
			catch (Win32Exception)
			{
				return null;
			}
			if (num < 4 || (array[0] & 1) != 1)
			{
				return null;
			}
			array[0] = 1;
			byte[] inArray = null;
			try
			{
				num = clientContext.MakeSignature(array, 0, 4, ref inArray);
			}
			catch (Win32Exception)
			{
				return null;
			}
			return Convert.ToBase64String(inArray, 0, num);
		}

		// Token: 0x04001840 RID: 6208
		private Hashtable sessions = new Hashtable();
	}
}

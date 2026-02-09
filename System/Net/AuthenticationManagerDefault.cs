using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Configuration;
using System.Reflection;
using System.Security.Authentication.ExtendedProtection;
using System.Threading;

namespace System.Net
{
	// Token: 0x020000C2 RID: 194
	internal class AuthenticationManagerDefault : AuthenticationManagerBase
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x000248DC File Offset: 0x00022ADC
		public override void EnsureConfigLoaded()
		{
			try
			{
				object obj = this.ModuleList;
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is OutOfMemoryException || ex is StackOverflowException)
				{
					throw;
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00024920 File Offset: 0x00022B20
		private ArrayList ModuleList
		{
			get
			{
				if (this.moduleList == null)
				{
					PrefixLookup obj = this.moduleBinding;
					lock (obj)
					{
						if (this.moduleList == null)
						{
							List<Type> authenticationModules = AuthenticationModulesSectionInternal.GetSection().AuthenticationModules;
							ArrayList arrayList = new ArrayList();
							foreach (Type type in authenticationModules)
							{
								try
								{
									IAuthenticationModule authenticationModule = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[0], CultureInfo.InvariantCulture) as IAuthenticationModule;
									if (authenticationModule != null)
									{
										AuthenticationManagerDefault.RemoveAuthenticationType(arrayList, authenticationModule.AuthenticationType);
										arrayList.Add(authenticationModule);
									}
								}
								catch (Exception ex)
								{
								}
							}
							this.moduleList = arrayList;
						}
					}
				}
				return this.moduleList;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00024A1C File Offset: 0x00022C1C
		private static void RemoveAuthenticationType(ArrayList list, string typeToRemove)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (string.Compare(((IAuthenticationModule)list[i]).AuthenticationType, typeToRemove, StringComparison.OrdinalIgnoreCase) == 0)
				{
					list.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00024A5C File Offset: 0x00022C5C
		public override Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (credentials == null)
			{
				throw new ArgumentNullException("credentials");
			}
			if (challenge == null)
			{
				throw new ArgumentNullException("challenge");
			}
			Authorization authorization = null;
			HttpWebRequest httpWebRequest = request as HttpWebRequest;
			if (httpWebRequest != null && httpWebRequest.CurrentAuthenticationState.Module != null)
			{
				authorization = httpWebRequest.CurrentAuthenticationState.Module.Authenticate(challenge, request, credentials);
			}
			else
			{
				PrefixLookup obj = this.moduleBinding;
				lock (obj)
				{
					for (int i = 0; i < this.ModuleList.Count; i++)
					{
						IAuthenticationModule authenticationModule = (IAuthenticationModule)this.ModuleList[i];
						if (httpWebRequest != null)
						{
							httpWebRequest.CurrentAuthenticationState.Module = authenticationModule;
						}
						authorization = authenticationModule.Authenticate(challenge, request, credentials);
						if (authorization != null)
						{
							break;
						}
					}
				}
			}
			return authorization;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00024B40 File Offset: 0x00022D40
		public override Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (credentials == null)
			{
				return null;
			}
			HttpWebRequest httpWebRequest = request as HttpWebRequest;
			if (httpWebRequest == null)
			{
				return null;
			}
			string text = this.moduleBinding.Lookup(httpWebRequest.ChallengedUri.AbsoluteUri) as string;
			if (text == null)
			{
				return null;
			}
			IAuthenticationModule authenticationModule = this.findModule(text);
			if (authenticationModule == null)
			{
				return null;
			}
			if (httpWebRequest.ChallengedUri.Scheme == Uri.UriSchemeHttps)
			{
				object cachedChannelBinding = httpWebRequest.ServicePoint.CachedChannelBinding;
				ChannelBinding channelBinding = cachedChannelBinding as ChannelBinding;
				if (channelBinding != null)
				{
					httpWebRequest.CurrentAuthenticationState.TransportContext = new CachedTransportContext(channelBinding);
				}
			}
			Authorization authorization = authenticationModule.PreAuthenticate(request, credentials);
			if (authorization != null && !authorization.Complete && httpWebRequest != null)
			{
				httpWebRequest.CurrentAuthenticationState.Module = authenticationModule;
			}
			return authorization;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00024C04 File Offset: 0x00022E04
		public override void Register(IAuthenticationModule authenticationModule)
		{
			if (authenticationModule == null)
			{
				throw new ArgumentNullException("authenticationModule");
			}
			PrefixLookup obj = this.moduleBinding;
			lock (obj)
			{
				IAuthenticationModule authenticationModule2 = this.findModule(authenticationModule.AuthenticationType);
				if (authenticationModule2 != null)
				{
					this.ModuleList.Remove(authenticationModule2);
				}
				this.ModuleList.Add(authenticationModule);
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00024C78 File Offset: 0x00022E78
		public override void Unregister(IAuthenticationModule authenticationModule)
		{
			if (authenticationModule == null)
			{
				throw new ArgumentNullException("authenticationModule");
			}
			PrefixLookup obj = this.moduleBinding;
			lock (obj)
			{
				if (!this.ModuleList.Contains(authenticationModule))
				{
					throw new InvalidOperationException(SR.GetString("net_authmodulenotregistered"));
				}
				this.ModuleList.Remove(authenticationModule);
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00024CEC File Offset: 0x00022EEC
		public override void Unregister(string authenticationScheme)
		{
			if (authenticationScheme == null)
			{
				throw new ArgumentNullException("authenticationScheme");
			}
			PrefixLookup obj = this.moduleBinding;
			lock (obj)
			{
				IAuthenticationModule authenticationModule = this.findModule(authenticationScheme);
				if (authenticationModule == null)
				{
					throw new InvalidOperationException(SR.GetString("net_authschemenotregistered"));
				}
				this.ModuleList.Remove(authenticationModule);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00024D5C File Offset: 0x00022F5C
		public override IEnumerator RegisteredModules
		{
			get
			{
				return this.ModuleList.GetEnumerator();
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00024D6C File Offset: 0x00022F6C
		public override void BindModule(Uri uri, Authorization response, IAuthenticationModule module)
		{
			if (response.ProtectionRealm != null)
			{
				string[] protectionRealm = response.ProtectionRealm;
				for (int i = 0; i < protectionRealm.Length; i++)
				{
					this.moduleBinding.Add(protectionRealm[i], module.AuthenticationType);
				}
				return;
			}
			string prefix = AuthenticationManagerBase.generalize(uri);
			this.moduleBinding.Add(prefix, module.AuthenticationType);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00024DC4 File Offset: 0x00022FC4
		private IAuthenticationModule findModule(string authenticationType)
		{
			IAuthenticationModule result = null;
			ArrayList arrayList = this.ModuleList;
			for (int i = 0; i < arrayList.Count; i++)
			{
				IAuthenticationModule authenticationModule = (IAuthenticationModule)arrayList[i];
				if (string.Compare(authenticationModule.AuthenticationType, authenticationType, StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = authenticationModule;
					break;
				}
			}
			return result;
		}

		// Token: 0x04000C75 RID: 3189
		private PrefixLookup moduleBinding = new PrefixLookup();

		// Token: 0x04000C76 RID: 3190
		private volatile ArrayList moduleList;
	}
}

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Configuration;
using System.Reflection;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x020000C3 RID: 195
	internal class AuthenticationManager2 : AuthenticationManagerBase
	{
		// Token: 0x06000689 RID: 1673 RVA: 0x00024E0C File Offset: 0x0002300C
		public AuthenticationManager2()
		{
			this.moduleBinding = new PrefixLookup();
			this.InitializeModuleList();
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00024E25 File Offset: 0x00023025
		public AuthenticationManager2(int maxPrefixLookupEntries)
		{
			this.moduleBinding = new PrefixLookup(maxPrefixLookupEntries);
			this.InitializeModuleList();
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00024E40 File Offset: 0x00023040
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
				foreach (IAuthenticationModule authenticationModule in this.moduleList.Values)
				{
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
			return authorization;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00024F04 File Offset: 0x00023104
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
			IAuthenticationModule authenticationModule;
			if (!this.moduleList.TryGetValue(text.ToUpperInvariant(), out authenticationModule))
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

		// Token: 0x0600068D RID: 1677 RVA: 0x00024FD0 File Offset: 0x000231D0
		public override void Register(IAuthenticationModule authenticationModule)
		{
			if (authenticationModule == null)
			{
				throw new ArgumentNullException("authenticationModule");
			}
			string key2 = authenticationModule.AuthenticationType.ToUpperInvariant();
			this.moduleList.AddOrUpdate(key2, authenticationModule, (string key, IAuthenticationModule value) => authenticationModule);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00025030 File Offset: 0x00023230
		public override void Unregister(IAuthenticationModule authenticationModule)
		{
			if (authenticationModule == null)
			{
				throw new ArgumentNullException("authenticationModule");
			}
			string normalizedAuthenticationType = authenticationModule.AuthenticationType.ToUpperInvariant();
			this.UnregisterInternal(normalizedAuthenticationType);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00025060 File Offset: 0x00023260
		public override void Unregister(string authenticationScheme)
		{
			if (authenticationScheme == null)
			{
				throw new ArgumentNullException("authenticationScheme");
			}
			string normalizedAuthenticationType = authenticationScheme.ToUpperInvariant();
			this.UnregisterInternal(normalizedAuthenticationType);
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00025089 File Offset: 0x00023289
		public override IEnumerator RegisteredModules
		{
			get
			{
				return this.moduleList.Values.GetEnumerator();
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0002509C File Offset: 0x0002329C
		public override void BindModule(Uri uri, Authorization response, IAuthenticationModule module)
		{
			if (response.ProtectionRealm != null)
			{
				string[] protectionRealm = response.ProtectionRealm;
				for (int i = 0; i < protectionRealm.Length; i++)
				{
					this.moduleBinding.Add(protectionRealm[i], module.AuthenticationType.ToUpperInvariant());
				}
				return;
			}
			string prefix = AuthenticationManagerBase.generalize(uri);
			this.moduleBinding.Add(prefix, module.AuthenticationType);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000250FC File Offset: 0x000232FC
		private void InitializeModuleList()
		{
			List<Type> authenticationModules = AuthenticationModulesSectionInternal.GetSection().AuthenticationModules;
			this.moduleList = new ConcurrentDictionary<string, IAuthenticationModule>();
			IAuthenticationModule moduleToRegister;
			Func<string, IAuthenticationModule, IAuthenticationModule> <>9__0;
			foreach (Type type in authenticationModules)
			{
				try
				{
					moduleToRegister = (Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[0], CultureInfo.InvariantCulture) as IAuthenticationModule);
					if (moduleToRegister != null)
					{
						string text = moduleToRegister.AuthenticationType.ToUpperInvariant();
						ConcurrentDictionary<string, IAuthenticationModule> concurrentDictionary = this.moduleList;
						string key2 = text;
						IAuthenticationModule moduleToRegister2 = moduleToRegister;
						Func<string, IAuthenticationModule, IAuthenticationModule> updateValueFactory;
						if ((updateValueFactory = <>9__0) == null)
						{
							updateValueFactory = (<>9__0 = ((string key, IAuthenticationModule value) => moduleToRegister));
						}
						concurrentDictionary.AddOrUpdate(key2, moduleToRegister2, updateValueFactory);
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000251E8 File Offset: 0x000233E8
		private void UnregisterInternal(string normalizedAuthenticationType)
		{
			IAuthenticationModule authenticationModule;
			if (!this.moduleList.TryRemove(normalizedAuthenticationType, out authenticationModule))
			{
				throw new InvalidOperationException(SR.GetString("net_authmodulenotregistered"));
			}
		}

		// Token: 0x04000C77 RID: 3191
		private PrefixLookup moduleBinding;

		// Token: 0x04000C78 RID: 3192
		private ConcurrentDictionary<string, IAuthenticationModule> moduleList;
	}
}

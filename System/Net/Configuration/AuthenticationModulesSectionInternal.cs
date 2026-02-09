using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x02000327 RID: 807
	internal sealed class AuthenticationModulesSectionInternal
	{
		// Token: 0x06001CE5 RID: 7397 RVA: 0x0008A430 File Offset: 0x00088630
		internal AuthenticationModulesSectionInternal(AuthenticationModulesSection section)
		{
			if (section.AuthenticationModules.Count > 0)
			{
				this.authenticationModules = new List<Type>(section.AuthenticationModules.Count);
				foreach (object obj in section.AuthenticationModules)
				{
					AuthenticationModuleElement authenticationModuleElement = (AuthenticationModuleElement)obj;
					Type type = null;
					try
					{
						type = Type.GetType(authenticationModuleElement.Type, true, true);
						if (!typeof(IAuthenticationModule).IsAssignableFrom(type))
						{
							throw new InvalidCastException(SR.GetString("net_invalid_cast", new object[]
							{
								type.FullName,
								"IAuthenticationModule"
							}));
						}
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						throw new ConfigurationErrorsException(SR.GetString("net_config_authenticationmodules"), ex);
					}
					this.authenticationModules.Add(type);
				}
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x0008A534 File Offset: 0x00088734
		internal List<Type> AuthenticationModules
		{
			get
			{
				List<Type> list = this.authenticationModules;
				if (list == null)
				{
					list = new List<Type>(0);
				}
				return list;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0008A554 File Offset: 0x00088754
		internal static object ClassSyncObject
		{
			get
			{
				if (AuthenticationModulesSectionInternal.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref AuthenticationModulesSectionInternal.classSyncObject, value, null);
				}
				return AuthenticationModulesSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x0008A580 File Offset: 0x00088780
		internal static AuthenticationModulesSectionInternal GetSection()
		{
			object obj = AuthenticationModulesSectionInternal.ClassSyncObject;
			AuthenticationModulesSectionInternal result;
			lock (obj)
			{
				AuthenticationModulesSection authenticationModulesSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.AuthenticationModulesSectionPath) as AuthenticationModulesSection;
				if (authenticationModulesSection == null)
				{
					result = null;
				}
				else
				{
					result = new AuthenticationModulesSectionInternal(authenticationModulesSection);
				}
			}
			return result;
		}

		// Token: 0x04001BA9 RID: 7081
		private List<Type> authenticationModules;

		// Token: 0x04001BAA RID: 7082
		private static object classSyncObject;
	}
}

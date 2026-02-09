using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security
{
	// Token: 0x020005F4 RID: 1524
	public static class Roles
	{
		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06004CE4 RID: 19684 RVA: 0x0010723C File Offset: 0x0010543C
		public static RoleProvider Provider
		{
			get
			{
				Roles.EnsureEnabled();
				if (Roles.s_Provider == null)
				{
					throw new InvalidOperationException(SR.GetString("Def_role_provider_not_found"));
				}
				return Roles.s_Provider;
			}
		}

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06004CE5 RID: 19685 RVA: 0x0010725F File Offset: 0x0010545F
		public static RoleProviderCollection Providers
		{
			get
			{
				Roles.EnsureEnabled();
				return Roles.s_Providers;
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06004CE6 RID: 19686 RVA: 0x0010726B File Offset: 0x0010546B
		public static string CookieName
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieName;
			}
		}

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06004CE7 RID: 19687 RVA: 0x00107277 File Offset: 0x00105477
		public static bool CacheRolesInCookie
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CacheRolesInCookie;
			}
		}

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06004CE8 RID: 19688 RVA: 0x00107283 File Offset: 0x00105483
		public static int CookieTimeout
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieTimeout;
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x06004CE9 RID: 19689 RVA: 0x0010728F File Offset: 0x0010548F
		public static string CookiePath
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookiePath;
			}
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06004CEA RID: 19690 RVA: 0x0010729B File Offset: 0x0010549B
		public static bool CookieRequireSSL
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieRequireSSL;
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x06004CEB RID: 19691 RVA: 0x001072A7 File Offset: 0x001054A7
		public static bool CookieSlidingExpiration
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieSlidingExpiration;
			}
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06004CEC RID: 19692 RVA: 0x001072B3 File Offset: 0x001054B3
		public static CookieProtection CookieProtectionValue
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieProtection;
			}
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06004CED RID: 19693 RVA: 0x001072BF File Offset: 0x001054BF
		public static bool CreatePersistentCookie
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CreatePersistentCookie;
			}
		}

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06004CEE RID: 19694 RVA: 0x001072CB File Offset: 0x001054CB
		public static string Domain
		{
			get
			{
				Roles.Initialize();
				return Roles.s_Domain;
			}
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06004CEF RID: 19695 RVA: 0x001072D7 File Offset: 0x001054D7
		public static int MaxCachedResults
		{
			get
			{
				Roles.Initialize();
				return Roles.s_MaxCachedResults;
			}
		}

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06004CF0 RID: 19696 RVA: 0x001072E4 File Offset: 0x001054E4
		// (set) Token: 0x06004CF1 RID: 19697 RVA: 0x00107335 File Offset: 0x00105535
		public static bool Enabled
		{
			get
			{
				if (HostingEnvironment.IsHosted && !HttpRuntime.HasAspNetHostingPermission(AspNetHostingPermissionLevel.Low))
				{
					return false;
				}
				if (!Roles.s_Initialized && !Roles.s_EnabledSet)
				{
					RoleManagerSection roleManager = RuntimeConfig.GetAppConfig().RoleManager;
					Roles.s_Enabled = roleManager.Enabled;
					Roles.s_EnabledSet = true;
				}
				return Roles.s_Enabled;
			}
			set
			{
				BuildManager.ThrowIfPreAppStartNotRunning();
				Roles.s_Enabled = value;
				Roles.s_EnabledSet = true;
			}
		}

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06004CF2 RID: 19698 RVA: 0x00107348 File Offset: 0x00105548
		// (set) Token: 0x06004CF3 RID: 19699 RVA: 0x00107354 File Offset: 0x00105554
		public static string ApplicationName
		{
			get
			{
				return Roles.Provider.ApplicationName;
			}
			set
			{
				Roles.Provider.ApplicationName = value;
			}
		}

		// Token: 0x06004CF4 RID: 19700 RVA: 0x00107364 File Offset: 0x00105564
		public static bool IsUserInRole(string username, string roleName)
		{
			if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_BEGIN, HttpContext.Current.WorkerRequest);
			}
			Roles.EnsureEnabled();
			bool flag = false;
			bool flag2 = false;
			bool result;
			try
			{
				SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
				SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
				if (username.Length < 1)
				{
					result = false;
				}
				else
				{
					IPrincipal currentUser = Roles.GetCurrentUser();
					if (currentUser != null && currentUser is RolePrincipal && ((RolePrincipal)currentUser).ProviderName == Roles.Provider.Name && StringUtil.EqualsIgnoreCase(username, currentUser.Identity.Name))
					{
						flag = currentUser.IsInRole(roleName);
					}
					else
					{
						flag = Roles.Provider.IsUserInRole(username, roleName);
					}
					result = flag;
				}
			}
			finally
			{
				if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
				{
					if (EtwTrace.IsTraceEnabled(5, 8))
					{
						string @string = SR.Resources.GetString(flag ? "Etw_Success" : "Etw_Failure", CultureInfo.InstalledUICulture);
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_IS_USER_IN_ROLE, HttpContext.Current.WorkerRequest, flag2 ? "RolePrincipal" : Roles.Provider.GetType().FullName, username, roleName, @string);
					}
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_END, HttpContext.Current.WorkerRequest, flag2 ? "RolePrincipal" : Roles.Provider.GetType().FullName, username);
				}
			}
			return result;
		}

		// Token: 0x06004CF5 RID: 19701 RVA: 0x001074E4 File Offset: 0x001056E4
		public static bool IsUserInRole(string roleName)
		{
			return Roles.IsUserInRole(Roles.GetCurrentUserName(), roleName);
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x001074F4 File Offset: 0x001056F4
		public static string[] GetRolesForUser(string username)
		{
			if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_BEGIN, HttpContext.Current.WorkerRequest);
			}
			Roles.EnsureEnabled();
			string[] array = null;
			bool flag = false;
			string[] result;
			try
			{
				SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
				if (username.Length < 1)
				{
					array = new string[0];
					result = array;
				}
				else
				{
					IPrincipal currentUser = Roles.GetCurrentUser();
					if (currentUser != null && currentUser is RolePrincipal && ((RolePrincipal)currentUser).ProviderName == Roles.Provider.Name && StringUtil.EqualsIgnoreCase(username, currentUser.Identity.Name))
					{
						array = ((RolePrincipal)currentUser).GetRoles();
						flag = true;
					}
					else
					{
						array = Roles.Provider.GetRolesForUser(username);
					}
					result = array;
				}
			}
			finally
			{
				if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
				{
					if (EtwTrace.IsTraceEnabled(5, 8))
					{
						string text = null;
						if (array != null && array.Length != 0)
						{
							text = array[0];
						}
						for (int i = 1; i < array.Length; i++)
						{
							text = text + "," + array[i];
						}
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_GET_USER_ROLES, HttpContext.Current.WorkerRequest, flag ? "RolePrincipal" : Roles.Provider.GetType().FullName, username, text, null);
					}
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_END, HttpContext.Current.WorkerRequest, flag ? "RolePrincipal" : Roles.Provider.GetType().FullName, username);
				}
			}
			return result;
		}

		// Token: 0x06004CF7 RID: 19703 RVA: 0x00107684 File Offset: 0x00105884
		public static string[] GetRolesForUser()
		{
			return Roles.GetRolesForUser(Roles.GetCurrentUserName());
		}

		// Token: 0x06004CF8 RID: 19704 RVA: 0x00107690 File Offset: 0x00105890
		public static string[] GetUsersInRole(string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			return Roles.Provider.GetUsersInRole(roleName);
		}

		// Token: 0x06004CF9 RID: 19705 RVA: 0x001076B2 File Offset: 0x001058B2
		public static void CreateRole(string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			Roles.Provider.CreateRole(roleName);
		}

		// Token: 0x06004CFA RID: 19706 RVA: 0x001076D4 File Offset: 0x001058D4
		public static bool DeleteRole(string roleName, bool throwOnPopulatedRole)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			bool result = Roles.Provider.DeleteRole(roleName, throwOnPopulatedRole);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && rolePrincipal.IsInRole(roleName))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x06004CFB RID: 19707 RVA: 0x00107758 File Offset: 0x00105958
		public static bool DeleteRole(string roleName)
		{
			return Roles.DeleteRole(roleName, true);
		}

		// Token: 0x06004CFC RID: 19708 RVA: 0x00107761 File Offset: 0x00105961
		public static bool RoleExists(string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			return Roles.Provider.RoleExists(roleName);
		}

		// Token: 0x06004CFD RID: 19709 RVA: 0x00107784 File Offset: 0x00105984
		public static void AddUserToRole(string username, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			Roles.Provider.AddUsersToRoles(new string[]
			{
				username
			}, new string[]
			{
				roleName
			});
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004CFE RID: 19710 RVA: 0x00107830 File Offset: 0x00105A30
		public static void AddUserToRoles(string username, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			Roles.Provider.AddUsersToRoles(new string[]
			{
				username
			}, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004CFF RID: 19711 RVA: 0x001078D4 File Offset: 0x00105AD4
		public static void AddUsersToRole(string[] usernames, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.AddUsersToRoles(usernames, new string[]
			{
				roleName
			});
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string s in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, s))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004D00 RID: 19712 RVA: 0x0010798C File Offset: 0x00105B8C
		public static void AddUsersToRoles(string[] usernames, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.AddUsersToRoles(usernames, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string s in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, s))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x00107A3C File Offset: 0x00105C3C
		public static void RemoveUserFromRole(string username, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			Roles.Provider.RemoveUsersFromRoles(new string[]
			{
				username
			}, new string[]
			{
				roleName
			});
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x00107AE8 File Offset: 0x00105CE8
		public static void RemoveUserFromRoles(string username, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			Roles.Provider.RemoveUsersFromRoles(new string[]
			{
				username
			}, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x00107B8C File Offset: 0x00105D8C
		public static void RemoveUsersFromRole(string[] usernames, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.RemoveUsersFromRoles(usernames, new string[]
			{
				roleName
			});
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string s in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, s))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004D04 RID: 19716 RVA: 0x00107C44 File Offset: 0x00105E44
		public static void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.RemoveUsersFromRoles(usernames, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string s in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, s))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004D05 RID: 19717 RVA: 0x00107CF4 File Offset: 0x00105EF4
		public static string[] GetAllRoles()
		{
			Roles.EnsureEnabled();
			return Roles.Provider.GetAllRoles();
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x00107D08 File Offset: 0x00105F08
		public static void DeleteCookie()
		{
			Roles.EnsureEnabled();
			if (Roles.CookieName == null || Roles.CookieName.Length < 1)
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || !httpContext.Request.Browser.Cookies)
			{
				return;
			}
			string value = string.Empty;
			if (httpContext.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
			{
				value = "NoCookie";
			}
			HttpCookie httpCookie = new HttpCookie(Roles.CookieName, value);
			httpCookie.HttpOnly = true;
			httpCookie.Path = Roles.CookiePath;
			httpCookie.Domain = Roles.Domain;
			httpCookie.Expires = new DateTime(1999, 10, 12);
			httpCookie.Secure = Roles.CookieRequireSSL;
			httpContext.Response.Cookies.RemoveCookie(Roles.CookieName);
			httpContext.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x00107DE6 File Offset: 0x00105FE6
		public static string[] FindUsersInRole(string roleName, string usernameToMatch)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			return Roles.Provider.FindUsersInRole(roleName, usernameToMatch);
		}

		// Token: 0x06004D08 RID: 19720 RVA: 0x00107E19 File Offset: 0x00106019
		private static void EnsureEnabled()
		{
			Roles.Initialize();
			if (!Roles.s_Enabled)
			{
				throw new ProviderException(SR.GetString("Roles_feature_not_enabled"));
			}
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x00107E38 File Offset: 0x00106038
		private static void Initialize()
		{
			if (Roles.s_Initialized)
			{
				if (Roles.s_InitializeException != null)
				{
					throw Roles.s_InitializeException;
				}
				if (Roles.s_InitializedDefaultProvider)
				{
					return;
				}
			}
			object obj = Roles.s_lock;
			lock (obj)
			{
				if (Roles.s_Initialized)
				{
					if (Roles.s_InitializeException != null)
					{
						throw Roles.s_InitializeException;
					}
					if (Roles.s_InitializedDefaultProvider)
					{
						return;
					}
				}
				try
				{
					if (HostingEnvironment.IsHosted)
					{
						HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
					}
					RoleManagerSection roleManager = RuntimeConfig.GetAppConfig().RoleManager;
					if (!Roles.s_EnabledSet)
					{
						Roles.s_Enabled = roleManager.Enabled;
					}
					Roles.s_CookieName = roleManager.CookieName;
					Roles.s_CacheRolesInCookie = roleManager.CacheRolesInCookie;
					Roles.s_CookieTimeout = (int)roleManager.CookieTimeout.TotalMinutes;
					Roles.s_CookiePath = roleManager.CookiePath;
					Roles.s_CookieRequireSSL = roleManager.CookieRequireSSL;
					Roles.s_CookieSlidingExpiration = roleManager.CookieSlidingExpiration;
					Roles.s_CookieProtection = roleManager.CookieProtection;
					Roles.s_Domain = roleManager.Domain;
					Roles.s_CreatePersistentCookie = roleManager.CreatePersistentCookie;
					Roles.s_MaxCachedResults = roleManager.MaxCachedResults;
					if (Roles.s_Enabled)
					{
						if (Roles.s_MaxCachedResults < 0)
						{
							throw new ProviderException(SR.GetString("Value_must_be_non_negative_integer", new object[]
							{
								"maxCachedResults"
							}));
						}
						Roles.InitializeSettings(roleManager);
						Roles.InitializeDefaultProvider(roleManager);
					}
				}
				catch (Exception ex)
				{
					Roles.s_InitializeException = ex;
				}
				Roles.s_Initialized = true;
			}
			if (Roles.s_InitializeException != null)
			{
				throw Roles.s_InitializeException;
			}
		}

		// Token: 0x06004D0A RID: 19722 RVA: 0x00107FD8 File Offset: 0x001061D8
		private static void InitializeSettings(RoleManagerSection settings)
		{
			if (!Roles.s_Initialized)
			{
				Roles.s_Providers = new RoleProviderCollection();
				if (HostingEnvironment.IsHosted)
				{
					ProvidersHelper.InstantiateProviders(settings.Providers, Roles.s_Providers, typeof(RoleProvider));
					return;
				}
				foreach (object obj in settings.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					Type type = Type.GetType(providerSettings.Type, true, true);
					if (!typeof(RoleProvider).IsAssignableFrom(type))
					{
						throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[]
						{
							typeof(RoleProvider).ToString()
						}));
					}
					RoleProvider roleProvider = (RoleProvider)Activator.CreateInstance(type);
					NameValueCollection parameters = providerSettings.Parameters;
					NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count, StringComparer.Ordinal);
					foreach (object obj2 in parameters)
					{
						string name = (string)obj2;
						nameValueCollection[name] = parameters[name];
					}
					roleProvider.Initialize(providerSettings.Name, nameValueCollection);
					Roles.s_Providers.Add(roleProvider);
				}
			}
		}

		// Token: 0x06004D0B RID: 19723 RVA: 0x00108148 File Offset: 0x00106348
		private static void InitializeDefaultProvider(RoleManagerSection settings)
		{
			bool flag = !HostingEnvironment.IsHosted || BuildManager.PreStartInitStage == PreStartInitStage.AfterPreStartInit;
			if (!Roles.s_InitializedDefaultProvider && flag)
			{
				Roles.s_Providers.SetReadOnly();
				if (settings.DefaultProvider == null)
				{
					Roles.s_InitializeException = new ProviderException(SR.GetString("Def_role_provider_not_specified"));
				}
				else
				{
					try
					{
						Roles.s_Provider = Roles.s_Providers[settings.DefaultProvider];
					}
					catch
					{
					}
				}
				if (Roles.s_Provider == null)
				{
					Roles.s_InitializeException = new ConfigurationErrorsException(SR.GetString("Def_role_provider_not_found"), settings.ElementInformation.Properties["defaultProvider"].Source, settings.ElementInformation.Properties["defaultProvider"].LineNumber);
				}
				Roles.s_InitializedDefaultProvider = true;
			}
		}

		// Token: 0x06004D0C RID: 19724 RVA: 0x00108220 File Offset: 0x00106420
		private static string GetCurrentUserName()
		{
			IPrincipal currentUser = Roles.GetCurrentUser();
			if (currentUser == null || currentUser.Identity == null)
			{
				return string.Empty;
			}
			return currentUser.Identity.Name;
		}

		// Token: 0x06004D0D RID: 19725 RVA: 0x00108250 File Offset: 0x00106450
		private static IPrincipal GetCurrentUser()
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return httpContext.User;
				}
			}
			return Thread.CurrentPrincipal;
		}

		// Token: 0x04002920 RID: 10528
		private static RoleProvider s_Provider;

		// Token: 0x04002921 RID: 10529
		private static bool s_Enabled;

		// Token: 0x04002922 RID: 10530
		private static string s_CookieName;

		// Token: 0x04002923 RID: 10531
		private static bool s_CacheRolesInCookie;

		// Token: 0x04002924 RID: 10532
		private static int s_CookieTimeout;

		// Token: 0x04002925 RID: 10533
		private static string s_CookiePath;

		// Token: 0x04002926 RID: 10534
		private static bool s_CookieRequireSSL;

		// Token: 0x04002927 RID: 10535
		private static bool s_CookieSlidingExpiration;

		// Token: 0x04002928 RID: 10536
		private static CookieProtection s_CookieProtection;

		// Token: 0x04002929 RID: 10537
		private static string s_Domain;

		// Token: 0x0400292A RID: 10538
		private static bool s_Initialized;

		// Token: 0x0400292B RID: 10539
		private static bool s_InitializedDefaultProvider;

		// Token: 0x0400292C RID: 10540
		private static bool s_EnabledSet;

		// Token: 0x0400292D RID: 10541
		private static RoleProviderCollection s_Providers;

		// Token: 0x0400292E RID: 10542
		private static Exception s_InitializeException = null;

		// Token: 0x0400292F RID: 10543
		private static bool s_CreatePersistentCookie;

		// Token: 0x04002930 RID: 10544
		private static object s_lock = new object();

		// Token: 0x04002931 RID: 10545
		private static int s_MaxCachedResults = 25;
	}
}

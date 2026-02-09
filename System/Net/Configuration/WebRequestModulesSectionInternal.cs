using System;
using System.Collections;
using System.Configuration;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x0200034D RID: 845
	internal sealed class WebRequestModulesSectionInternal
	{
		// Token: 0x06001E43 RID: 7747 RVA: 0x0008D910 File Offset: 0x0008BB10
		internal WebRequestModulesSectionInternal(WebRequestModulesSection section)
		{
			if (section.WebRequestModules.Count > 0)
			{
				this.webRequestModules = new ArrayList(section.WebRequestModules.Count);
				foreach (object obj in section.WebRequestModules)
				{
					WebRequestModuleElement webRequestModuleElement = (WebRequestModuleElement)obj;
					try
					{
						this.webRequestModules.Add(new WebRequestPrefixElement(webRequestModuleElement.Prefix, webRequestModuleElement.Type));
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						throw new ConfigurationErrorsException(SR.GetString("net_config_webrequestmodules"), ex);
					}
				}
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x0008D9D8 File Offset: 0x0008BBD8
		internal static object ClassSyncObject
		{
			get
			{
				if (WebRequestModulesSectionInternal.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref WebRequestModulesSectionInternal.classSyncObject, value, null);
				}
				return WebRequestModulesSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x0008DA04 File Offset: 0x0008BC04
		internal static WebRequestModulesSectionInternal GetSection()
		{
			object obj = WebRequestModulesSectionInternal.ClassSyncObject;
			WebRequestModulesSectionInternal result;
			lock (obj)
			{
				WebRequestModulesSection webRequestModulesSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.WebRequestModulesSectionPath) as WebRequestModulesSection;
				if (webRequestModulesSection == null)
				{
					result = null;
				}
				else
				{
					result = new WebRequestModulesSectionInternal(webRequestModulesSection);
				}
			}
			return result;
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0008DA5C File Offset: 0x0008BC5C
		internal ArrayList WebRequestModules
		{
			get
			{
				ArrayList arrayList = this.webRequestModules;
				if (arrayList == null)
				{
					arrayList = new ArrayList(0);
				}
				return arrayList;
			}
		}

		// Token: 0x04001CA1 RID: 7329
		private static object classSyncObject;

		// Token: 0x04001CA2 RID: 7330
		private ArrayList webRequestModules;
	}
}

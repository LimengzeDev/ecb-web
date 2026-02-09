using System;
using System.Web.Configuration;

namespace System.Web
{
	// Token: 0x020000F2 RID: 242
	public static class SiteMap
	{
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x000297DC File Offset: 0x000279DC
		public static SiteMapNode CurrentNode
		{
			get
			{
				return SiteMap.Provider.CurrentNode;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x000297E8 File Offset: 0x000279E8
		public static bool Enabled
		{
			get
			{
				if (!SiteMap._configEnabledEvaluated)
				{
					SiteMapSection siteMap = RuntimeConfig.GetAppConfig().SiteMap;
					SiteMap._enabled = (siteMap != null && siteMap.Enabled);
					SiteMap._configEnabledEvaluated = true;
				}
				return SiteMap._enabled;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00029823 File Offset: 0x00027A23
		public static SiteMapProvider Provider
		{
			get
			{
				SiteMap.Initialize();
				return SiteMap._provider;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x0002982F File Offset: 0x00027A2F
		public static SiteMapProviderCollection Providers
		{
			get
			{
				SiteMap.Initialize();
				return SiteMap._providers;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0002983C File Offset: 0x00027A3C
		public static SiteMapNode RootNode
		{
			get
			{
				SiteMapProvider rootProvider = SiteMap.Provider.RootProvider;
				SiteMapNode rootNode = rootProvider.RootNode;
				if (rootNode == null)
				{
					string name = rootProvider.Name;
					throw new InvalidOperationException(SR.GetString("SiteMapProvider_Invalid_RootNode", new object[]
					{
						name
					}));
				}
				return rootNode;
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000E87 RID: 3719 RVA: 0x00029880 File Offset: 0x00027A80
		// (remove) Token: 0x06000E88 RID: 3720 RVA: 0x0002988D File Offset: 0x00027A8D
		public static event SiteMapResolveEventHandler SiteMapResolve
		{
			add
			{
				SiteMap.Provider.SiteMapResolve += value;
			}
			remove
			{
				SiteMap.Provider.SiteMapResolve -= value;
			}
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0002989C File Offset: 0x00027A9C
		private static void Initialize()
		{
			if (SiteMap._providers != null)
			{
				return;
			}
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			object lockObject = SiteMap._lockObject;
			lock (lockObject)
			{
				if (SiteMap._providers == null)
				{
					SiteMapSection siteMap = RuntimeConfig.GetAppConfig().SiteMap;
					if (siteMap == null)
					{
						SiteMap._providers = new SiteMapProviderCollection();
					}
					else
					{
						if (!siteMap.Enabled)
						{
							throw new InvalidOperationException(SR.GetString("SiteMap_feature_disabled", new object[]
							{
								"system.web/siteMap"
							}));
						}
						siteMap.ValidateDefaultProvider();
						SiteMap._providers = siteMap.ProvidersInternal;
						SiteMap._provider = SiteMap._providers[siteMap.DefaultProvider];
						SiteMap._providers.SetReadOnly();
					}
				}
			}
		}

		// Token: 0x040005A1 RID: 1441
		internal const string SectionName = "system.web/siteMap";

		// Token: 0x040005A2 RID: 1442
		private static SiteMapProviderCollection _providers;

		// Token: 0x040005A3 RID: 1443
		private static SiteMapProvider _provider;

		// Token: 0x040005A4 RID: 1444
		private static object _lockObject = new object();

		// Token: 0x040005A5 RID: 1445
		private static bool _configEnabledEvaluated;

		// Token: 0x040005A6 RID: 1446
		private static bool _enabled;
	}
}

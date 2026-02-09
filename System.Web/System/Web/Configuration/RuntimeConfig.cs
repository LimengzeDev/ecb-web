using System;
using System.Collections;
using System.Configuration;
using System.Configuration.Internal;
using System.Net.Configuration;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x0200074C RID: 1868
	internal class RuntimeConfig
	{
		// Token: 0x060059F5 RID: 23029 RVA: 0x00139C5C File Offset: 0x00137E5C
		internal static RuntimeConfig GetConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				return RuntimeConfig.GetConfig(httpContext);
			}
			return RuntimeConfig.GetAppConfig();
		}

		// Token: 0x060059F6 RID: 23030 RVA: 0x00139C8B File Offset: 0x00137E8B
		internal static RuntimeConfig GetConfig(HttpContext context)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return context.GetRuntimeConfig();
		}

		// Token: 0x060059F7 RID: 23031 RVA: 0x00139CA0 File Offset: 0x00137EA0
		internal static RuntimeConfig GetConfig(HttpContext context, VirtualPath path)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return context.GetRuntimeConfig(path);
		}

		// Token: 0x060059F8 RID: 23032 RVA: 0x00139CB6 File Offset: 0x00137EB6
		internal static RuntimeConfig GetConfig(string path)
		{
			return RuntimeConfig.GetConfig(VirtualPath.CreateNonRelativeAllowNull(path));
		}

		// Token: 0x060059F9 RID: 23033 RVA: 0x00139CC3 File Offset: 0x00137EC3
		internal static RuntimeConfig GetConfig(VirtualPath path)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetVirtualPathData(path, true).RuntimeConfig;
		}

		// Token: 0x060059FA RID: 23034 RVA: 0x00139CDE File Offset: 0x00137EDE
		internal static RuntimeConfig GetAppConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetApplicationPathData().RuntimeConfig;
		}

		// Token: 0x060059FB RID: 23035 RVA: 0x00139CF7 File Offset: 0x00137EF7
		internal static RuntimeConfig GetRootWebConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetRootWebPathData().RuntimeConfig;
		}

		// Token: 0x060059FC RID: 23036 RVA: 0x00139D10 File Offset: 0x00137F10
		internal static RuntimeConfig GetMachineConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetMachinePathData().RuntimeConfig;
		}

		// Token: 0x060059FD RID: 23037 RVA: 0x00139D2C File Offset: 0x00137F2C
		internal static RuntimeConfig GetLKGConfig(HttpContext context)
		{
			RuntimeConfig runtimeConfig = null;
			bool flag = false;
			try
			{
				runtimeConfig = RuntimeConfig.GetConfig(context);
				flag = true;
			}
			catch
			{
			}
			if (!flag)
			{
				runtimeConfig = RuntimeConfig.GetLKGRuntimeConfig(context.Request.FilePathObject);
			}
			return runtimeConfig.RuntimeConfigLKG;
		}

		// Token: 0x060059FE RID: 23038 RVA: 0x00139D78 File Offset: 0x00137F78
		internal static RuntimeConfig GetAppLKGConfig()
		{
			RuntimeConfig runtimeConfig = null;
			bool flag = false;
			try
			{
				runtimeConfig = RuntimeConfig.GetAppConfig();
				flag = true;
			}
			catch
			{
			}
			if (!flag)
			{
				runtimeConfig = RuntimeConfig.GetLKGRuntimeConfig(System.Web.Hosting.HostingEnvironment.ApplicationVirtualPathObject);
			}
			return runtimeConfig.RuntimeConfigLKG;
		}

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x060059FF RID: 23039 RVA: 0x00139DBC File Offset: 0x00137FBC
		internal ConnectionStringsSection ConnectionStrings
		{
			get
			{
				return (ConnectionStringsSection)this.GetSection("connectionStrings", typeof(ConnectionStringsSection), RuntimeConfig.ResultsIndex.ConnectionStrings);
			}
		}

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x06005A00 RID: 23040 RVA: 0x00139DD9 File Offset: 0x00137FD9
		internal SmtpSection Smtp
		{
			get
			{
				return (SmtpSection)this.GetSection("system.net/mailSettings/smtp", typeof(SmtpSection));
			}
		}

		// Token: 0x17001A0A RID: 6666
		// (get) Token: 0x06005A01 RID: 23041 RVA: 0x00139DF5 File Offset: 0x00137FF5
		internal AnonymousIdentificationSection AnonymousIdentification
		{
			get
			{
				return (AnonymousIdentificationSection)this.GetSection("system.web/anonymousIdentification", typeof(AnonymousIdentificationSection));
			}
		}

		// Token: 0x17001A0B RID: 6667
		// (get) Token: 0x06005A02 RID: 23042 RVA: 0x00139E11 File Offset: 0x00138011
		internal ProtocolsSection Protocols
		{
			get
			{
				return (ProtocolsSection)this.GetSection("system.web/protocols", typeof(ProtocolsSection));
			}
		}

		// Token: 0x17001A0C RID: 6668
		// (get) Token: 0x06005A03 RID: 23043 RVA: 0x00139E2D File Offset: 0x0013802D
		internal AuthenticationSection Authentication
		{
			get
			{
				return (AuthenticationSection)this.GetSection("system.web/authentication", typeof(AuthenticationSection), RuntimeConfig.ResultsIndex.Authentication);
			}
		}

		// Token: 0x17001A0D RID: 6669
		// (get) Token: 0x06005A04 RID: 23044 RVA: 0x00139E4A File Offset: 0x0013804A
		internal AuthorizationSection Authorization
		{
			get
			{
				return (AuthorizationSection)this.GetSection("system.web/authorization", typeof(AuthorizationSection), RuntimeConfig.ResultsIndex.Authorization);
			}
		}

		// Token: 0x17001A0E RID: 6670
		// (get) Token: 0x06005A05 RID: 23045 RVA: 0x00139E67 File Offset: 0x00138067
		internal HttpCapabilitiesDefaultProvider BrowserCaps
		{
			get
			{
				return (HttpCapabilitiesDefaultProvider)this.GetHandlerSection("system.web/browserCaps", typeof(HttpCapabilitiesDefaultProvider), RuntimeConfig.ResultsIndex.BrowserCaps);
			}
		}

		// Token: 0x17001A0F RID: 6671
		// (get) Token: 0x06005A06 RID: 23046 RVA: 0x00139E84 File Offset: 0x00138084
		internal ClientTargetSection ClientTarget
		{
			get
			{
				return (ClientTargetSection)this.GetSection("system.web/clientTarget", typeof(ClientTargetSection), RuntimeConfig.ResultsIndex.ClientTarget);
			}
		}

		// Token: 0x17001A10 RID: 6672
		// (get) Token: 0x06005A07 RID: 23047 RVA: 0x00139EA1 File Offset: 0x001380A1
		internal CompilationSection Compilation
		{
			get
			{
				return (CompilationSection)this.GetSection("system.web/compilation", typeof(CompilationSection), RuntimeConfig.ResultsIndex.Compilation);
			}
		}

		// Token: 0x17001A11 RID: 6673
		// (get) Token: 0x06005A08 RID: 23048 RVA: 0x00139EBE File Offset: 0x001380BE
		internal CustomErrorsSection CustomErrors
		{
			get
			{
				return (CustomErrorsSection)this.GetSection("system.web/customErrors", typeof(CustomErrorsSection));
			}
		}

		// Token: 0x17001A12 RID: 6674
		// (get) Token: 0x06005A09 RID: 23049 RVA: 0x00139EDA File Offset: 0x001380DA
		internal GlobalizationSection Globalization
		{
			get
			{
				return (GlobalizationSection)this.GetSection("system.web/globalization", typeof(GlobalizationSection), RuntimeConfig.ResultsIndex.Globalization);
			}
		}

		// Token: 0x17001A13 RID: 6675
		// (get) Token: 0x06005A0A RID: 23050 RVA: 0x00139EF7 File Offset: 0x001380F7
		internal DeploymentSection Deployment
		{
			get
			{
				return (DeploymentSection)this.GetSection("system.web/deployment", typeof(DeploymentSection));
			}
		}

		// Token: 0x17001A14 RID: 6676
		// (get) Token: 0x06005A0B RID: 23051 RVA: 0x00139F13 File Offset: 0x00138113
		internal FullTrustAssembliesSection FullTrustAssemblies
		{
			get
			{
				return (FullTrustAssembliesSection)this.GetSection("system.web/fullTrustAssemblies", typeof(FullTrustAssembliesSection));
			}
		}

		// Token: 0x17001A15 RID: 6677
		// (get) Token: 0x06005A0C RID: 23052 RVA: 0x00139F2F File Offset: 0x0013812F
		internal HealthMonitoringSection HealthMonitoring
		{
			get
			{
				return (HealthMonitoringSection)this.GetSection("system.web/healthMonitoring", typeof(HealthMonitoringSection));
			}
		}

		// Token: 0x17001A16 RID: 6678
		// (get) Token: 0x06005A0D RID: 23053 RVA: 0x00139F4B File Offset: 0x0013814B
		internal HostingEnvironmentSection HostingEnvironment
		{
			get
			{
				return (HostingEnvironmentSection)this.GetSection("system.web/hostingEnvironment", typeof(HostingEnvironmentSection));
			}
		}

		// Token: 0x17001A17 RID: 6679
		// (get) Token: 0x06005A0E RID: 23054 RVA: 0x00139F67 File Offset: 0x00138167
		internal HttpCookiesSection HttpCookies
		{
			get
			{
				return (HttpCookiesSection)this.GetSection("system.web/httpCookies", typeof(HttpCookiesSection), RuntimeConfig.ResultsIndex.HttpCookies);
			}
		}

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x06005A0F RID: 23055 RVA: 0x00139F84 File Offset: 0x00138184
		internal HttpHandlersSection HttpHandlers
		{
			get
			{
				return (HttpHandlersSection)this.GetSection("system.web/httpHandlers", typeof(HttpHandlersSection), RuntimeConfig.ResultsIndex.HttpHandlers);
			}
		}

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x06005A10 RID: 23056 RVA: 0x00139FA2 File Offset: 0x001381A2
		internal HttpModulesSection HttpModules
		{
			get
			{
				return (HttpModulesSection)this.GetSection("system.web/httpModules", typeof(HttpModulesSection), RuntimeConfig.ResultsIndex.HttpModules);
			}
		}

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x06005A11 RID: 23057 RVA: 0x00139FC0 File Offset: 0x001381C0
		internal HttpRuntimeSection HttpRuntime
		{
			get
			{
				return (HttpRuntimeSection)this.GetSection("system.web/httpRuntime", typeof(HttpRuntimeSection), RuntimeConfig.ResultsIndex.HttpRuntime);
			}
		}

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x06005A12 RID: 23058 RVA: 0x00139FDE File Offset: 0x001381DE
		internal IdentitySection Identity
		{
			get
			{
				return (IdentitySection)this.GetSection("system.web/identity", typeof(IdentitySection), RuntimeConfig.ResultsIndex.Identity);
			}
		}

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x06005A13 RID: 23059 RVA: 0x00139FFC File Offset: 0x001381FC
		internal MachineKeySection MachineKey
		{
			get
			{
				return (MachineKeySection)this.GetSection("system.web/machineKey", typeof(MachineKeySection), RuntimeConfig.ResultsIndex.MachineKey);
			}
		}

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x06005A14 RID: 23060 RVA: 0x0013A01A File Offset: 0x0013821A
		internal MembershipSection Membership
		{
			get
			{
				return (MembershipSection)this.GetSection("system.web/membership", typeof(MembershipSection), RuntimeConfig.ResultsIndex.Membership);
			}
		}

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x06005A15 RID: 23061 RVA: 0x0013A038 File Offset: 0x00138238
		internal PagesSection Pages
		{
			get
			{
				return (PagesSection)this.GetSection("system.web/pages", typeof(PagesSection), RuntimeConfig.ResultsIndex.Pages);
			}
		}

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x06005A16 RID: 23062 RVA: 0x0013A056 File Offset: 0x00138256
		internal PartialTrustVisibleAssembliesSection PartialTrustVisibleAssemblies
		{
			get
			{
				return (PartialTrustVisibleAssembliesSection)this.GetSection("system.web/partialTrustVisibleAssemblies", typeof(PartialTrustVisibleAssembliesSection));
			}
		}

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x06005A17 RID: 23063 RVA: 0x0013A072 File Offset: 0x00138272
		internal ProcessModelSection ProcessModel
		{
			get
			{
				return (ProcessModelSection)this.GetSection("system.web/processModel", typeof(ProcessModelSection));
			}
		}

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x06005A18 RID: 23064 RVA: 0x0013A08E File Offset: 0x0013828E
		internal ProfileSection Profile
		{
			get
			{
				return (ProfileSection)this.GetSection("system.web/profile", typeof(ProfileSection), RuntimeConfig.ResultsIndex.Profile);
			}
		}

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x06005A19 RID: 23065 RVA: 0x0013A0AC File Offset: 0x001382AC
		internal RoleManagerSection RoleManager
		{
			get
			{
				return (RoleManagerSection)this.GetSection("system.web/roleManager", typeof(RoleManagerSection));
			}
		}

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x06005A1A RID: 23066 RVA: 0x0013A0C8 File Offset: 0x001382C8
		internal SecurityPolicySection SecurityPolicy
		{
			get
			{
				return (SecurityPolicySection)this.GetSection("system.web/securityPolicy", typeof(SecurityPolicySection));
			}
		}

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x06005A1B RID: 23067 RVA: 0x0013A0E4 File Offset: 0x001382E4
		internal SessionPageStateSection SessionPageState
		{
			get
			{
				return (SessionPageStateSection)this.GetSection("system.web/sessionPageState", typeof(SessionPageStateSection), RuntimeConfig.ResultsIndex.SessionPageState);
			}
		}

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x06005A1C RID: 23068 RVA: 0x0013A102 File Offset: 0x00138302
		internal SessionStateSection SessionState
		{
			get
			{
				return (SessionStateSection)this.GetSection("system.web/sessionState", typeof(SessionStateSection));
			}
		}

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x06005A1D RID: 23069 RVA: 0x0013A11E File Offset: 0x0013831E
		internal SiteMapSection SiteMap
		{
			get
			{
				return (SiteMapSection)this.GetSection("system.web/siteMap", typeof(SiteMapSection));
			}
		}

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x06005A1E RID: 23070 RVA: 0x0013A13A File Offset: 0x0013833A
		internal TraceSection Trace
		{
			get
			{
				return (TraceSection)this.GetSection("system.web/trace", typeof(TraceSection));
			}
		}

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x06005A1F RID: 23071 RVA: 0x0013A156 File Offset: 0x00138356
		internal TrustSection Trust
		{
			get
			{
				return (TrustSection)this.GetSection("system.web/trust", typeof(TrustSection));
			}
		}

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x06005A20 RID: 23072 RVA: 0x0013A172 File Offset: 0x00138372
		internal UrlMappingsSection UrlMappings
		{
			get
			{
				return (UrlMappingsSection)this.GetSection("system.web/urlMappings", typeof(UrlMappingsSection), RuntimeConfig.ResultsIndex.UrlMappings);
			}
		}

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x06005A21 RID: 23073 RVA: 0x0013A190 File Offset: 0x00138390
		internal Hashtable WebControls
		{
			get
			{
				return (Hashtable)this.GetSection("system.web/webControls", typeof(Hashtable), RuntimeConfig.ResultsIndex.WebControls);
			}
		}

		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x06005A22 RID: 23074 RVA: 0x0013A1AE File Offset: 0x001383AE
		internal WebPartsSection WebParts
		{
			get
			{
				return (WebPartsSection)this.GetSection("system.web/webParts", typeof(WebPartsSection), RuntimeConfig.ResultsIndex.WebParts);
			}
		}

		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x06005A23 RID: 23075 RVA: 0x0013A1CC File Offset: 0x001383CC
		internal XhtmlConformanceSection XhtmlConformance
		{
			get
			{
				return (XhtmlConformanceSection)this.GetSection("system.web/xhtmlConformance", typeof(XhtmlConformanceSection), RuntimeConfig.ResultsIndex.XhtmlConformance);
			}
		}

		// Token: 0x17001A2D RID: 6701
		// (get) Token: 0x06005A24 RID: 23076 RVA: 0x0013A1EA File Offset: 0x001383EA
		internal CacheSection Cache
		{
			get
			{
				return (CacheSection)this.GetSection("system.web/caching/cache", typeof(CacheSection));
			}
		}

		// Token: 0x17001A2E RID: 6702
		// (get) Token: 0x06005A25 RID: 23077 RVA: 0x0013A206 File Offset: 0x00138406
		internal OutputCacheSection OutputCache
		{
			get
			{
				return (OutputCacheSection)this.GetSection("system.web/caching/outputCache", typeof(OutputCacheSection), RuntimeConfig.ResultsIndex.OutputCache);
			}
		}

		// Token: 0x17001A2F RID: 6703
		// (get) Token: 0x06005A26 RID: 23078 RVA: 0x0013A224 File Offset: 0x00138424
		internal OutputCacheSettingsSection OutputCacheSettings
		{
			get
			{
				return (OutputCacheSettingsSection)this.GetSection("system.web/caching/outputCacheSettings", typeof(OutputCacheSettingsSection), RuntimeConfig.ResultsIndex.OutputCacheSettings);
			}
		}

		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x06005A27 RID: 23079 RVA: 0x0013A242 File Offset: 0x00138442
		internal SqlCacheDependencySection SqlCacheDependency
		{
			get
			{
				return (SqlCacheDependencySection)this.GetSection("system.web/caching/sqlCacheDependency", typeof(SqlCacheDependencySection));
			}
		}

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x06005A28 RID: 23080 RVA: 0x0013A25E File Offset: 0x0013845E
		// (set) Token: 0x06005A29 RID: 23081 RVA: 0x0013A266 File Offset: 0x00138466
		internal bool IgnoreConfigErrors { get; set; }

		// Token: 0x06005A2A RID: 23082 RVA: 0x0013A26F File Offset: 0x0013846F
		static RuntimeConfig()
		{
			RuntimeConfig.GetErrorRuntimeConfig();
		}

		// Token: 0x06005A2B RID: 23083 RVA: 0x0013A281 File Offset: 0x00138481
		internal RuntimeConfig(IInternalConfigRecord configRecord) : this(configRecord, false)
		{
		}

		// Token: 0x06005A2C RID: 23084 RVA: 0x0013A28C File Offset: 0x0013848C
		protected RuntimeConfig(IInternalConfigRecord configRecord, bool permitNull)
		{
			this._configRecord = configRecord;
			this._permitNull = permitNull;
			this._results = new object[24];
			for (int i = 0; i < this._results.Length; i++)
			{
				this._results[i] = RuntimeConfig.s_unevaluatedResult;
			}
		}

		// Token: 0x17001A32 RID: 6706
		// (get) Token: 0x06005A2D RID: 23085 RVA: 0x0013A2DC File Offset: 0x001384DC
		private RuntimeConfigLKG RuntimeConfigLKG
		{
			get
			{
				if (this._runtimeConfigLKG == null)
				{
					lock (this)
					{
						if (this._runtimeConfigLKG == null)
						{
							this._runtimeConfigLKG = new RuntimeConfigLKG(this._configRecord);
						}
					}
				}
				return this._runtimeConfigLKG;
			}
		}

		// Token: 0x17001A33 RID: 6707
		// (get) Token: 0x06005A2E RID: 23086 RVA: 0x0013A338 File Offset: 0x00138538
		internal IInternalConfigRecord ConfigRecord
		{
			get
			{
				return this._configRecord;
			}
		}

		// Token: 0x06005A2F RID: 23087 RVA: 0x0013A340 File Offset: 0x00138540
		private static RuntimeConfig GetClientRuntimeConfig()
		{
			if (RuntimeConfig.s_clientRuntimeConfig == null)
			{
				RuntimeConfig.s_clientRuntimeConfig = new ClientRuntimeConfig();
			}
			return RuntimeConfig.s_clientRuntimeConfig;
		}

		// Token: 0x06005A30 RID: 23088 RVA: 0x0013A358 File Offset: 0x00138558
		private static RuntimeConfig GetNullRuntimeConfig()
		{
			if (RuntimeConfig.s_nullRuntimeConfig == null)
			{
				RuntimeConfig.s_nullRuntimeConfig = new NullRuntimeConfig();
			}
			return RuntimeConfig.s_nullRuntimeConfig;
		}

		// Token: 0x06005A31 RID: 23089 RVA: 0x0013A370 File Offset: 0x00138570
		internal static RuntimeConfig GetErrorRuntimeConfig()
		{
			if (RuntimeConfig.s_errorRuntimeConfig == null)
			{
				RuntimeConfig.s_errorRuntimeConfig = new ErrorRuntimeConfig();
			}
			return RuntimeConfig.s_errorRuntimeConfig;
		}

		// Token: 0x06005A32 RID: 23090 RVA: 0x0013A388 File Offset: 0x00138588
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		protected virtual object GetSectionObject(string sectionName)
		{
			return this._configRecord.GetSection(sectionName);
		}

		// Token: 0x06005A33 RID: 23091 RVA: 0x0013A398 File Offset: 0x00138598
		private object GetHandlerSection(string sectionName, Type type, RuntimeConfig.ResultsIndex index)
		{
			object obj = this._results[(int)index];
			if (obj != RuntimeConfig.s_unevaluatedResult)
			{
				return obj;
			}
			obj = this.GetSectionObject(sectionName);
			if (obj != null && obj.GetType() != type)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_unable_to_get_section", new object[]
				{
					sectionName
				}));
			}
			if (index != RuntimeConfig.ResultsIndex.UNUSED)
			{
				this._results[(int)index] = obj;
			}
			return obj;
		}

		// Token: 0x06005A34 RID: 23092 RVA: 0x0013A3F8 File Offset: 0x001385F8
		private object GetSection(string sectionName, Type type)
		{
			return this.GetSection(sectionName, type, RuntimeConfig.ResultsIndex.UNUSED);
		}

		// Token: 0x06005A35 RID: 23093 RVA: 0x0013A404 File Offset: 0x00138604
		private object GetSection(string sectionName, Type type, RuntimeConfig.ResultsIndex index)
		{
			object obj = this._results[(int)index];
			if (obj != RuntimeConfig.s_unevaluatedResult)
			{
				return obj;
			}
			try
			{
				obj = this.GetSectionObject(sectionName);
			}
			catch (ConfigurationErrorsException obj2) when (this.IgnoreConfigErrors)
			{
				return null;
			}
			if (obj == null)
			{
				if (!this._permitNull)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_unable_to_get_section", new object[]
					{
						sectionName
					}));
				}
			}
			else if (obj.GetType() != type)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_unable_to_get_section", new object[]
				{
					sectionName
				}));
			}
			if (index != RuntimeConfig.ResultsIndex.UNUSED)
			{
				this._results[(int)index] = obj;
			}
			return obj;
		}

		// Token: 0x06005A36 RID: 23094 RVA: 0x0013A4B8 File Offset: 0x001386B8
		private static RuntimeConfig GetLKGRuntimeConfig(VirtualPath path)
		{
			try
			{
				path = path.Parent;
				goto IL_29;
			}
			catch
			{
				path = System.Web.Hosting.HostingEnvironment.ApplicationVirtualPathObject;
				goto IL_29;
			}
			IL_14:
			try
			{
				return RuntimeConfig.GetConfig(path);
			}
			catch
			{
				path = path.Parent;
			}
			IL_29:
			if (!(path != null))
			{
				try
				{
					return RuntimeConfig.GetRootWebConfig();
				}
				catch
				{
				}
				try
				{
					return RuntimeConfig.GetMachineConfig();
				}
				catch
				{
				}
				return RuntimeConfig.GetNullRuntimeConfig();
			}
			goto IL_14;
		}

		// Token: 0x04002FBA RID: 12218
		private static RuntimeConfig s_clientRuntimeConfig;

		// Token: 0x04002FBB RID: 12219
		private static RuntimeConfig s_nullRuntimeConfig;

		// Token: 0x04002FBC RID: 12220
		private static RuntimeConfig s_errorRuntimeConfig;

		// Token: 0x04002FBD RID: 12221
		private static object s_unevaluatedResult = new object();

		// Token: 0x04002FBE RID: 12222
		private object[] _results;

		// Token: 0x04002FBF RID: 12223
		private RuntimeConfigLKG _runtimeConfigLKG;

		// Token: 0x04002FC0 RID: 12224
		protected IInternalConfigRecord _configRecord;

		// Token: 0x04002FC1 RID: 12225
		private bool _permitNull;

		// Token: 0x02000A4B RID: 2635
		internal enum ResultsIndex
		{
			// Token: 0x04003B1D RID: 15133
			UNUSED,
			// Token: 0x04003B1E RID: 15134
			Authentication,
			// Token: 0x04003B1F RID: 15135
			Authorization,
			// Token: 0x04003B20 RID: 15136
			BrowserCaps,
			// Token: 0x04003B21 RID: 15137
			ClientTarget,
			// Token: 0x04003B22 RID: 15138
			Compilation,
			// Token: 0x04003B23 RID: 15139
			ConnectionStrings,
			// Token: 0x04003B24 RID: 15140
			Globalization,
			// Token: 0x04003B25 RID: 15141
			HttpCookies,
			// Token: 0x04003B26 RID: 15142
			HttpHandlers,
			// Token: 0x04003B27 RID: 15143
			HttpModules,
			// Token: 0x04003B28 RID: 15144
			HttpRuntime,
			// Token: 0x04003B29 RID: 15145
			Identity,
			// Token: 0x04003B2A RID: 15146
			MachineKey,
			// Token: 0x04003B2B RID: 15147
			Membership,
			// Token: 0x04003B2C RID: 15148
			OutputCache,
			// Token: 0x04003B2D RID: 15149
			OutputCacheSettings,
			// Token: 0x04003B2E RID: 15150
			Pages,
			// Token: 0x04003B2F RID: 15151
			Profile,
			// Token: 0x04003B30 RID: 15152
			SessionPageState,
			// Token: 0x04003B31 RID: 15153
			WebControls,
			// Token: 0x04003B32 RID: 15154
			WebParts,
			// Token: 0x04003B33 RID: 15155
			UrlMappings,
			// Token: 0x04003B34 RID: 15156
			XhtmlConformance,
			// Token: 0x04003B35 RID: 15157
			SIZE
		}
	}
}

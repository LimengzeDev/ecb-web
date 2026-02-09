using System;
using System.Collections;
using System.Globalization;
using System.Security;
using System.Text;
using System.Threading;
using System.Web.Caching;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	// Token: 0x020006F3 RID: 1779
	public class HttpCapabilitiesDefaultProvider : HttpCapabilitiesProvider
	{
		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x060055E4 RID: 21988 RVA: 0x0012CC2A File Offset: 0x0012AE2A
		// (set) Token: 0x060055E5 RID: 21989 RVA: 0x0012CC32 File Offset: 0x0012AE32
		public int UserAgentCacheKeyLength
		{
			get
			{
				return this._userAgentCacheKeyLength;
			}
			set
			{
				this._userAgentCacheKeyLength = value;
			}
		}

		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x060055E6 RID: 21990 RVA: 0x0012CC3B File Offset: 0x0012AE3B
		// (set) Token: 0x060055E7 RID: 21991 RVA: 0x0012CC43 File Offset: 0x0012AE43
		public Type ResultType
		{
			get
			{
				return this._resultType;
			}
			set
			{
				this._resultType = value;
			}
		}

		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x060055E8 RID: 21992 RVA: 0x0012CC4C File Offset: 0x0012AE4C
		// (set) Token: 0x060055E9 RID: 21993 RVA: 0x0012CC54 File Offset: 0x0012AE54
		public TimeSpan CacheTime
		{
			get
			{
				return this._cachetime;
			}
			set
			{
				this._cachetime = value;
			}
		}

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x060055EA RID: 21994 RVA: 0x0012CC5D File Offset: 0x0012AE5D
		// (set) Token: 0x060055EB RID: 21995 RVA: 0x0012CC65 File Offset: 0x0012AE65
		internal string BrowserCapabilitiesProviderType
		{
			get
			{
				return this._browserCapabilitiesProviderType;
			}
			set
			{
				this._browserCapabilitiesProviderType = value;
			}
		}

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x060055EC RID: 21996 RVA: 0x0012CC70 File Offset: 0x0012AE70
		// (set) Token: 0x060055ED RID: 21997 RVA: 0x0012CCB2 File Offset: 0x0012AEB2
		internal HttpCapabilitiesProvider BrowserCapabilitiesProvider
		{
			get
			{
				if (this._browserCapabilitiesProvider == null && this.BrowserCapabilitiesProviderType != null)
				{
					Type type = Type.GetType(this.BrowserCapabilitiesProviderType, true, true);
					this._browserCapabilitiesProvider = (HttpCapabilitiesProvider)Activator.CreateInstance(type);
				}
				return this._browserCapabilitiesProvider;
			}
			set
			{
				this._browserCapabilitiesProvider = value;
			}
		}

		// Token: 0x060055EE RID: 21998 RVA: 0x0012CCBC File Offset: 0x0012AEBC
		public HttpCapabilitiesDefaultProvider() : this(RuntimeConfig.GetAppConfig().BrowserCaps)
		{
			if (RuntimeConfig.GetAppConfig().BrowserCaps != null)
			{
				this._userAgentCacheKeyLength = RuntimeConfig.GetAppConfig().BrowserCaps.UserAgentCacheKeyLength;
			}
			if (this._userAgentCacheKeyLength == 0)
			{
				this._userAgentCacheKeyLength = 64;
			}
		}

		// Token: 0x060055EF RID: 21999 RVA: 0x0012CD0C File Offset: 0x0012AF0C
		public HttpCapabilitiesDefaultProvider(HttpCapabilitiesDefaultProvider parent)
		{
			this._cacheKeyPrefix = "e" + Interlocked.Increment(ref HttpCapabilitiesDefaultProvider._idCounter).ToString(CultureInfo.InvariantCulture);
			if (parent == null)
			{
				this.ClearParent();
			}
			else
			{
				this._rule = parent._rule;
				if (parent._variables == null)
				{
					this._variables = null;
				}
				else
				{
					this._variables = new Hashtable(parent._variables);
				}
				this._cachetime = parent._cachetime;
				this._resultType = parent._resultType;
			}
			this.AddDependency(string.Empty);
		}

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x060055F0 RID: 22000 RVA: 0x0012CDA2 File Offset: 0x0012AFA2
		internal BrowserCapabilitiesFactoryBase BrowserCapFactory
		{
			get
			{
				return BrowserCapabilitiesCompiler.BrowserCapabilitiesFactory;
			}
		}

		// Token: 0x060055F1 RID: 22001 RVA: 0x0012CDA9 File Offset: 0x0012AFA9
		internal void ClearParent()
		{
			this._rule = null;
			this._cachetime = TimeSpan.FromSeconds(60.0);
			this._variables = new Hashtable();
			this._resultType = typeof(HttpCapabilitiesBase);
		}

		// Token: 0x060055F2 RID: 22002 RVA: 0x0012CDE1 File Offset: 0x0012AFE1
		public void AddDependency(string variable)
		{
			if (variable.Equals("HTTP_USER_AGENT"))
			{
				variable = string.Empty;
			}
			this._variables[variable] = true;
		}

		// Token: 0x060055F3 RID: 22003 RVA: 0x0012CE09 File Offset: 0x0012B009
		public virtual void AddRuleList(ArrayList ruleList)
		{
			if (ruleList.Count == 0)
			{
				return;
			}
			if (this._rule != null)
			{
				ruleList.Insert(0, this._rule);
			}
			this._rule = new CapabilitiesSection(2, null, null, ruleList);
		}

		// Token: 0x060055F4 RID: 22004 RVA: 0x0012CE38 File Offset: 0x0012B038
		internal static string GetUserAgent(HttpRequest request)
		{
			string text;
			if (request.ClientTarget.Length > 0)
			{
				text = HttpCapabilitiesDefaultProvider.GetUserAgentFromClientTarget(request.Context.ConfigurationPath, request.ClientTarget);
			}
			else
			{
				text = request.UserAgent;
			}
			if (text != null && text.Length > 512)
			{
				text = text.Substring(0, 512);
			}
			return text;
		}

		// Token: 0x060055F5 RID: 22005 RVA: 0x0012CE94 File Offset: 0x0012B094
		internal static string GetUserAgentFromClientTarget(VirtualPath configPath, string clientTarget)
		{
			ClientTargetSection clientTarget2 = RuntimeConfig.GetConfig(configPath).ClientTarget;
			string text = null;
			if (clientTarget2.ClientTargets[clientTarget] != null)
			{
				text = clientTarget2.ClientTargets[clientTarget].UserAgent;
			}
			if (text == null)
			{
				throw new HttpException(SR.GetString("Invalid_client_target", new object[]
				{
					clientTarget
				}));
			}
			return text;
		}

		// Token: 0x060055F6 RID: 22006 RVA: 0x0012CEF0 File Offset: 0x0012B0F0
		private void CacheBrowserCapResult(ref HttpCapabilitiesBase result)
		{
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			if (result.Capabilities == null)
			{
				return;
			}
			string text = "z";
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in result.Capabilities.Keys)
			{
				string text2 = (string)obj;
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = (string)result.Capabilities[text2];
					if (text3 != null)
					{
						stringBuilder.Append(text2);
						stringBuilder.Append("$");
						stringBuilder.Append(text3);
						stringBuilder.Append("$");
					}
				}
			}
			text += stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
			HttpCapabilitiesBase httpCapabilitiesBase = internalCache.Get(text) as HttpCapabilitiesBase;
			if (httpCapabilitiesBase != null)
			{
				result = httpCapabilitiesBase;
				return;
			}
			internalCache.Insert(text, result, new CacheInsertOptions
			{
				SlidingExpiration = this._cachetime
			});
		}

		// Token: 0x060055F7 RID: 22007 RVA: 0x0012D00C File Offset: 0x0012B20C
		public override HttpBrowserCapabilities GetBrowserCapabilities(HttpRequest request)
		{
			return (HttpBrowserCapabilities)this.Evaluate(request);
		}

		// Token: 0x060055F8 RID: 22008 RVA: 0x0012D01C File Offset: 0x0012B21C
		internal HttpCapabilitiesBase Evaluate(HttpRequest request)
		{
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string userAgent = HttpCapabilitiesDefaultProvider.GetUserAgent(request);
			string text = userAgent;
			if (text != null && text.Length > this.UserAgentCacheKeyLength)
			{
				text = text.Substring(0, this.UserAgentCacheKeyLength);
			}
			bool flag = false;
			string text2 = this._cacheKeyPrefix + text;
			object obj = internalCache.Get(text2);
			HttpCapabilitiesBase httpCapabilitiesBase = obj as HttpCapabilitiesBase;
			if (httpCapabilitiesBase != null)
			{
				return httpCapabilitiesBase;
			}
			if (obj == HttpCapabilitiesDefaultProvider._disableOptimisticCachingSingleton)
			{
				flag = true;
			}
			else
			{
				httpCapabilitiesBase = this.EvaluateFinal(request, true);
				if (httpCapabilitiesBase.UseOptimizedCacheKey)
				{
					this.CacheBrowserCapResult(ref httpCapabilitiesBase);
					internalCache.Insert(text2, httpCapabilitiesBase, new CacheInsertOptions
					{
						SlidingExpiration = this._cachetime
					});
					return httpCapabilitiesBase;
				}
			}
			IDictionaryEnumerator enumerator = this._variables.GetEnumerator();
			StringBuilder stringBuilder = new StringBuilder(this._cacheKeyPrefix);
			InternalSecurityPermissions.AspNetHostingPermissionLevelLow.Assert();
			while (enumerator.MoveNext())
			{
				string text3 = (string)enumerator.Key;
				string text4;
				if (text3.Length == 0)
				{
					text4 = userAgent;
				}
				else
				{
					text4 = request.ServerVariables[text3];
				}
				if (text4 != null)
				{
					stringBuilder.Append(text4);
				}
			}
			CodeAccessPermission.RevertAssert();
			stringBuilder.Append(BrowserCapabilitiesFactoryBase.GetBrowserCapKey(this.BrowserCapFactory.InternalGetMatchedHeaders(), request));
			string key = stringBuilder.ToString();
			if (userAgent == null || flag)
			{
				httpCapabilitiesBase = (internalCache.Get(key) as HttpCapabilitiesBase);
				if (httpCapabilitiesBase != null)
				{
					return httpCapabilitiesBase;
				}
			}
			httpCapabilitiesBase = this.EvaluateFinal(request, false);
			this.CacheBrowserCapResult(ref httpCapabilitiesBase);
			internalCache.Insert(key, httpCapabilitiesBase, new CacheInsertOptions
			{
				SlidingExpiration = this._cachetime
			});
			if (text2 != null)
			{
				internalCache.Insert(text2, HttpCapabilitiesDefaultProvider._disableOptimisticCachingSingleton, new CacheInsertOptions
				{
					SlidingExpiration = this._cachetime
				});
			}
			return httpCapabilitiesBase;
		}

		// Token: 0x060055F9 RID: 22009 RVA: 0x0012D1C0 File Offset: 0x0012B3C0
		internal HttpCapabilitiesBase EvaluateFinal(HttpRequest request, bool onlyEvaluateUserAgent)
		{
			HttpBrowserCapabilities httpBrowserCapabilities = this.BrowserCapFactory.GetHttpBrowserCapabilities(request);
			CapabilitiesState capabilitiesState = new CapabilitiesState(request, httpBrowserCapabilities.Capabilities);
			if (onlyEvaluateUserAgent)
			{
				capabilitiesState.EvaluateOnlyUserAgent = true;
			}
			if (this._rule != null)
			{
				string value = httpBrowserCapabilities["isMobileDevice"];
				httpBrowserCapabilities.Capabilities["isMobileDevice"] = null;
				this._rule.Evaluate(capabilitiesState);
				string text = httpBrowserCapabilities["isMobileDevice"];
				if (text == null)
				{
					httpBrowserCapabilities.Capabilities["isMobileDevice"] = value;
				}
				else if (text.Equals("true"))
				{
					httpBrowserCapabilities.DisableOptimizedCacheKey();
				}
			}
			HttpCapabilitiesBase httpCapabilitiesBase = (HttpCapabilitiesBase)HttpRuntime.CreateNonPublicInstance(this._resultType);
			httpCapabilitiesBase.InitInternal(httpBrowserCapabilities);
			return httpCapabilitiesBase;
		}

		// Token: 0x04002D99 RID: 11673
		internal CapabilitiesRule _rule;

		// Token: 0x04002D9A RID: 11674
		internal Hashtable _variables;

		// Token: 0x04002D9B RID: 11675
		internal Type _resultType;

		// Token: 0x04002D9C RID: 11676
		internal TimeSpan _cachetime;

		// Token: 0x04002D9D RID: 11677
		internal string _cacheKeyPrefix;

		// Token: 0x04002D9E RID: 11678
		private int _userAgentCacheKeyLength;

		// Token: 0x04002D9F RID: 11679
		private static int _idCounter;

		// Token: 0x04002DA0 RID: 11680
		private const string _isMobileDeviceCapKey = "isMobileDevice";

		// Token: 0x04002DA1 RID: 11681
		private static object _disableOptimisticCachingSingleton = new object();

		// Token: 0x04002DA2 RID: 11682
		private const int _defaultUserAgentCacheKeyLength = 64;

		// Token: 0x04002DA3 RID: 11683
		private string _browserCapabilitiesProviderType;

		// Token: 0x04002DA4 RID: 11684
		private HttpCapabilitiesProvider _browserCapabilitiesProvider;
	}
}

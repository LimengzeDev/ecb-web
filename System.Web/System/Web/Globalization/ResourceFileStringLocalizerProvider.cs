using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.Globalization
{
	// Token: 0x02000695 RID: 1685
	public sealed class ResourceFileStringLocalizerProvider : IStringLocalizerProvider
	{
		// Token: 0x06005132 RID: 20786 RVA: 0x001176EC File Offset: 0x001158EC
		public string GetLocalizedString(CultureInfo culture, string name, params object[] arguments)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			string stringSafely = this.GetStringSafely(name, culture);
			if (stringSafely != null)
			{
				return string.Format(stringSafely, arguments);
			}
			return stringSafely;
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x00117728 File Offset: 0x00115928
		private string GetStringSafely(string name, CultureInfo culture)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			this.EnsureResourceManager();
			string result = null;
			if (this._resourceManager == null)
			{
				return result;
			}
			string key = string.Format("n={0}&c={1}", name, culture.Name);
			if (this._missingManifestCache.ContainsKey(key))
			{
				return result;
			}
			try
			{
				result = (string)this._resourceManager.GetObject(name, culture);
			}
			catch (Exception)
			{
				this._missingManifestCache.TryAdd(key, null);
			}
			return result;
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x001177B0 File Offset: 0x001159B0
		private ResourceManager EnsureResourceManager()
		{
			if (this._loadedResourceAssembly)
			{
				return this._resourceManager;
			}
			Assembly localResourceAssembly = this.GetLocalResourceAssembly();
			if (localResourceAssembly != null)
			{
				this._resourceManager = new ResourceManager("DataAnnotation.Localization", localResourceAssembly);
				this._resourceManager.IgnoreCase = true;
			}
			this._loadedResourceAssembly = true;
			return this._resourceManager;
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x00117808 File Offset: 0x00115A08
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private Assembly GetLocalResourceAssembly()
		{
			VirtualPath virtualDir = VirtualPath.Create(HttpRuntime.AppDomainAppVirtualPath);
			string localResourcesAssemblyName = BuildManager.GetLocalResourcesAssemblyName(virtualDir);
			BuildResult buildResultFromCache = BuildManager.GetBuildResultFromCache(localResourcesAssemblyName);
			if (buildResultFromCache != null)
			{
				return ((BuildResultCompiledAssembly)buildResultFromCache).ResultAssembly;
			}
			return null;
		}

		// Token: 0x04002AE3 RID: 10979
		private readonly ConcurrentDictionary<string, object> _missingManifestCache = new ConcurrentDictionary<string, object>();

		// Token: 0x04002AE4 RID: 10980
		private ResourceManager _resourceManager;

		// Token: 0x04002AE5 RID: 10981
		private bool _loadedResourceAssembly;

		// Token: 0x04002AE6 RID: 10982
		public const string ResourceFileName = "DataAnnotation.Localization";
	}
}

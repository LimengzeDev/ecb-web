using System;
using System.IO;
using System.Reflection;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200081F RID: 2079
	internal abstract class BuildResultCache
	{
		// Token: 0x06006378 RID: 25464 RVA: 0x0015C467 File Offset: 0x0015A667
		internal BuildResult GetBuildResult(string cacheKey)
		{
			return this.GetBuildResult(cacheKey, null, 0L, true);
		}

		// Token: 0x06006379 RID: 25465
		internal abstract BuildResult GetBuildResult(string cacheKey, VirtualPath virtualPath, long hashCode, bool ensureIsUpToDate = true);

		// Token: 0x0600637A RID: 25466 RVA: 0x0015C474 File Offset: 0x0015A674
		internal void CacheBuildResult(string cacheKey, BuildResult result, DateTime utcStart)
		{
			this.CacheBuildResult(cacheKey, result, 0L, utcStart);
		}

		// Token: 0x0600637B RID: 25467
		internal abstract void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart);

		// Token: 0x0600637C RID: 25468 RVA: 0x0015C484 File Offset: 0x0015A684
		internal static string GetAssemblyCacheKey(string assemblyPath)
		{
			string assemblyNameFromFileName = Util.GetAssemblyNameFromFileName(Path.GetFileName(assemblyPath));
			return BuildResultCache.GetAssemblyCacheKeyFromName(assemblyNameFromFileName);
		}

		// Token: 0x0600637D RID: 25469 RVA: 0x0015C4A3 File Offset: 0x0015A6A3
		internal static string GetAssemblyCacheKey(Assembly assembly)
		{
			return BuildResultCache.GetAssemblyCacheKeyFromName(assembly.GetName().Name);
		}

		// Token: 0x0600637E RID: 25470 RVA: 0x0015C4B5 File Offset: 0x0015A6B5
		internal static string GetAssemblyCacheKeyFromName(string assemblyName)
		{
			return "y" + assemblyName.ToLowerInvariant();
		}
	}
}

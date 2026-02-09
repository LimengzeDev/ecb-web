using System;

namespace System.Web.Compilation
{
	// Token: 0x02000825 RID: 2085
	internal class UpdatablePrecompilerDiskBuildResultCache : PrecompilerDiskBuildResultCache
	{
		// Token: 0x060063AD RID: 25517 RVA: 0x0015D4FC File Offset: 0x0015B6FC
		internal UpdatablePrecompilerDiskBuildResultCache(string cacheDir) : base(cacheDir)
		{
		}

		// Token: 0x060063AE RID: 25518 RVA: 0x0015D505 File Offset: 0x0015B705
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
			if (result is BuildResultCompiledTemplateType)
			{
				return;
			}
			base.CacheBuildResult(cacheKey, result, hashCode, utcStart);
		}
	}
}

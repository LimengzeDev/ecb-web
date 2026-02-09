using System;

namespace System.Web.Compilation
{
	// Token: 0x02000826 RID: 2086
	internal class PrecompiledSiteDiskBuildResultCache : PrecompBaseDiskBuildResultCache
	{
		// Token: 0x060063AF RID: 25519 RVA: 0x0015D51B File Offset: 0x0015B71B
		internal PrecompiledSiteDiskBuildResultCache(string cacheDir) : base(cacheDir)
		{
		}

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x060063B0 RID: 25520 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool PrecompilationMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060063B1 RID: 25521 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
		}

		// Token: 0x060063B2 RID: 25522 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void RemoveAssemblyAndRelatedFiles(string baseName)
		{
		}
	}
}

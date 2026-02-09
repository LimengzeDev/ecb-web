using System;

namespace System.Web.Compilation
{
	// Token: 0x02000824 RID: 2084
	internal class PrecompilerDiskBuildResultCache : PrecompBaseDiskBuildResultCache
	{
		// Token: 0x060063AC RID: 25516 RVA: 0x0015D4ED File Offset: 0x0015B6ED
		internal PrecompilerDiskBuildResultCache(string cacheDir) : base(cacheDir)
		{
			base.EnsureDiskCacheDirectoryCreated();
		}
	}
}

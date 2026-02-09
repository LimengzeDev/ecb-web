using System;

namespace System.Web.Compilation
{
	// Token: 0x0200083D RID: 2109
	[Flags]
	public enum FolderLevelBuildProviderAppliesTo
	{
		// Token: 0x040033E5 RID: 13285
		None = 0,
		// Token: 0x040033E6 RID: 13286
		Code = 1,
		// Token: 0x040033E7 RID: 13287
		WebReferences = 2,
		// Token: 0x040033E8 RID: 13288
		LocalResources = 4,
		// Token: 0x040033E9 RID: 13289
		GlobalResources = 8
	}
}

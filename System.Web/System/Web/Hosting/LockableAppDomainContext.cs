using System;

namespace System.Web.Hosting
{
	// Token: 0x020007A5 RID: 1957
	internal class LockableAppDomainContext
	{
		// Token: 0x17001B13 RID: 6931
		// (get) Token: 0x06005CC8 RID: 23752 RVA: 0x00140932 File Offset: 0x0013EB32
		// (set) Token: 0x06005CC9 RID: 23753 RVA: 0x0014093A File Offset: 0x0013EB3A
		internal HostingEnvironment HostEnv { get; set; }

		// Token: 0x17001B14 RID: 6932
		// (get) Token: 0x06005CCA RID: 23754 RVA: 0x00140943 File Offset: 0x0013EB43
		// (set) Token: 0x06005CCB RID: 23755 RVA: 0x0014094B File Offset: 0x0013EB4B
		internal string PreloadContext { get; set; }

		// Token: 0x17001B15 RID: 6933
		// (get) Token: 0x06005CCC RID: 23756 RVA: 0x00140954 File Offset: 0x0013EB54
		// (set) Token: 0x06005CCD RID: 23757 RVA: 0x0014095C File Offset: 0x0013EB5C
		internal bool RetryingPreload { get; set; }

		// Token: 0x06005CCE RID: 23758 RVA: 0x000031C1 File Offset: 0x000013C1
		internal LockableAppDomainContext()
		{
		}
	}
}

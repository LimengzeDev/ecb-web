using System;

namespace System.Security.Permissions
{
	// Token: 0x02000484 RID: 1156
	[Flags]
	[Serializable]
	public enum StorePermissionFlags
	{
		// Token: 0x0400263F RID: 9791
		NoFlags = 0,
		// Token: 0x04002640 RID: 9792
		CreateStore = 1,
		// Token: 0x04002641 RID: 9793
		DeleteStore = 2,
		// Token: 0x04002642 RID: 9794
		EnumerateStores = 4,
		// Token: 0x04002643 RID: 9795
		OpenStore = 16,
		// Token: 0x04002644 RID: 9796
		AddToStore = 32,
		// Token: 0x04002645 RID: 9797
		RemoveFromStore = 64,
		// Token: 0x04002646 RID: 9798
		EnumerateCertificates = 128,
		// Token: 0x04002647 RID: 9799
		AllFlags = 247
	}
}

using System;

namespace System.Net
{
	// Token: 0x020001CE RID: 462
	[Flags]
	internal enum ContextFlags
	{
		// Token: 0x0400148A RID: 5258
		Zero = 0,
		// Token: 0x0400148B RID: 5259
		Delegate = 1,
		// Token: 0x0400148C RID: 5260
		MutualAuth = 2,
		// Token: 0x0400148D RID: 5261
		ReplayDetect = 4,
		// Token: 0x0400148E RID: 5262
		SequenceDetect = 8,
		// Token: 0x0400148F RID: 5263
		Confidentiality = 16,
		// Token: 0x04001490 RID: 5264
		UseSessionKey = 32,
		// Token: 0x04001491 RID: 5265
		AllocateMemory = 256,
		// Token: 0x04001492 RID: 5266
		Connection = 2048,
		// Token: 0x04001493 RID: 5267
		InitExtendedError = 16384,
		// Token: 0x04001494 RID: 5268
		AcceptExtendedError = 32768,
		// Token: 0x04001495 RID: 5269
		InitStream = 32768,
		// Token: 0x04001496 RID: 5270
		AcceptStream = 65536,
		// Token: 0x04001497 RID: 5271
		InitIntegrity = 65536,
		// Token: 0x04001498 RID: 5272
		AcceptIntegrity = 131072,
		// Token: 0x04001499 RID: 5273
		InitManualCredValidation = 524288,
		// Token: 0x0400149A RID: 5274
		InitUseSuppliedCreds = 128,
		// Token: 0x0400149B RID: 5275
		InitIdentify = 131072,
		// Token: 0x0400149C RID: 5276
		AcceptIdentify = 524288,
		// Token: 0x0400149D RID: 5277
		ProxyBindings = 67108864,
		// Token: 0x0400149E RID: 5278
		AllowMissingBindings = 268435456,
		// Token: 0x0400149F RID: 5279
		UnverifiedTargetName = 536870912
	}
}

using System;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x0200001B RID: 27
	internal enum ValidationSourceFlag
	{
		// Token: 0x04000045 RID: 69
		needToValidateQueryString = 1,
		// Token: 0x04000046 RID: 70
		needToValidateForm,
		// Token: 0x04000047 RID: 71
		needToValidateCookies = 4,
		// Token: 0x04000048 RID: 72
		needToValidateHeaders = 8,
		// Token: 0x04000049 RID: 73
		needToValidateServerVariables = 16,
		// Token: 0x0400004A RID: 74
		contentEncodingResolved = 32,
		// Token: 0x0400004B RID: 75
		needToValidatePostedFiles = 64,
		// Token: 0x0400004C RID: 76
		needToValidateRawUrl = 128,
		// Token: 0x0400004D RID: 77
		needToValidatePath = 256,
		// Token: 0x0400004E RID: 78
		needToValidatePathInfo = 512,
		// Token: 0x0400004F RID: 79
		hasValidateInputBeenCalled = 32768,
		// Token: 0x04000050 RID: 80
		needToValidateCookielessHeader = 65536
	}
}

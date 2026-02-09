using System;

namespace System.Web.Configuration
{
	// Token: 0x02000745 RID: 1861
	internal enum RpcAuthent
	{
		// Token: 0x04002F8C RID: 12172
		None,
		// Token: 0x04002F8D RID: 12173
		DcePrivate,
		// Token: 0x04002F8E RID: 12174
		DcePublic,
		// Token: 0x04002F8F RID: 12175
		DecPublic = 4,
		// Token: 0x04002F90 RID: 12176
		GssNegotiate = 9,
		// Token: 0x04002F91 RID: 12177
		WinNT,
		// Token: 0x04002F92 RID: 12178
		GssSchannel = 14,
		// Token: 0x04002F93 RID: 12179
		GssKerberos = 16,
		// Token: 0x04002F94 RID: 12180
		DPA,
		// Token: 0x04002F95 RID: 12181
		MSN,
		// Token: 0x04002F96 RID: 12182
		Digest = 21,
		// Token: 0x04002F97 RID: 12183
		MQ = 100,
		// Token: 0x04002F98 RID: 12184
		Default = -1
	}
}

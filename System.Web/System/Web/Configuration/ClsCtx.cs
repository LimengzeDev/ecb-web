using System;

namespace System.Web.Configuration
{
	// Token: 0x020006BB RID: 1723
	internal enum ClsCtx
	{
		// Token: 0x04002BAA RID: 11178
		Inproc = 3,
		// Token: 0x04002BAB RID: 11179
		Server = 21,
		// Token: 0x04002BAC RID: 11180
		All = 23,
		// Token: 0x04002BAD RID: 11181
		InprocServer = 1,
		// Token: 0x04002BAE RID: 11182
		InprocHandler,
		// Token: 0x04002BAF RID: 11183
		LocalServer = 4,
		// Token: 0x04002BB0 RID: 11184
		InprocServer16 = 8,
		// Token: 0x04002BB1 RID: 11185
		RemoteServer = 16,
		// Token: 0x04002BB2 RID: 11186
		InprocHandler16 = 32,
		// Token: 0x04002BB3 RID: 11187
		InprocServerX86 = 64,
		// Token: 0x04002BB4 RID: 11188
		InprocHandlerX86 = 128,
		// Token: 0x04002BB5 RID: 11189
		EServerHandler = 256,
		// Token: 0x04002BB6 RID: 11190
		Reserved = 512,
		// Token: 0x04002BB7 RID: 11191
		NoCodeDownload = 1024,
		// Token: 0x04002BB8 RID: 11192
		NoWX86Translation = 2048,
		// Token: 0x04002BB9 RID: 11193
		NoCustomMarshal = 4096,
		// Token: 0x04002BBA RID: 11194
		EnableCodeDownload = 8192,
		// Token: 0x04002BBB RID: 11195
		NoFailureLog = 16384,
		// Token: 0x04002BBC RID: 11196
		DisableAAA = 32768,
		// Token: 0x04002BBD RID: 11197
		EnableAAA = 65536,
		// Token: 0x04002BBE RID: 11198
		FromDefaultContext = 131072
	}
}

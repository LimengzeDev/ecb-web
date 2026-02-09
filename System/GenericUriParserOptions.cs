using System;

namespace System
{
	// Token: 0x02000050 RID: 80
	[Flags]
	public enum GenericUriParserOptions
	{
		// Token: 0x040004B7 RID: 1207
		Default = 0,
		// Token: 0x040004B8 RID: 1208
		GenericAuthority = 1,
		// Token: 0x040004B9 RID: 1209
		AllowEmptyAuthority = 2,
		// Token: 0x040004BA RID: 1210
		NoUserInfo = 4,
		// Token: 0x040004BB RID: 1211
		NoPort = 8,
		// Token: 0x040004BC RID: 1212
		NoQuery = 16,
		// Token: 0x040004BD RID: 1213
		NoFragment = 32,
		// Token: 0x040004BE RID: 1214
		DontConvertPathBackslashes = 64,
		// Token: 0x040004BF RID: 1215
		DontCompressPath = 128,
		// Token: 0x040004C0 RID: 1216
		DontUnescapePathDotsAndSlashes = 256,
		// Token: 0x040004C1 RID: 1217
		Idn = 512,
		// Token: 0x040004C2 RID: 1218
		IriParsing = 1024
	}
}

using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000002 RID: 2
	internal enum BsonBinaryType : byte
	{
		// Token: 0x04000002 RID: 2
		Function = 1,
		// Token: 0x04000003 RID: 3
		Data,
		// Token: 0x04000004 RID: 4
		Uuid,
		// Token: 0x04000005 RID: 5
		Md5 = 5,
		// Token: 0x04000006 RID: 6
		UserDefined = 128
	}
}

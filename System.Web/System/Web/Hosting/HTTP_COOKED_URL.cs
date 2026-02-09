using System;

namespace System.Web.Hosting
{
	// Token: 0x02000796 RID: 1942
	internal struct HTTP_COOKED_URL
	{
		// Token: 0x040030C6 RID: 12486
		internal readonly ushort FullUrlLength;

		// Token: 0x040030C7 RID: 12487
		internal readonly ushort HostLength;

		// Token: 0x040030C8 RID: 12488
		internal readonly ushort AbsPathLength;

		// Token: 0x040030C9 RID: 12489
		internal readonly ushort QueryStringLength;

		// Token: 0x040030CA RID: 12490
		internal unsafe readonly char* pFullUrl;

		// Token: 0x040030CB RID: 12491
		internal unsafe readonly char* pHost;

		// Token: 0x040030CC RID: 12492
		internal unsafe readonly char* pAbsPath;

		// Token: 0x040030CD RID: 12493
		internal unsafe readonly char* pQueryString;
	}
}

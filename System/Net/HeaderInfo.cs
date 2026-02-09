using System;

namespace System.Net
{
	// Token: 0x020001B4 RID: 436
	internal class HeaderInfo
	{
		// Token: 0x06001129 RID: 4393 RVA: 0x0005D566 File Offset: 0x0005B766
		internal HeaderInfo(string name, bool requestRestricted, bool responseRestricted, bool multi, HeaderParser p)
		{
			this.HeaderName = name;
			this.IsRequestRestricted = requestRestricted;
			this.IsResponseRestricted = responseRestricted;
			this.Parser = p;
			this.AllowMultiValues = multi;
		}

		// Token: 0x040013F8 RID: 5112
		internal readonly bool IsRequestRestricted;

		// Token: 0x040013F9 RID: 5113
		internal readonly bool IsResponseRestricted;

		// Token: 0x040013FA RID: 5114
		internal readonly HeaderParser Parser;

		// Token: 0x040013FB RID: 5115
		internal readonly string HeaderName;

		// Token: 0x040013FC RID: 5116
		internal readonly bool AllowMultiValues;
	}
}

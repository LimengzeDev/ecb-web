using System;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x0200006A RID: 106
	internal enum ParserState
	{
		// Token: 0x04000174 RID: 372
		NeedMoreData,
		// Token: 0x04000175 RID: 373
		Done,
		// Token: 0x04000176 RID: 374
		Invalid,
		// Token: 0x04000177 RID: 375
		DataTooBig
	}
}

using System;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000042 RID: 66
	public enum MediaTypeFormatterMatchRanking
	{
		// Token: 0x040000A7 RID: 167
		None,
		// Token: 0x040000A8 RID: 168
		MatchOnCanWriteType,
		// Token: 0x040000A9 RID: 169
		MatchOnRequestAcceptHeaderLiteral,
		// Token: 0x040000AA RID: 170
		MatchOnRequestAcceptHeaderSubtypeMediaRange,
		// Token: 0x040000AB RID: 171
		MatchOnRequestAcceptHeaderAllMediaRange,
		// Token: 0x040000AC RID: 172
		MatchOnRequestWithMediaTypeMapping,
		// Token: 0x040000AD RID: 173
		MatchOnRequestMediaType
	}
}

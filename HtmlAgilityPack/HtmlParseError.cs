using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000015 RID: 21
	public class HtmlParseError
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00006757 File Offset: 0x00004957
		internal HtmlParseError(HtmlParseErrorCode code, int line, int linePosition, int streamPosition, string sourceText, string reason)
		{
			this._code = code;
			this._line = line;
			this._linePosition = linePosition;
			this._streamPosition = streamPosition;
			this._sourceText = sourceText;
			this._reason = reason;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000678C File Offset: 0x0000498C
		public HtmlParseErrorCode Code
		{
			get
			{
				return this._code;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006794 File Offset: 0x00004994
		public int Line
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000679C File Offset: 0x0000499C
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000067A4 File Offset: 0x000049A4
		public string Reason
		{
			get
			{
				return this._reason;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000067AC File Offset: 0x000049AC
		public string SourceText
		{
			get
			{
				return this._sourceText;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000067B4 File Offset: 0x000049B4
		public int StreamPosition
		{
			get
			{
				return this._streamPosition;
			}
		}

		// Token: 0x04000059 RID: 89
		private HtmlParseErrorCode _code;

		// Token: 0x0400005A RID: 90
		private int _line;

		// Token: 0x0400005B RID: 91
		private int _linePosition;

		// Token: 0x0400005C RID: 92
		private string _reason;

		// Token: 0x0400005D RID: 93
		private string _sourceText;

		// Token: 0x0400005E RID: 94
		private int _streamPosition;
	}
}

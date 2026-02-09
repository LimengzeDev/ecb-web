using System;

namespace System.Web.Compilation
{
	// Token: 0x0200082C RID: 2092
	[Serializable]
	public sealed class LinePragmaCodeInfo
	{
		// Token: 0x060063EF RID: 25583 RVA: 0x000031C1 File Offset: 0x000013C1
		public LinePragmaCodeInfo()
		{
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x0015DE88 File Offset: 0x0015C088
		public LinePragmaCodeInfo(int startLine, int startColumn, int startGeneratedColumn, int codeLength, bool isCodeNugget)
		{
			this._startLine = startLine;
			this._startColumn = startColumn;
			this._startGeneratedColumn = startGeneratedColumn;
			this._codeLength = codeLength;
			this._isCodeNugget = isCodeNugget;
		}

		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x060063F1 RID: 25585 RVA: 0x0015DEB5 File Offset: 0x0015C0B5
		public int StartLine
		{
			get
			{
				return this._startLine;
			}
		}

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x060063F2 RID: 25586 RVA: 0x0015DEBD File Offset: 0x0015C0BD
		public int StartColumn
		{
			get
			{
				return this._startColumn;
			}
		}

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x060063F3 RID: 25587 RVA: 0x0015DEC5 File Offset: 0x0015C0C5
		public int StartGeneratedColumn
		{
			get
			{
				return this._startGeneratedColumn;
			}
		}

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x060063F4 RID: 25588 RVA: 0x0015DECD File Offset: 0x0015C0CD
		public int CodeLength
		{
			get
			{
				return this._codeLength;
			}
		}

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x060063F5 RID: 25589 RVA: 0x0015DED5 File Offset: 0x0015C0D5
		public bool IsCodeNugget
		{
			get
			{
				return this._isCodeNugget;
			}
		}

		// Token: 0x040033B9 RID: 13241
		internal int _startLine;

		// Token: 0x040033BA RID: 13242
		internal int _startColumn;

		// Token: 0x040033BB RID: 13243
		internal int _startGeneratedColumn;

		// Token: 0x040033BC RID: 13244
		internal int _codeLength;

		// Token: 0x040033BD RID: 13245
		internal bool _isCodeNugget;
	}
}

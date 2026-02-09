using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000004 RID: 4
	public abstract class MixedCodeDocumentFragment
	{
		// Token: 0x06000031 RID: 49 RVA: 0x000028D8 File Offset: 0x00000AD8
		internal MixedCodeDocumentFragment(MixedCodeDocument doc, MixedCodeDocumentFragmentType type)
		{
			this.Doc = doc;
			this._type = type;
			switch (type)
			{
			case MixedCodeDocumentFragmentType.Code:
				this.Doc._codefragments.Append(this);
				break;
			case MixedCodeDocumentFragmentType.Text:
				this.Doc._textfragments.Append(this);
				break;
			}
			this.Doc._fragments.Append(this);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002972 File Offset: 0x00000B72
		public string FragmentText
		{
			get
			{
				if (this._fragmentText == null)
				{
					this._fragmentText = this.Doc._text.Substring(this.Index, this.Length);
				}
				return this.FragmentText;
			}
			internal set
			{
				this._fragmentText = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000034 RID: 52 RVA: 0x0000297B File Offset: 0x00000B7B
		public MixedCodeDocumentFragmentType FragmentType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002983 File Offset: 0x00000B83
		// (set) Token: 0x06000036 RID: 54 RVA: 0x0000298B File Offset: 0x00000B8B
		public int Line
		{
			get
			{
				return this._line;
			}
			internal set
			{
				this._line = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002994 File Offset: 0x00000B94
		public int LinePosition
		{
			get
			{
				return this._lineposition;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000299C File Offset: 0x00000B9C
		public int StreamPosition
		{
			get
			{
				return this.Index;
			}
		}

		// Token: 0x0400000C RID: 12
		internal MixedCodeDocument Doc;

		// Token: 0x0400000D RID: 13
		private string _fragmentText;

		// Token: 0x0400000E RID: 14
		internal int Index;

		// Token: 0x0400000F RID: 15
		internal int Length;

		// Token: 0x04000010 RID: 16
		private int _line;

		// Token: 0x04000011 RID: 17
		internal int _lineposition;

		// Token: 0x04000012 RID: 18
		internal MixedCodeDocumentFragmentType _type;
	}
}

using System;

namespace System.Web.UI
{
	// Token: 0x02000254 RID: 596
	internal class CodeBlockBuilder : ControlBuilder, ICodeBlockTypeAccessor
	{
		// Token: 0x06001B9B RID: 7067 RVA: 0x00057196 File Offset: 0x00055396
		internal CodeBlockBuilder(CodeBlockType blockType, string content, int lineNumber, int column, VirtualPath virtualPath, bool encode)
		{
			this._content = content;
			this._blockType = blockType;
			this._column = column;
			this.IsEncoded = encode;
			base.Line = lineNumber;
			base.VirtualPath = virtualPath;
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x000571CB File Offset: 0x000553CB
		internal CodeBlockBuilder(CodeBlockType blockType, string content, int lineNumber, int column, VirtualPath virtualPath) : this(blockType, content, lineNumber, column, virtualPath, false)
		{
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object BuildObject()
		{
			return null;
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x000571DB File Offset: 0x000553DB
		internal string Content
		{
			get
			{
				return this._content;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x000571E3 File Offset: 0x000553E3
		public CodeBlockType BlockType
		{
			get
			{
				return this._blockType;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x000571EB File Offset: 0x000553EB
		internal int Column
		{
			get
			{
				return this._column;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x000571F3 File Offset: 0x000553F3
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x000571FB File Offset: 0x000553FB
		internal bool IsEncoded { get; private set; }

		// Token: 0x040018C1 RID: 6337
		protected CodeBlockType _blockType;

		// Token: 0x040018C2 RID: 6338
		protected string _content;

		// Token: 0x040018C3 RID: 6339
		private int _column;
	}
}

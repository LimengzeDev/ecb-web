using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020000F4 RID: 244
	[Serializable]
	public class HSSFComment : HSSFTextbox, Comment
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x00013657 File Offset: 0x00011857
		public HSSFComment(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			base.ShapeType = 25;
			base.FillColor = 134217808;
			this.visible = false;
			this.author = "";
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00013686 File Offset: 0x00011886
		public HSSFComment(NoteRecord note, TextObjectRecord txo) : this(null, null)
		{
			this.txo = txo;
			this.note = note;
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0001369E File Offset: 0x0001189E
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x000136A6 File Offset: 0x000118A6
		public bool Visible
		{
			get
			{
				return this.visible;
			}
			set
			{
				if (this.note != null)
				{
					this.note.Flags = (value ? NoteRecord.NOTE_VISIBLE : NoteRecord.NOTE_HIDDEN);
				}
				this.visible = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x000136D1 File Offset: 0x000118D1
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x000136D9 File Offset: 0x000118D9
		public int Row
		{
			get
			{
				return this.row;
			}
			set
			{
				if (this.note != null)
				{
					this.note.Row = value;
				}
				this.row = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000136F6 File Offset: 0x000118F6
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x000136FE File Offset: 0x000118FE
		public int Column
		{
			get
			{
				return this.col;
			}
			set
			{
				if (this.note != null)
				{
					this.note.Column = value;
				}
				this.col = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001371B File Offset: 0x0001191B
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00013723 File Offset: 0x00011923
		public string Author
		{
			get
			{
				return this.author;
			}
			set
			{
				if (this.note != null)
				{
					this.note.Author = value;
				}
				this.author = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00013740 File Offset: 0x00011940
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00013748 File Offset: 0x00011948
		public override RichTextString String
		{
			get
			{
				return base.String;
			}
			set
			{
				if (value.NumFormattingRuns == 0)
				{
					value.ApplyFont(0);
				}
				if (this.txo != null)
				{
					this.txo.Str = value;
				}
				base.String = value;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00013774 File Offset: 0x00011974
		public NoteRecord NoteRecord
		{
			get
			{
				return this.note;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0001377C File Offset: 0x0001197C
		public TextObjectRecord TextObjectRecord
		{
			get
			{
				return this.txo;
			}
		}

		// Token: 0x0400038B RID: 907
		private bool visible;

		// Token: 0x0400038C RID: 908
		private int col;

		// Token: 0x0400038D RID: 909
		private int row;

		// Token: 0x0400038E RID: 910
		private string author;

		// Token: 0x0400038F RID: 911
		private NoteRecord note;

		// Token: 0x04000390 RID: 912
		private TextObjectRecord txo;
	}
}

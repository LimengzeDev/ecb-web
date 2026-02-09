using System;

namespace ZBPK.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class pk_xingke_config
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002894 File Offset: 0x00000A94
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002887 File Offset: 0x00000A87
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000028B8 File Offset: 0x00000AB8
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000028AC File Offset: 0x00000AAC
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000028DC File Offset: 0x00000ADC
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000028D0 File Offset: 0x00000AD0
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002900 File Offset: 0x00000B00
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000028F4 File Offset: 0x00000AF4
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002924 File Offset: 0x00000B24
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002918 File Offset: 0x00000B18
		public string GradeCode
		{
			get
			{
				return this._gradecode;
			}
			set
			{
				this._gradecode = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002948 File Offset: 0x00000B48
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000293C File Offset: 0x00000B3C
		public int? Days
		{
			get
			{
				return this._days;
			}
			set
			{
				this._days = value;
			}
		}

		// Token: 0x04000039 RID: 57
		private Guid _id;

		// Token: 0x0400003A RID: 58
		private int? _columnid;

		// Token: 0x0400003B RID: 59
		private string _columnpath;

		// Token: 0x0400003C RID: 60
		private Guid _termid;

		// Token: 0x0400003D RID: 61
		private string _gradecode;

		// Token: 0x0400003E RID: 62
		private int? _days;
	}
}

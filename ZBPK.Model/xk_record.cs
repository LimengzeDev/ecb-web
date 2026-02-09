using System;

namespace ZBPK.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class xk_record
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002B88 File Offset: 0x00000D88
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002B7B File Offset: 0x00000D7B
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002BAC File Offset: 0x00000DAC
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002BA0 File Offset: 0x00000DA0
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002BD0 File Offset: 0x00000DD0
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002BC4 File Offset: 0x00000DC4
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002BF4 File Offset: 0x00000DF4
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002BE8 File Offset: 0x00000DE8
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002C18 File Offset: 0x00000E18
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002C0C File Offset: 0x00000E0C
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002C3C File Offset: 0x00000E3C
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002C30 File Offset: 0x00000E30
		public Guid CourseId
		{
			get
			{
				return this._courseid;
			}
			set
			{
				this._courseid = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002C60 File Offset: 0x00000E60
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00002C54 File Offset: 0x00000E54
		public DateTime? SelectTime
		{
			get
			{
				return this._selecttime;
			}
			set
			{
				this._selecttime = value;
			}
		}

		// Token: 0x0400004D RID: 77
		private Guid _id;

		// Token: 0x0400004E RID: 78
		private int? _columnid;

		// Token: 0x0400004F RID: 79
		private string _columnpath;

		// Token: 0x04000050 RID: 80
		private Guid _termid;

		// Token: 0x04000051 RID: 81
		private Guid _studentid;

		// Token: 0x04000052 RID: 82
		private Guid _courseid;

		// Token: 0x04000053 RID: 83
		private DateTime? _selecttime;
	}
}

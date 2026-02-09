using System;

namespace XSBD.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class BD_StudentScore
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002B80 File Offset: 0x00000D80
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002B75 File Offset: 0x00000D75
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002BA4 File Offset: 0x00000DA4
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002B98 File Offset: 0x00000D98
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002BBC File Offset: 0x00000DBC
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002BEC File Offset: 0x00000DEC
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002BE0 File Offset: 0x00000DE0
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002C10 File Offset: 0x00000E10
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002C04 File Offset: 0x00000E04
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002C34 File Offset: 0x00000E34
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002C28 File Offset: 0x00000E28
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002C58 File Offset: 0x00000E58
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002C4C File Offset: 0x00000E4C
		public decimal? Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x04000054 RID: 84
		private Guid _id;

		// Token: 0x04000055 RID: 85
		private Guid _studentid;

		// Token: 0x04000056 RID: 86
		private int? _columnid;

		// Token: 0x04000057 RID: 87
		private string _columnpath;

		// Token: 0x04000058 RID: 88
		private string _schoolyear;

		// Token: 0x04000059 RID: 89
		private string _subjectcode;

		// Token: 0x0400005A RID: 90
		private decimal? _score;
	}
}

using System;

namespace ZBPK.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class xk_course
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002A38 File Offset: 0x00000C38
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A2B File Offset: 0x00000C2B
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A5C File Offset: 0x00000C5C
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A50 File Offset: 0x00000C50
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002A80 File Offset: 0x00000C80
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002A74 File Offset: 0x00000C74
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002AA4 File Offset: 0x00000CA4
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002A98 File Offset: 0x00000C98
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002AC8 File Offset: 0x00000CC8
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002ABC File Offset: 0x00000CBC
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002AEC File Offset: 0x00000CEC
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002AE0 File Offset: 0x00000CE0
		public string Subjects
		{
			get
			{
				return this._subjects;
			}
			set
			{
				this._subjects = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002B10 File Offset: 0x00000D10
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002B04 File Offset: 0x00000D04
		public int? MaxNum
		{
			get
			{
				return this._maxnum;
			}
			set
			{
				this._maxnum = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002B34 File Offset: 0x00000D34
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00002B28 File Offset: 0x00000D28
		public int? MinNum
		{
			get
			{
				return this._minnum;
			}
			set
			{
				this._minnum = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002B58 File Offset: 0x00000D58
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00002B4C File Offset: 0x00000D4C
		public Guid GradeId
		{
			get
			{
				return this._gradeId;
			}
			set
			{
				this._gradeId = value;
			}
		}

		// Token: 0x04000044 RID: 68
		private Guid _id;

		// Token: 0x04000045 RID: 69
		private int? _columnid;

		// Token: 0x04000046 RID: 70
		private string _columnpath;

		// Token: 0x04000047 RID: 71
		private Guid _termid;

		// Token: 0x04000048 RID: 72
		private string _name;

		// Token: 0x04000049 RID: 73
		private string _subjects;

		// Token: 0x0400004A RID: 74
		private int? _maxnum;

		// Token: 0x0400004B RID: 75
		private int? _minnum;

		// Token: 0x0400004C RID: 76
		private Guid _gradeId;
	}
}

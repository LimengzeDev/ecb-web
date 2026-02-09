using System;

namespace ZBPK.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class xk_select_config
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002C90 File Offset: 0x00000E90
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00002C83 File Offset: 0x00000E83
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

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002CB4 File Offset: 0x00000EB4
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00002CA8 File Offset: 0x00000EA8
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002CD8 File Offset: 0x00000ED8
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00002CCC File Offset: 0x00000ECC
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002CFC File Offset: 0x00000EFC
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002CF0 File Offset: 0x00000EF0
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002D20 File Offset: 0x00000F20
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002D14 File Offset: 0x00000F14
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002D44 File Offset: 0x00000F44
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002D38 File Offset: 0x00000F38
		public int? SelectNum
		{
			get
			{
				return this._selectnum;
			}
			set
			{
				this._selectnum = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002D68 File Offset: 0x00000F68
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00002D5C File Offset: 0x00000F5C
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002D8C File Offset: 0x00000F8C
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00002D80 File Offset: 0x00000F80
		public DateTime? BeginTime
		{
			get
			{
				return this._begintime;
			}
			set
			{
				this._begintime = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002DB0 File Offset: 0x00000FB0
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002DA4 File Offset: 0x00000FA4
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002DD4 File Offset: 0x00000FD4
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00002DC8 File Offset: 0x00000FC8
		public string Notice
		{
			get
			{
				return this._notice;
			}
			set
			{
				this._notice = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002DF8 File Offset: 0x00000FF8
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002DEC File Offset: 0x00000FEC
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002E1C File Offset: 0x0000101C
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002E10 File Offset: 0x00001010
		public int? RuleCode
		{
			get
			{
				return this._rulecode;
			}
			set
			{
				this._rulecode = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002E34 File Offset: 0x00001034
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00002E4C File Offset: 0x0000104C
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x04000054 RID: 84
		private Guid _id;

		// Token: 0x04000055 RID: 85
		private int? _columnid;

		// Token: 0x04000056 RID: 86
		private string _columnpath;

		// Token: 0x04000057 RID: 87
		private Guid _termid;

		// Token: 0x04000058 RID: 88
		private Guid _gradeid;

		// Token: 0x04000059 RID: 89
		private int? _selectnum;

		// Token: 0x0400005A RID: 90
		private bool _isenable;

		// Token: 0x0400005B RID: 91
		private DateTime? _begintime;

		// Token: 0x0400005C RID: 92
		private DateTime? _endtime;

		// Token: 0x0400005D RID: 93
		private string _notice;

		// Token: 0x0400005E RID: 94
		private string _subjects;

		// Token: 0x0400005F RID: 95
		private int? _rulecode;

		// Token: 0x04000060 RID: 96
		private DateTime? _createtime;
	}
}

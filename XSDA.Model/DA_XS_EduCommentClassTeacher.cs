using System;

namespace XSDA.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class DA_XS_EduCommentClassTeacher
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002507 File Offset: 0x00000707
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000024FE File Offset: 0x000006FE
		public Guid ID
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002518 File Offset: 0x00000718
		// (set) Token: 0x06000088 RID: 136 RVA: 0x0000250F File Offset: 0x0000070F
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00002529 File Offset: 0x00000729
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00002520 File Offset: 0x00000720
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000253A File Offset: 0x0000073A
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00002531 File Offset: 0x00000731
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000254B File Offset: 0x0000074B
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00002542 File Offset: 0x00000742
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000255C File Offset: 0x0000075C
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00002553 File Offset: 0x00000753
		public Guid EduRecordId
		{
			get
			{
				return this._edurecordid;
			}
			set
			{
				this._edurecordid = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000256D File Offset: 0x0000076D
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002564 File Offset: 0x00000764
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0000257E File Offset: 0x0000077E
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002575 File Offset: 0x00000775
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000258F File Offset: 0x0000078F
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002586 File Offset: 0x00000786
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000025A0 File Offset: 0x000007A0
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002597 File Offset: 0x00000797
		public Guid ItemCode
		{
			get
			{
				return this._itemcode;
			}
			set
			{
				this._itemcode = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000025B1 File Offset: 0x000007B1
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000025A8 File Offset: 0x000007A8
		public string ItemName
		{
			get
			{
				return this._itemname;
			}
			set
			{
				this._itemname = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000025C2 File Offset: 0x000007C2
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000025B9 File Offset: 0x000007B9
		public decimal? ItemValue
		{
			get
			{
				return this._itemvalue;
			}
			set
			{
				this._itemvalue = value;
			}
		}

		// Token: 0x0400003F RID: 63
		private Guid _id;

		// Token: 0x04000040 RID: 64
		private int? _schoolcolumnid;

		// Token: 0x04000041 RID: 65
		private string _schoolcolumnpath;

		// Token: 0x04000042 RID: 66
		private string _schoolyear;

		// Token: 0x04000043 RID: 67
		private Guid _termid;

		// Token: 0x04000044 RID: 68
		private Guid _edurecordid;

		// Token: 0x04000045 RID: 69
		private Guid _createuserid;

		// Token: 0x04000046 RID: 70
		private Guid _studentid;

		// Token: 0x04000047 RID: 71
		private DateTime? _createtime;

		// Token: 0x04000048 RID: 72
		private Guid _itemcode;

		// Token: 0x04000049 RID: 73
		private string _itemname;

		// Token: 0x0400004A RID: 74
		private decimal? _itemvalue;
	}
}

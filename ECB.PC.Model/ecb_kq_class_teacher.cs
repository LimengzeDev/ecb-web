using System;

namespace ECB.PC.Model
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class ecb_kq_class_teacher
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00006D20 File Offset: 0x00004F20
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00006D14 File Offset: 0x00004F14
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

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00006D44 File Offset: 0x00004F44
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00006D38 File Offset: 0x00004F38
		public int ColumnId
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

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00006D68 File Offset: 0x00004F68
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00006D5C File Offset: 0x00004F5C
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

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00006D8C File Offset: 0x00004F8C
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00006D80 File Offset: 0x00004F80
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00006DB0 File Offset: 0x00004FB0
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00006DA4 File Offset: 0x00004FA4
		public DateTime? SignTime
		{
			get
			{
				return this._signtime;
			}
			set
			{
				this._signtime = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00006DD4 File Offset: 0x00004FD4
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x00006DC8 File Offset: 0x00004FC8
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00006DF8 File Offset: 0x00004FF8
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00006DEC File Offset: 0x00004FEC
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00006E1C File Offset: 0x0000501C
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00006E10 File Offset: 0x00005010
		public int Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00006E40 File Offset: 0x00005040
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x00006E34 File Offset: 0x00005034
		public int IsSubstitute
		{
			get
			{
				return this._issubstitute;
			}
			set
			{
				this._issubstitute = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00006E58 File Offset: 0x00005058
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00006E70 File Offset: 0x00005070
		public int ClassNum
		{
			get
			{
				return this._classnum;
			}
			set
			{
				this._classnum = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00006E84 File Offset: 0x00005084
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x00006E7A File Offset: 0x0000507A
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x04000231 RID: 561
		private Guid _id;

		// Token: 0x04000232 RID: 562
		private int _columnid;

		// Token: 0x04000233 RID: 563
		private string _columnpath;

		// Token: 0x04000234 RID: 564
		private Guid _userid;

		// Token: 0x04000235 RID: 565
		private DateTime? _signtime;

		// Token: 0x04000236 RID: 566
		private Guid _classid;

		// Token: 0x04000237 RID: 567
		private string _subjectcode;

		// Token: 0x04000238 RID: 568
		private int _status;

		// Token: 0x04000239 RID: 569
		private int _issubstitute;

		// Token: 0x0400023A RID: 570
		private int _classnum;

		// Token: 0x0400023B RID: 571
		public string Photo;

		// Token: 0x0400023C RID: 572
		public Guid _placeid;
	}
}

using System;

namespace ECB.PC.Model
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class ecb_kq_class_student
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00006BBC File Offset: 0x00004DBC
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00006BB0 File Offset: 0x00004DB0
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

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00006BE0 File Offset: 0x00004DE0
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00006BD4 File Offset: 0x00004DD4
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

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00006C04 File Offset: 0x00004E04
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00006BF8 File Offset: 0x00004DF8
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

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00006C28 File Offset: 0x00004E28
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00006C1C File Offset: 0x00004E1C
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

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00006C4C File Offset: 0x00004E4C
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00006C40 File Offset: 0x00004E40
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

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00006C70 File Offset: 0x00004E70
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00006C64 File Offset: 0x00004E64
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

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00006C94 File Offset: 0x00004E94
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00006C88 File Offset: 0x00004E88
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

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00006CB8 File Offset: 0x00004EB8
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00006CAC File Offset: 0x00004EAC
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

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00006CD0 File Offset: 0x00004ED0
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00006CE8 File Offset: 0x00004EE8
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

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00006CFC File Offset: 0x00004EFC
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00006CF2 File Offset: 0x00004EF2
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

		// Token: 0x04000226 RID: 550
		private Guid _id;

		// Token: 0x04000227 RID: 551
		private int _columnid;

		// Token: 0x04000228 RID: 552
		private string _columnpath;

		// Token: 0x04000229 RID: 553
		private Guid _userid;

		// Token: 0x0400022A RID: 554
		private DateTime? _signtime;

		// Token: 0x0400022B RID: 555
		private Guid _classid;

		// Token: 0x0400022C RID: 556
		private string _subjectcode;

		// Token: 0x0400022D RID: 557
		private int _status;

		// Token: 0x0400022E RID: 558
		private int _classnum;

		// Token: 0x0400022F RID: 559
		public string Photo;

		// Token: 0x04000230 RID: 560
		public Guid _placeid;
	}
}

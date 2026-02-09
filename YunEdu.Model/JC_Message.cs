using System;

namespace YunEdu.Model
{
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class JC_Message
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00004431 File Offset: 0x00003431
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x00004428 File Offset: 0x00003428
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

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00004442 File Offset: 0x00003442
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x00004439 File Offset: 0x00003439
		public int? ColumnID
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

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00004453 File Offset: 0x00003453
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0000444A File Offset: 0x0000344A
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

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00004464 File Offset: 0x00003464
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0000445B File Offset: 0x0000345B
		public Guid RoleId
		{
			get
			{
				return this._roleid;
			}
			set
			{
				this._roleid = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00004475 File Offset: 0x00003475
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0000446C File Offset: 0x0000346C
		public string MessageType
		{
			get
			{
				return this._messagetype;
			}
			set
			{
				this._messagetype = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00004486 File Offset: 0x00003486
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0000447D File Offset: 0x0000347D
		public string ContentId
		{
			get
			{
				return this._contentid;
			}
			set
			{
				this._contentid = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00004497 File Offset: 0x00003497
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0000448E File Offset: 0x0000348E
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000044A8 File Offset: 0x000034A8
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0000449F File Offset: 0x0000349F
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x000044B9 File Offset: 0x000034B9
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x000044B0 File Offset: 0x000034B0
		public int? MessageLevel
		{
			get
			{
				return this._messagelevel;
			}
			set
			{
				this._messagelevel = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x000044CA File Offset: 0x000034CA
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x000044C1 File Offset: 0x000034C1
		public int? SendType
		{
			get
			{
				return this._sendtype;
			}
			set
			{
				this._sendtype = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x000044DB File Offset: 0x000034DB
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x000044D2 File Offset: 0x000034D2
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x000044EC File Offset: 0x000034EC
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x000044E3 File Offset: 0x000034E3
		public bool IsRevoke
		{
			get
			{
				return this._isrevoke;
			}
			set
			{
				this._isrevoke = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x000044FD File Offset: 0x000034FD
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x000044F4 File Offset: 0x000034F4
		public DateTime? RevokeDate
		{
			get
			{
				return this._revokedate;
			}
			set
			{
				this._revokedate = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000450E File Offset: 0x0000350E
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00004505 File Offset: 0x00003505
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000451F File Offset: 0x0000351F
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00004516 File Offset: 0x00003516
		public DateTime? DeleteDate
		{
			get
			{
				return this._deletedate;
			}
			set
			{
				this._deletedate = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00004527 File Offset: 0x00003527
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0000452F File Offset: 0x0000352F
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x04000211 RID: 529
		private Guid _id;

		// Token: 0x04000212 RID: 530
		private int? _columnid;

		// Token: 0x04000213 RID: 531
		private string _columnpath;

		// Token: 0x04000214 RID: 532
		private Guid _roleid;

		// Token: 0x04000215 RID: 533
		private string _messagetype;

		// Token: 0x04000216 RID: 534
		private string _contentid;

		// Token: 0x04000217 RID: 535
		private string _title;

		// Token: 0x04000218 RID: 536
		private string _content;

		// Token: 0x04000219 RID: 537
		private int? _messagelevel;

		// Token: 0x0400021A RID: 538
		private int? _sendtype;

		// Token: 0x0400021B RID: 539
		private DateTime? _createdate;

		// Token: 0x0400021C RID: 540
		private bool _isrevoke;

		// Token: 0x0400021D RID: 541
		private DateTime? _revokedate;

		// Token: 0x0400021E RID: 542
		private bool _isdelete;

		// Token: 0x0400021F RID: 543
		private DateTime? _deletedate;

		// Token: 0x04000220 RID: 544
		private string _schoolYear;
	}
}

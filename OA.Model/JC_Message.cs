using System;

namespace OA.Model
{
	// Token: 0x02000034 RID: 52
	[Serializable]
	public class JC_Message
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000047F2 File Offset: 0x000029F2
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x000047E9 File Offset: 0x000029E9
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

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00004803 File Offset: 0x00002A03
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x000047FA File Offset: 0x000029FA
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00004814 File Offset: 0x00002A14
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0000480B File Offset: 0x00002A0B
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

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00004825 File Offset: 0x00002A25
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0000481C File Offset: 0x00002A1C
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

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00004836 File Offset: 0x00002A36
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0000482D File Offset: 0x00002A2D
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

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00004847 File Offset: 0x00002A47
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0000483E File Offset: 0x00002A3E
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

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00004858 File Offset: 0x00002A58
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0000484F File Offset: 0x00002A4F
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

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00004869 File Offset: 0x00002A69
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x00004860 File Offset: 0x00002A60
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

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000487A File Offset: 0x00002A7A
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x00004871 File Offset: 0x00002A71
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

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000488B File Offset: 0x00002A8B
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00004882 File Offset: 0x00002A82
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

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000489C File Offset: 0x00002A9C
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00004893 File Offset: 0x00002A93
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

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x000048AD File Offset: 0x00002AAD
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x000048A4 File Offset: 0x00002AA4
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

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x000048BE File Offset: 0x00002ABE
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x000048B5 File Offset: 0x00002AB5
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

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x000048CF File Offset: 0x00002ACF
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x000048C6 File Offset: 0x00002AC6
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

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x000048E0 File Offset: 0x00002AE0
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x000048D7 File Offset: 0x00002AD7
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x000048E8 File Offset: 0x00002AE8
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x000048F0 File Offset: 0x00002AF0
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

		// Token: 0x04000237 RID: 567
		private Guid _id;

		// Token: 0x04000238 RID: 568
		private int? _columnid;

		// Token: 0x04000239 RID: 569
		private string _columnpath;

		// Token: 0x0400023A RID: 570
		private Guid _roleid;

		// Token: 0x0400023B RID: 571
		private string _messagetype;

		// Token: 0x0400023C RID: 572
		private string _contentid;

		// Token: 0x0400023D RID: 573
		private string _title;

		// Token: 0x0400023E RID: 574
		private string _content;

		// Token: 0x0400023F RID: 575
		private int? _messagelevel;

		// Token: 0x04000240 RID: 576
		private int? _sendtype;

		// Token: 0x04000241 RID: 577
		private DateTime? _createdate;

		// Token: 0x04000242 RID: 578
		private bool _isrevoke;

		// Token: 0x04000243 RID: 579
		private DateTime? _revokedate;

		// Token: 0x04000244 RID: 580
		private bool _isdelete;

		// Token: 0x04000245 RID: 581
		private DateTime? _deletedate;

		// Token: 0x04000246 RID: 582
		private string _schoolYear;
	}
}

using System;

namespace OA.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class OA_Finance_Travels
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002D82 File Offset: 0x00000F82
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00002D79 File Offset: 0x00000F79
		public int TravelID
		{
			get
			{
				return this._travelid;
			}
			set
			{
				this._travelid = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00002D93 File Offset: 0x00000F93
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00002D8A File Offset: 0x00000F8A
		public string TravelNo
		{
			get
			{
				return this._travelno;
			}
			set
			{
				this._travelno = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00002DA4 File Offset: 0x00000FA4
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00002D9B File Offset: 0x00000F9B
		public string TravelName
		{
			get
			{
				return this._travelname;
			}
			set
			{
				this._travelname = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00002DB5 File Offset: 0x00000FB5
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00002DAC File Offset: 0x00000FAC
		public Guid UserID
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

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002DC6 File Offset: 0x00000FC6
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00002DBD File Offset: 0x00000FBD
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

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002DD7 File Offset: 0x00000FD7
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00002DCE File Offset: 0x00000FCE
		public string ReMark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00002DE8 File Offset: 0x00000FE8
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00002DDF File Offset: 0x00000FDF
		public decimal? TotalMoney
		{
			get
			{
				return this._totalmoney;
			}
			set
			{
				this._totalmoney = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00002DF9 File Offset: 0x00000FF9
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00002DF0 File Offset: 0x00000FF0
		public bool IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002E0A File Offset: 0x0000100A
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00002E01 File Offset: 0x00001001
		public Guid CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00002E1B File Offset: 0x0000101B
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00002E12 File Offset: 0x00001012
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00002E2C File Offset: 0x0000102C
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00002E23 File Offset: 0x00001023
		public string CheckMark
		{
			get
			{
				return this._checkmark;
			}
			set
			{
				this._checkmark = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00002E3D File Offset: 0x0000103D
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00002E34 File Offset: 0x00001034
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00002E4E File Offset: 0x0000104E
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00002E45 File Offset: 0x00001045
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00002E5F File Offset: 0x0000105F
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00002E56 File Offset: 0x00001056
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x040000BB RID: 187
		private int _travelid;

		// Token: 0x040000BC RID: 188
		private string _travelno;

		// Token: 0x040000BD RID: 189
		private string _travelname;

		// Token: 0x040000BE RID: 190
		private Guid _userid;

		// Token: 0x040000BF RID: 191
		private DateTime? _createtime;

		// Token: 0x040000C0 RID: 192
		private string _remark;

		// Token: 0x040000C1 RID: 193
		private decimal? _totalmoney;

		// Token: 0x040000C2 RID: 194
		private bool _ischecked;

		// Token: 0x040000C3 RID: 195
		private Guid _checkuser;

		// Token: 0x040000C4 RID: 196
		private DateTime? _checktime;

		// Token: 0x040000C5 RID: 197
		private string _checkmark;

		// Token: 0x040000C6 RID: 198
		private bool _isover;

		// Token: 0x040000C7 RID: 199
		private int? _areaid;

		// Token: 0x040000C8 RID: 200
		private string _areapath;
	}
}

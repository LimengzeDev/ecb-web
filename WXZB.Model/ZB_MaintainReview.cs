using System;

namespace WXZB.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class ZB_MaintainReview
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000035B0 File Offset: 0x000017B0
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000035A3 File Offset: 0x000017A3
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000035D4 File Offset: 0x000017D4
		// (set) Token: 0x06000139 RID: 313 RVA: 0x000035C8 File Offset: 0x000017C8
		public Guid MaintainId
		{
			get
			{
				return this._maintainid;
			}
			set
			{
				this._maintainid = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000035F8 File Offset: 0x000017F8
		// (set) Token: 0x0600013B RID: 315 RVA: 0x000035EC File Offset: 0x000017EC
		public string XianXiang
		{
			get
			{
				return this._xianxiang;
			}
			set
			{
				this._xianxiang = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000361C File Offset: 0x0000181C
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00003610 File Offset: 0x00001810
		public string PanDuan
		{
			get
			{
				return this._panduan;
			}
			set
			{
				this._panduan = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00003640 File Offset: 0x00001840
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00003634 File Offset: 0x00001834
		public string JiQiao
		{
			get
			{
				return this._jiqiao;
			}
			set
			{
				this._jiqiao = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00003664 File Offset: 0x00001864
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00003658 File Offset: 0x00001858
		public string ChangShi
		{
			get
			{
				return this._changshi;
			}
			set
			{
				this._changshi = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00003688 File Offset: 0x00001888
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0000367C File Offset: 0x0000187C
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000036AC File Offset: 0x000018AC
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000036A0 File Offset: 0x000018A0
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000036C4 File Offset: 0x000018C4
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000036DC File Offset: 0x000018DC
		public bool IsWrite
		{
			get
			{
				return this._iswrite;
			}
			set
			{
				this._iswrite = value;
			}
		}

		// Token: 0x04000095 RID: 149
		private Guid _id;

		// Token: 0x04000096 RID: 150
		private Guid _maintainid;

		// Token: 0x04000097 RID: 151
		private string _xianxiang;

		// Token: 0x04000098 RID: 152
		private string _panduan;

		// Token: 0x04000099 RID: 153
		private string _jiqiao;

		// Token: 0x0400009A RID: 154
		private string _changshi;

		// Token: 0x0400009B RID: 155
		private Guid _createuserid;

		// Token: 0x0400009C RID: 156
		private DateTime? _createtime;

		// Token: 0x0400009D RID: 157
		private bool _iswrite;
	}
}

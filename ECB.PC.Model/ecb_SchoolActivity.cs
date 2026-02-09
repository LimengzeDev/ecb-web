using System;

namespace ECB.PC.Model
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public class ecb_SchoolActivity
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00005B48 File Offset: 0x00003D48
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00005B3C File Offset: 0x00003D3C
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

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00005B6C File Offset: 0x00003D6C
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00005B60 File Offset: 0x00003D60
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

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00005B90 File Offset: 0x00003D90
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00005B84 File Offset: 0x00003D84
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

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00005BB4 File Offset: 0x00003DB4
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00005BA8 File Offset: 0x00003DA8
		public string ImgPath
		{
			get
			{
				return this._imgpath;
			}
			set
			{
				this._imgpath = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00005BD8 File Offset: 0x00003DD8
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00005BCC File Offset: 0x00003DCC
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

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00005BFC File Offset: 0x00003DFC
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00005BF0 File Offset: 0x00003DF0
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

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00005C20 File Offset: 0x00003E20
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00005C14 File Offset: 0x00003E14
		public DateTime CreateTime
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

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00005C44 File Offset: 0x00003E44
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00005C38 File Offset: 0x00003E38
		public int IsEnable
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

		// Token: 0x040001B1 RID: 433
		private Guid _id;

		// Token: 0x040001B2 RID: 434
		private int _columnid;

		// Token: 0x040001B3 RID: 435
		private string _columnpath;

		// Token: 0x040001B4 RID: 436
		private string _imgpath;

		// Token: 0x040001B5 RID: 437
		private string _title;

		// Token: 0x040001B6 RID: 438
		private Guid _createuserid;

		// Token: 0x040001B7 RID: 439
		private DateTime _createtime;

		// Token: 0x040001B8 RID: 440
		private int _isenable;
	}
}

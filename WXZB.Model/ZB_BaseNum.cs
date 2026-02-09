using System;

namespace WXZB.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class ZB_BaseNum
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000024 RID: 36 RVA: 0x0000228C File Offset: 0x0000048C
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002281 File Offset: 0x00000481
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022B0 File Offset: 0x000004B0
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022A4 File Offset: 0x000004A4
		public Guid ConfigId
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022D4 File Offset: 0x000004D4
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022C8 File Offset: 0x000004C8
		public int? TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000022F8 File Offset: 0x000004F8
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000022EC File Offset: 0x000004EC
		public int? Count
		{
			get
			{
				return this._count;
			}
			set
			{
				this._count = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000231C File Offset: 0x0000051C
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002310 File Offset: 0x00000510
		public bool IsCustom
		{
			get
			{
				return this._iscustom;
			}
			set
			{
				this._iscustom = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002340 File Offset: 0x00000540
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002334 File Offset: 0x00000534
		public string CustomContent
		{
			get
			{
				return this._customcontent;
			}
			set
			{
				this._customcontent = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002358 File Offset: 0x00000558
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x06000031 RID: 49 RVA: 0x0000237C File Offset: 0x0000057C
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

		// Token: 0x04000010 RID: 16
		private Guid _id;

		// Token: 0x04000011 RID: 17
		private Guid _configid;

		// Token: 0x04000012 RID: 18
		private int? _typeid;

		// Token: 0x04000013 RID: 19
		private int? _count;

		// Token: 0x04000014 RID: 20
		private bool _iscustom;

		// Token: 0x04000015 RID: 21
		private string _customcontent;

		// Token: 0x04000016 RID: 22
		private Guid _userid;

		// Token: 0x04000017 RID: 23
		private DateTime? _createdate;
	}
}

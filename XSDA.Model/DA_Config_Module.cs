using System;

namespace XSDA.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class DA_Config_Module
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002157 File Offset: 0x00000357
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000214E File Offset: 0x0000034E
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002168 File Offset: 0x00000368
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000215F File Offset: 0x0000035F
		public string ItemText
		{
			get
			{
				return this._itemtext;
			}
			set
			{
				this._itemtext = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002179 File Offset: 0x00000379
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002170 File Offset: 0x00000370
		public string ItemValue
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002181 File Offset: 0x00000381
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000219B File Offset: 0x0000039B
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002192 File Offset: 0x00000392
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021A3 File Offset: 0x000003A3
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000021BD File Offset: 0x000003BD
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021B4 File Offset: 0x000003B4
		public Guid ModifyUserId
		{
			get
			{
				return this._modifyuserid;
			}
			set
			{
				this._modifyuserid = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021CE File Offset: 0x000003CE
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000021C5 File Offset: 0x000003C5
		public DateTime? ModifyTime
		{
			get
			{
				return this._modifytime;
			}
			set
			{
				this._modifytime = value;
			}
		}

		// Token: 0x0400000F RID: 15
		private Guid _id;

		// Token: 0x04000010 RID: 16
		private string _itemtext;

		// Token: 0x04000011 RID: 17
		private string _itemvalue;

		// Token: 0x04000012 RID: 18
		private int? _schoolcolumnid;

		// Token: 0x04000013 RID: 19
		private string _schoolcolumnpath;

		// Token: 0x04000014 RID: 20
		private int? _orderid;

		// Token: 0x04000015 RID: 21
		private Guid _modifyuserid;

		// Token: 0x04000016 RID: 22
		private DateTime? _modifytime;
	}
}

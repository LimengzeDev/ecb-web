using System;

namespace OA.Model
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class OA_Goods_StorageType
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x000046C1 File Offset: 0x000028C1
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x000046B8 File Offset: 0x000028B8
		public int StorageTypeID
		{
			get
			{
				return this._storagetypeid;
			}
			set
			{
				this._storagetypeid = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x000046D2 File Offset: 0x000028D2
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x000046C9 File Offset: 0x000028C9
		public string StorTypeName
		{
			get
			{
				return this._stortypename;
			}
			set
			{
				this._stortypename = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000046E3 File Offset: 0x000028E3
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x000046DA File Offset: 0x000028DA
		public string StorModule
		{
			get
			{
				return this._stormodule;
			}
			set
			{
				this._stormodule = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000046F4 File Offset: 0x000028F4
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x000046EB File Offset: 0x000028EB
		public bool IsUsed
		{
			get
			{
				return this._isused;
			}
			set
			{
				this._isused = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00004705 File Offset: 0x00002905
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x000046FC File Offset: 0x000028FC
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

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00004716 File Offset: 0x00002916
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x0000470D File Offset: 0x0000290D
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x04000226 RID: 550
		private int _storagetypeid;

		// Token: 0x04000227 RID: 551
		private string _stortypename;

		// Token: 0x04000228 RID: 552
		private string _stormodule;

		// Token: 0x04000229 RID: 553
		private bool _isused;

		// Token: 0x0400022A RID: 554
		private DateTime? _createtime;

		// Token: 0x0400022B RID: 555
		private Guid _createuser;
	}
}

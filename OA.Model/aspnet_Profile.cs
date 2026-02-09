using System;

namespace OA.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class aspnet_Profile
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000248C File Offset: 0x0000068C
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00002483 File Offset: 0x00000683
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000249D File Offset: 0x0000069D
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002494 File Offset: 0x00000694
		public string PropertyNames
		{
			get
			{
				return this._propertynames;
			}
			set
			{
				this._propertynames = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000024AE File Offset: 0x000006AE
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000024A5 File Offset: 0x000006A5
		public string PropertyValuesString
		{
			get
			{
				return this._propertyvaluesstring;
			}
			set
			{
				this._propertyvaluesstring = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000024BF File Offset: 0x000006BF
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000024B6 File Offset: 0x000006B6
		public byte[] PropertyValuesBinary
		{
			get
			{
				return this._propertyvaluesbinary;
			}
			set
			{
				this._propertyvaluesbinary = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000024D0 File Offset: 0x000006D0
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000024C7 File Offset: 0x000006C7
		public DateTime LastUpdatedDate
		{
			get
			{
				return this._lastupdateddate;
			}
			set
			{
				this._lastupdateddate = value;
			}
		}

		// Token: 0x0400003B RID: 59
		private Guid _userid;

		// Token: 0x0400003C RID: 60
		private string _propertynames;

		// Token: 0x0400003D RID: 61
		private string _propertyvaluesstring;

		// Token: 0x0400003E RID: 62
		private byte[] _propertyvaluesbinary;

		// Token: 0x0400003F RID: 63
		private DateTime _lastupdateddate;
	}
}

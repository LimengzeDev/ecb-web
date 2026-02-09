using System;

namespace YunEdu.Model
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public class aspnet_Profile
	{
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x000094F8 File Offset: 0x000084F8
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x000094EF File Offset: 0x000084EF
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

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00009509 File Offset: 0x00008509
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00009500 File Offset: 0x00008500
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

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0000951A File Offset: 0x0000851A
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x00009511 File Offset: 0x00008511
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

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0000952B File Offset: 0x0000852B
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x00009522 File Offset: 0x00008522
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

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0000953C File Offset: 0x0000853C
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x00009533 File Offset: 0x00008533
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

		// Token: 0x040006B3 RID: 1715
		private Guid _userid;

		// Token: 0x040006B4 RID: 1716
		private string _propertynames;

		// Token: 0x040006B5 RID: 1717
		private string _propertyvaluesstring;

		// Token: 0x040006B6 RID: 1718
		private byte[] _propertyvaluesbinary;

		// Token: 0x040006B7 RID: 1719
		private DateTime _lastupdateddate;
	}
}

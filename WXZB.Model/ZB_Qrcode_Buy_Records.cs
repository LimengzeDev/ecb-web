using System;

namespace WXZB.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class ZB_Qrcode_Buy_Records
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00003F6C File Offset: 0x0000216C
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00003F5F File Offset: 0x0000215F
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

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00003F90 File Offset: 0x00002190
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00003F84 File Offset: 0x00002184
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00003FB4 File Offset: 0x000021B4
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00003FA8 File Offset: 0x000021A8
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00003FD8 File Offset: 0x000021D8
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00003FCC File Offset: 0x000021CC
		public Guid DeviceId
		{
			get
			{
				return this._deviceid;
			}
			set
			{
				this._deviceid = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00003FFC File Offset: 0x000021FC
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00003FF0 File Offset: 0x000021F0
		public string QRCode
		{
			get
			{
				return this._qrcode;
			}
			set
			{
				this._qrcode = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00004020 File Offset: 0x00002220
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00004014 File Offset: 0x00002214
		public string OrderNo
		{
			get
			{
				return this._orderno;
			}
			set
			{
				this._orderno = value;
			}
		}

		// Token: 0x040000DC RID: 220
		private Guid _id;

		// Token: 0x040000DD RID: 221
		private int _columnid;

		// Token: 0x040000DE RID: 222
		private string _columnpath;

		// Token: 0x040000DF RID: 223
		private Guid _deviceid;

		// Token: 0x040000E0 RID: 224
		private string _qrcode;

		// Token: 0x040000E1 RID: 225
		private string _orderno;
	}
}

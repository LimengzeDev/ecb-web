using System;

namespace OA.Model
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class OA_KYXM_ProjectHeng
	{
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00005397 File Offset: 0x00003597
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000538E File Offset: 0x0000358E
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x000053A8 File Offset: 0x000035A8
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0000539F File Offset: 0x0000359F
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x000053B9 File Offset: 0x000035B9
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x000053B0 File Offset: 0x000035B0
		public string NameJia
		{
			get
			{
				return this._namejia;
			}
			set
			{
				this._namejia = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x000053CA File Offset: 0x000035CA
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x000053C1 File Offset: 0x000035C1
		public string HeTongNum
		{
			get
			{
				return this._hetongnum;
			}
			set
			{
				this._hetongnum = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x000053DB File Offset: 0x000035DB
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x000053D2 File Offset: 0x000035D2
		public decimal? HeTongMoney
		{
			get
			{
				return this._hetongmoney;
			}
			set
			{
				this._hetongmoney = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x000053EC File Offset: 0x000035EC
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x000053E3 File Offset: 0x000035E3
		public string YaoQiu
		{
			get
			{
				return this._yaoqiu;
			}
			set
			{
				this._yaoqiu = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x000053FD File Offset: 0x000035FD
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x000053F4 File Offset: 0x000035F4
		public int? MoneyState
		{
			get
			{
				return this._moneystate;
			}
			set
			{
				this._moneystate = value;
			}
		}

		// Token: 0x040002DC RID: 732
		private Guid _id;

		// Token: 0x040002DD RID: 733
		private Guid _projectid;

		// Token: 0x040002DE RID: 734
		private string _namejia;

		// Token: 0x040002DF RID: 735
		private string _hetongnum;

		// Token: 0x040002E0 RID: 736
		private decimal? _hetongmoney;

		// Token: 0x040002E1 RID: 737
		private string _yaoqiu;

		// Token: 0x040002E2 RID: 738
		private int? _moneystate;
	}
}

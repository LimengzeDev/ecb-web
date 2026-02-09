using System;

namespace ECB.PC.Model
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public class ecb_SchoolStarsType
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00005DF4 File Offset: 0x00003FF4
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00005DE8 File Offset: 0x00003FE8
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

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00005E18 File Offset: 0x00004018
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00005E0C File Offset: 0x0000400C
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

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00005E3C File Offset: 0x0000403C
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00005E30 File Offset: 0x00004030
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00005E60 File Offset: 0x00004060
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00005E54 File Offset: 0x00004054
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00005E84 File Offset: 0x00004084
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00005E78 File Offset: 0x00004078
		public int OrderId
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

		// Token: 0x040001C4 RID: 452
		private Guid _id;

		// Token: 0x040001C5 RID: 453
		private int _columnid;

		// Token: 0x040001C6 RID: 454
		private string _columnpath;

		// Token: 0x040001C7 RID: 455
		private string _name;

		// Token: 0x040001C8 RID: 456
		private int _orderid;
	}
}

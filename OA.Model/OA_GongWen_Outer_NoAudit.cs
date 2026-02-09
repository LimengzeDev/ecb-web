using System;

namespace OA.Model
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class OA_GongWen_Outer_NoAudit
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000371C File Offset: 0x0000191C
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00003713 File Offset: 0x00001913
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000372D File Offset: 0x0000192D
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00003724 File Offset: 0x00001924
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000373E File Offset: 0x0000193E
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00003735 File Offset: 0x00001935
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000374F File Offset: 0x0000194F
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00003746 File Offset: 0x00001946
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00003760 File Offset: 0x00001960
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00003757 File Offset: 0x00001957
		public string ReciveNo
		{
			get
			{
				return this._reciveno;
			}
			set
			{
				this._reciveno = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00003771 File Offset: 0x00001971
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x00003768 File Offset: 0x00001968
		public string ReciveUnit
		{
			get
			{
				return this._reciveunit;
			}
			set
			{
				this._reciveunit = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00003782 File Offset: 0x00001982
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x00003779 File Offset: 0x00001979
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00003793 File Offset: 0x00001993
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000378A File Offset: 0x0000198A
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060002BB RID: 699 RVA: 0x000037A4 File Offset: 0x000019A4
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000379B File Offset: 0x0000199B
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

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060002BC RID: 700 RVA: 0x000037AC File Offset: 0x000019AC
		// (set) Token: 0x060002BD RID: 701 RVA: 0x000037B4 File Offset: 0x000019B4
		public int IsNeedReceipt
		{
			get
			{
				return this._isneedreceipt;
			}
			set
			{
				this._isneedreceipt = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060002BE RID: 702 RVA: 0x000037BD File Offset: 0x000019BD
		// (set) Token: 0x060002BF RID: 703 RVA: 0x000037C5 File Offset: 0x000019C5
		public int IsAllowForwarding
		{
			get
			{
				return this._isallowforwarding;
			}
			set
			{
				this._isallowforwarding = value;
			}
		}

		// Token: 0x04000145 RID: 325
		private Guid _id;

		// Token: 0x04000146 RID: 326
		private int _columnid;

		// Token: 0x04000147 RID: 327
		private string _columnpath;

		// Token: 0x04000148 RID: 328
		private string _title;

		// Token: 0x04000149 RID: 329
		private string _reciveno;

		// Token: 0x0400014A RID: 330
		private string _reciveunit;

		// Token: 0x0400014B RID: 331
		private string _content;

		// Token: 0x0400014C RID: 332
		private Guid _creator;

		// Token: 0x0400014D RID: 333
		private DateTime _createtime;

		// Token: 0x0400014E RID: 334
		private int _isneedreceipt;

		// Token: 0x0400014F RID: 335
		private int _isallowforwarding;
	}
}

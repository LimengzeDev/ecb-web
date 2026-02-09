using System;

namespace OA.Model
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class OA_MailReceive
	{
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00005831 File Offset: 0x00003A31
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00005828 File Offset: 0x00003A28
		public int ReceiveId
		{
			get
			{
				return this._receiveid;
			}
			set
			{
				this._receiveid = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00005842 File Offset: 0x00003A42
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00005839 File Offset: 0x00003A39
		public Guid MailID
		{
			get
			{
				return this._mailid;
			}
			set
			{
				this._mailid = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00005853 File Offset: 0x00003A53
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0000584A File Offset: 0x00003A4A
		public Guid ReceiverID
		{
			get
			{
				return this._receiverid;
			}
			set
			{
				this._receiverid = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00005864 File Offset: 0x00003A64
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0000585B File Offset: 0x00003A5B
		public int? DeptID
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00005875 File Offset: 0x00003A75
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0000586C File Offset: 0x00003A6C
		public int? ColumnID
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

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00005886 File Offset: 0x00003A86
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0000587D File Offset: 0x00003A7D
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

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00005897 File Offset: 0x00003A97
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0000588E File Offset: 0x00003A8E
		public bool IsRead
		{
			get
			{
				return this._isread;
			}
			set
			{
				this._isread = value;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x000058A8 File Offset: 0x00003AA8
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0000589F File Offset: 0x00003A9F
		public DateTime? ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x000058B9 File Offset: 0x00003AB9
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x000058B0 File Offset: 0x00003AB0
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x000058CA File Offset: 0x00003ACA
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x000058C1 File Offset: 0x00003AC1
		public int? MailType
		{
			get
			{
				return this._mailtype;
			}
			set
			{
				this._mailtype = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000058DB File Offset: 0x00003ADB
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x000058D2 File Offset: 0x00003AD2
		public bool IsReceipt
		{
			get
			{
				return this._isreceipt;
			}
			set
			{
				this._isreceipt = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x000058EC File Offset: 0x00003AEC
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x000058E3 File Offset: 0x00003AE3
		public DateTime? ReceiptTime
		{
			get
			{
				return this._receipttime;
			}
			set
			{
				this._receipttime = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x000058FD File Offset: 0x00003AFD
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x000058F4 File Offset: 0x00003AF4
		public string ReceiptSummary
		{
			get
			{
				return this._receiptsummary;
			}
			set
			{
				this._receiptsummary = value;
			}
		}

		// Token: 0x0400031E RID: 798
		private int _receiveid;

		// Token: 0x0400031F RID: 799
		private Guid _mailid;

		// Token: 0x04000320 RID: 800
		private Guid _receiverid;

		// Token: 0x04000321 RID: 801
		private int? _deptid;

		// Token: 0x04000322 RID: 802
		private int? _columnid;

		// Token: 0x04000323 RID: 803
		private string _columnpath;

		// Token: 0x04000324 RID: 804
		private bool _isread;

		// Token: 0x04000325 RID: 805
		private DateTime? _readtime;

		// Token: 0x04000326 RID: 806
		private bool _isdelete;

		// Token: 0x04000327 RID: 807
		private int? _mailtype;

		// Token: 0x04000328 RID: 808
		private bool _isreceipt;

		// Token: 0x04000329 RID: 809
		private DateTime? _receipttime;

		// Token: 0x0400032A RID: 810
		private string _receiptsummary;
	}
}

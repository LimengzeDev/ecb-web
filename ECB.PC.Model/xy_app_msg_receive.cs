using System;

namespace ECB.PC.Model
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class xy_app_msg_receive
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00008A78 File Offset: 0x00006C78
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00008A6E File Offset: 0x00006C6E
		public Guid id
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x00008A9C File Offset: 0x00006C9C
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00008A90 File Offset: 0x00006C90
		public Guid msgId
		{
			get
			{
				return this._msgid;
			}
			set
			{
				this._msgid = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00008AC0 File Offset: 0x00006CC0
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x00008AB4 File Offset: 0x00006CB4
		public string cateId
		{
			get
			{
				return this._cateid;
			}
			set
			{
				this._cateid = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00008AE4 File Offset: 0x00006CE4
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00008AD8 File Offset: 0x00006CD8
		public string catePath
		{
			get
			{
				return this._catepath;
			}
			set
			{
				this._catepath = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00008B08 File Offset: 0x00006D08
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x00008AFC File Offset: 0x00006CFC
		public Guid userId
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00008B2C File Offset: 0x00006D2C
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00008B20 File Offset: 0x00006D20
		public int? isRead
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

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00008B50 File Offset: 0x00006D50
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00008B44 File Offset: 0x00006D44
		public DateTime? read_time
		{
			get
			{
				return this._read_time;
			}
			set
			{
				this._read_time = value;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00008B74 File Offset: 0x00006D74
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00008B68 File Offset: 0x00006D68
		public string msg_title
		{
			get
			{
				return this._msg_title;
			}
			set
			{
				this._msg_title = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00008B98 File Offset: 0x00006D98
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00008B8C File Offset: 0x00006D8C
		public string msg_content
		{
			get
			{
				return this._msg_content;
			}
			set
			{
				this._msg_content = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00008BBC File Offset: 0x00006DBC
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00008BB0 File Offset: 0x00006DB0
		public DateTime? send_time
		{
			get
			{
				return this._send_time;
			}
			set
			{
				this._send_time = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00008BE0 File Offset: 0x00006DE0
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00008BD4 File Offset: 0x00006DD4
		public DateTime? push_time
		{
			get
			{
				return this._push_time;
			}
			set
			{
				this._push_time = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00008C04 File Offset: 0x00006E04
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00008BF8 File Offset: 0x00006DF8
		public string gt_result
		{
			get
			{
				return this._gt_result;
			}
			set
			{
				this._gt_result = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00008C28 File Offset: 0x00006E28
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00008C1C File Offset: 0x00006E1C
		public string gt_taskId
		{
			get
			{
				return this._gt_taskid;
			}
			set
			{
				this._gt_taskid = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00008C4C File Offset: 0x00006E4C
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00008C40 File Offset: 0x00006E40
		public string gt_status
		{
			get
			{
				return this._gt_status;
			}
			set
			{
				this._gt_status = value;
			}
		}

		// Token: 0x04000304 RID: 772
		private Guid _id;

		// Token: 0x04000305 RID: 773
		private Guid _msgid;

		// Token: 0x04000306 RID: 774
		private string _cateid;

		// Token: 0x04000307 RID: 775
		private string _catepath;

		// Token: 0x04000308 RID: 776
		private Guid _userid;

		// Token: 0x04000309 RID: 777
		private int? _isread = new int?(0);

		// Token: 0x0400030A RID: 778
		private DateTime? _read_time;

		// Token: 0x0400030B RID: 779
		private string _msg_title;

		// Token: 0x0400030C RID: 780
		private string _msg_content;

		// Token: 0x0400030D RID: 781
		private DateTime? _send_time;

		// Token: 0x0400030E RID: 782
		private DateTime? _push_time;

		// Token: 0x0400030F RID: 783
		private string _gt_result;

		// Token: 0x04000310 RID: 784
		private string _gt_taskid;

		// Token: 0x04000311 RID: 785
		private string _gt_status;
	}
}

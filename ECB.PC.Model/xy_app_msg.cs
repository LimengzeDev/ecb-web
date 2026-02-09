using System;

namespace ECB.PC.Model
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class xy_app_msg
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00008674 File Offset: 0x00006874
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x00008668 File Offset: 0x00006868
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

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00008698 File Offset: 0x00006898
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0000868C File Offset: 0x0000688C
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x000086BC File Offset: 0x000068BC
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x000086B0 File Offset: 0x000068B0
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000086E0 File Offset: 0x000068E0
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x000086D4 File Offset: 0x000068D4
		public string businessId
		{
			get
			{
				return this._businessid;
			}
			set
			{
				this._businessid = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00008704 File Offset: 0x00006904
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000086F8 File Offset: 0x000068F8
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

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00008728 File Offset: 0x00006928
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0000871C File Offset: 0x0000691C
		public Guid send_userId
		{
			get
			{
				return this._send_userid;
			}
			set
			{
				this._send_userid = value;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0000874C File Offset: 0x0000694C
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00008740 File Offset: 0x00006940
		public int? msg_type
		{
			get
			{
				return this._msg_type;
			}
			set
			{
				this._msg_type = value;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00008770 File Offset: 0x00006970
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00008764 File Offset: 0x00006964
		public int? receive_type
		{
			get
			{
				return this._receive_type;
			}
			set
			{
				this._receive_type = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00008794 File Offset: 0x00006994
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00008788 File Offset: 0x00006988
		public int? receive_num
		{
			get
			{
				return this._receive_num;
			}
			set
			{
				this._receive_num = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x000087B8 File Offset: 0x000069B8
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x000087AC File Offset: 0x000069AC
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

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x000087DC File Offset: 0x000069DC
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x000087D0 File Offset: 0x000069D0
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

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00008800 File Offset: 0x00006A00
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x000087F4 File Offset: 0x000069F4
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x00008824 File Offset: 0x00006A24
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00008818 File Offset: 0x00006A18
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

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00008848 File Offset: 0x00006A48
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0000883C File Offset: 0x00006A3C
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

		// Token: 0x040002E8 RID: 744
		private Guid _id;

		// Token: 0x040002E9 RID: 745
		private string _cateid;

		// Token: 0x040002EA RID: 746
		private string _catepath;

		// Token: 0x040002EB RID: 747
		private string _businessid;

		// Token: 0x040002EC RID: 748
		private DateTime? _send_time;

		// Token: 0x040002ED RID: 749
		private Guid _send_userid;

		// Token: 0x040002EE RID: 750
		private int? _msg_type;

		// Token: 0x040002EF RID: 751
		private int? _receive_type;

		// Token: 0x040002F0 RID: 752
		private int? _receive_num;

		// Token: 0x040002F1 RID: 753
		private string _msg_title;

		// Token: 0x040002F2 RID: 754
		private string _msg_content;

		// Token: 0x040002F3 RID: 755
		private string _gt_result;

		// Token: 0x040002F4 RID: 756
		private string _gt_taskid;

		// Token: 0x040002F5 RID: 757
		private string _gt_status;
	}
}

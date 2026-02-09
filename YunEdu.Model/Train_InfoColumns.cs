using System;

namespace YunEdu.Model
{
	// Token: 0x02000070 RID: 112
	public class Train_InfoColumns
	{
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0000892C File Offset: 0x0000792C
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x00008934 File Offset: 0x00007934
		public int ColumnOrderId { get; set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0000893D File Offset: 0x0000793D
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x00008945 File Offset: 0x00007945
		public int ListStyle { get; set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0000894E File Offset: 0x0000794E
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x00008956 File Offset: 0x00007956
		public int ColumnType { get; set; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0000895F File Offset: 0x0000795F
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00008967 File Offset: 0x00007967
		public int SubColumnId { get; set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00008970 File Offset: 0x00007970
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x00008978 File Offset: 0x00007978
		public Guid SubAppId { get; set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00008981 File Offset: 0x00007981
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00008989 File Offset: 0x00007989
		public bool IsRelated { get; set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0000899B File Offset: 0x0000799B
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00008992 File Offset: 0x00007992
		public int ColumnID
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

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x000089AC File Offset: 0x000079AC
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x000089A3 File Offset: 0x000079A3
		public string ColumnName
		{
			get
			{
				return this._columnname;
			}
			set
			{
				this._columnname = value;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x000089BD File Offset: 0x000079BD
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x000089B4 File Offset: 0x000079B4
		public int ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x000089CE File Offset: 0x000079CE
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x000089C5 File Offset: 0x000079C5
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

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x000089DF File Offset: 0x000079DF
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x000089D6 File Offset: 0x000079D6
		public int ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x000089F0 File Offset: 0x000079F0
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x000089E7 File Offset: 0x000079E7
		public int ColumnOrder
		{
			get
			{
				return this._columnorder;
			}
			set
			{
				this._columnorder = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00008A01 File Offset: 0x00007A01
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x000089F8 File Offset: 0x000079F8
		public string ColumnIntro
		{
			get
			{
				return this._columnintro;
			}
			set
			{
				this._columnintro = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00008A12 File Offset: 0x00007A12
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x00008A09 File Offset: 0x00007A09
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00008A23 File Offset: 0x00007A23
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00008A1A File Offset: 0x00007A1A
		public string ColumnPic
		{
			get
			{
				return this._columnpic;
			}
			set
			{
				this._columnpic = value;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00008A34 File Offset: 0x00007A34
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00008A2B File Offset: 0x00007A2B
		public string ColumnUrl
		{
			get
			{
				return this._columnurl;
			}
			set
			{
				this._columnurl = value;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00008A45 File Offset: 0x00007A45
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00008A3C File Offset: 0x00007A3C
		public string ColumnUrlTarget
		{
			get
			{
				return this._columnurltarget;
			}
			set
			{
				this._columnurltarget = value;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00008A56 File Offset: 0x00007A56
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00008A4D File Offset: 0x00007A4D
		public int ChildNum
		{
			get
			{
				return this._childnum;
			}
			set
			{
				this._childnum = value;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00008A67 File Offset: 0x00007A67
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00008A5E File Offset: 0x00007A5E
		public int CountNum
		{
			get
			{
				return this._countnum;
			}
			set
			{
				this._countnum = value;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00008A78 File Offset: 0x00007A78
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00008A6F File Offset: 0x00007A6F
		public string ColumnStyle
		{
			get
			{
				return this._columnstyle;
			}
			set
			{
				this._columnstyle = value;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00008A89 File Offset: 0x00007A89
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00008A80 File Offset: 0x00007A80
		public string ColumnDock
		{
			get
			{
				return this._columndock;
			}
			set
			{
				this._columndock = value;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00008A9A File Offset: 0x00007A9A
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00008A91 File Offset: 0x00007A91
		public int ContentNum
		{
			get
			{
				return this._contentNum;
			}
			set
			{
				this._contentNum = value;
			}
		}

		// Token: 0x04000608 RID: 1544
		private int _columnid;

		// Token: 0x04000609 RID: 1545
		private string _columnname;

		// Token: 0x0400060A RID: 1546
		private int _parentid;

		// Token: 0x0400060B RID: 1547
		private string _columnpath;

		// Token: 0x0400060C RID: 1548
		private int _columndepth;

		// Token: 0x0400060D RID: 1549
		private int _columnorder;

		// Token: 0x0400060E RID: 1550
		private string _columnintro;

		// Token: 0x0400060F RID: 1551
		private Guid _applicationid;

		// Token: 0x04000610 RID: 1552
		private string _columnpic;

		// Token: 0x04000611 RID: 1553
		private string _columnurl;

		// Token: 0x04000612 RID: 1554
		private string _columnurltarget;

		// Token: 0x04000613 RID: 1555
		private int _childnum;

		// Token: 0x04000614 RID: 1556
		private int _countnum;

		// Token: 0x04000615 RID: 1557
		private string _columnstyle;

		// Token: 0x04000616 RID: 1558
		private string _columndock;

		// Token: 0x04000617 RID: 1559
		private int _contentNum;
	}
}

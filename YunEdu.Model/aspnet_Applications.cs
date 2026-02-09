using System;

namespace YunEdu.Model
{
	// Token: 0x02000076 RID: 118
	[Serializable]
	public class aspnet_Applications
	{
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x000090AD File Offset: 0x000080AD
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x000090A4 File Offset: 0x000080A4
		public string ApplicationName
		{
			get
			{
				return this._applicationname;
			}
			set
			{
				this._applicationname = value;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x000090BE File Offset: 0x000080BE
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x000090B5 File Offset: 0x000080B5
		public string LoweredApplicationName
		{
			get
			{
				return this._loweredapplicationname;
			}
			set
			{
				this._loweredapplicationname = value;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x000090CF File Offset: 0x000080CF
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x000090C6 File Offset: 0x000080C6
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

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x000090E0 File Offset: 0x000080E0
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x000090D7 File Offset: 0x000080D7
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x000090F1 File Offset: 0x000080F1
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x000090E8 File Offset: 0x000080E8
		public int SortId
		{
			get
			{
				return this._sortId;
			}
			set
			{
				this._sortId = value;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x000090F9 File Offset: 0x000080F9
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00009101 File Offset: 0x00008101
		public Guid ParentId
		{
			get
			{
				return this._parentId;
			}
			set
			{
				this._parentId = value;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0000910A File Offset: 0x0000810A
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x00009112 File Offset: 0x00008112
		public int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0000911B File Offset: 0x0000811B
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00009123 File Offset: 0x00008123
		public string AppCode
		{
			get
			{
				return this._appcode;
			}
			set
			{
				this._appcode = value;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x0000912C File Offset: 0x0000812C
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00009134 File Offset: 0x00008134
		public bool IsSystem
		{
			get
			{
				return this._issystem;
			}
			set
			{
				this._issystem = value;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0000913D File Offset: 0x0000813D
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00009145 File Offset: 0x00008145
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0000914E File Offset: 0x0000814E
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x00009156 File Offset: 0x00008156
		public string AppIcon
		{
			get
			{
				return this._appicon;
			}
			set
			{
				this._appicon = value;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0000915F File Offset: 0x0000815F
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x00009167 File Offset: 0x00008167
		public string AppUrl
		{
			get
			{
				return this._AppUrl;
			}
			set
			{
				this._AppUrl = value;
			}
		}

		// Token: 0x04000675 RID: 1653
		private string _applicationname;

		// Token: 0x04000676 RID: 1654
		private string _loweredapplicationname;

		// Token: 0x04000677 RID: 1655
		private Guid _applicationid = Guid.NewGuid();

		// Token: 0x04000678 RID: 1656
		private string _description;

		// Token: 0x04000679 RID: 1657
		private int _sortId;

		// Token: 0x0400067A RID: 1658
		private Guid _parentId;

		// Token: 0x0400067B RID: 1659
		private int _depth;

		// Token: 0x0400067C RID: 1660
		private string _appcode;

		// Token: 0x0400067D RID: 1661
		private bool _issystem;

		// Token: 0x0400067E RID: 1662
		private bool _isenable;

		// Token: 0x0400067F RID: 1663
		private string _appicon;

		// Token: 0x04000680 RID: 1664
		private string _AppUrl;
	}
}

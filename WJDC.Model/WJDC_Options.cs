using System;

namespace WJDC.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class WJDC_Options
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002217 File Offset: 0x00000417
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public Guid SuerveryId
		{
			get
			{
				return this._suerveryid;
			}
			set
			{
				this._suerveryid = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002260 File Offset: 0x00000460
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002284 File Offset: 0x00000484
		public string OptionTitle
		{
			get
			{
				return this._optiontitle;
			}
			set
			{
				this._optiontitle = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A8 File Offset: 0x000004A8
		public string OptionImg
		{
			get
			{
				return this._optionimg;
			}
			set
			{
				this._optionimg = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022CC File Offset: 0x000004CC
		public int? SelectedNum
		{
			get
			{
				return this._selectednum;
			}
			set
			{
				this._selectednum = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022F0 File Offset: 0x000004F0
		public int? SortId
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002314 File Offset: 0x00000514
		public int? ColumnId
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002338 File Offset: 0x00000538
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002368 File Offset: 0x00000568
		// (set) Token: 0x0600002D RID: 45 RVA: 0x0000235C File Offset: 0x0000055C
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000238C File Offset: 0x0000058C
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002380 File Offset: 0x00000580
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000023B0 File Offset: 0x000005B0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000023A4 File Offset: 0x000005A4
		public string OptionFile
		{
			get
			{
				return this._optionFile;
			}
			set
			{
				this._optionFile = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000023D4 File Offset: 0x000005D4
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000023C8 File Offset: 0x000005C8
		public string OptionFileName
		{
			get
			{
				return this._optionFileName;
			}
			set
			{
				this._optionFileName = value;
			}
		}

		// Token: 0x0400000D RID: 13
		private Guid _id;

		// Token: 0x0400000E RID: 14
		private Guid _suerveryid;

		// Token: 0x0400000F RID: 15
		private Guid _itemid;

		// Token: 0x04000010 RID: 16
		private string _optiontitle;

		// Token: 0x04000011 RID: 17
		private string _optionimg;

		// Token: 0x04000012 RID: 18
		private int? _selectednum;

		// Token: 0x04000013 RID: 19
		private int? _sortid;

		// Token: 0x04000014 RID: 20
		private int? _columnid;

		// Token: 0x04000015 RID: 21
		private string _columnpath;

		// Token: 0x04000016 RID: 22
		private Guid _termid;

		// Token: 0x04000017 RID: 23
		private string _schoolyear;

		// Token: 0x04000018 RID: 24
		private string _optionFile;

		// Token: 0x04000019 RID: 25
		private string _optionFileName;
	}
}

using System;

namespace YunEdu.Model
{
	// Token: 0x02000083 RID: 131
	[Serializable]
	public class Site_Dictionary
	{
		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00009B26 File Offset: 0x00008B26
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x00009B1D File Offset: 0x00008B1D
		public int DictionaryId
		{
			get
			{
				return this._dictionaryid;
			}
			set
			{
				this._dictionaryid = value;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00009B37 File Offset: 0x00008B37
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x00009B2E File Offset: 0x00008B2E
		public int DictTypeId
		{
			get
			{
				return this._dicttypeid;
			}
			set
			{
				this._dicttypeid = value;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00009B48 File Offset: 0x00008B48
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x00009B3F File Offset: 0x00008B3F
		public string DictText
		{
			get
			{
				return this._dicttext;
			}
			set
			{
				this._dicttext = value;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00009B59 File Offset: 0x00008B59
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x00009B50 File Offset: 0x00008B50
		public string DictValue
		{
			get
			{
				return this._dictvalue;
			}
			set
			{
				this._dictvalue = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00009B6A File Offset: 0x00008B6A
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x00009B61 File Offset: 0x00008B61
		public int? DictTextOrder
		{
			get
			{
				return this._dicttextorder;
			}
			set
			{
				this._dicttextorder = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00009B7B File Offset: 0x00008B7B
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00009B72 File Offset: 0x00008B72
		public int? DictParentValue
		{
			get
			{
				return this._dictparentvalue;
			}
			set
			{
				this._dictparentvalue = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x00009B8C File Offset: 0x00008B8C
		// (set) Token: 0x06000E7B RID: 3707 RVA: 0x00009B83 File Offset: 0x00008B83
		public int? DictDepth
		{
			get
			{
				return this._dictdepth;
			}
			set
			{
				this._dictdepth = value;
			}
		}

		// Token: 0x0400070B RID: 1803
		private int _dictionaryid;

		// Token: 0x0400070C RID: 1804
		private int _dicttypeid;

		// Token: 0x0400070D RID: 1805
		private string _dicttext;

		// Token: 0x0400070E RID: 1806
		private string _dictvalue;

		// Token: 0x0400070F RID: 1807
		private int? _dicttextorder;

		// Token: 0x04000710 RID: 1808
		private int? _dictparentvalue;

		// Token: 0x04000711 RID: 1809
		private int? _dictdepth;
	}
}

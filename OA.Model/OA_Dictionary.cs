using System;

namespace OA.Model
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class OA_Dictionary
	{
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x000062A9 File Offset: 0x000044A9
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x000062A0 File Offset: 0x000044A0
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

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000062BA File Offset: 0x000044BA
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x000062B1 File Offset: 0x000044B1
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

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x000062CB File Offset: 0x000044CB
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x000062C2 File Offset: 0x000044C2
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

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x000062DC File Offset: 0x000044DC
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x000062D3 File Offset: 0x000044D3
		public int DictValue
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x000062ED File Offset: 0x000044ED
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x000062E4 File Offset: 0x000044E4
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x000062FE File Offset: 0x000044FE
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x000062F5 File Offset: 0x000044F5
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

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0000630F File Offset: 0x0000450F
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00006306 File Offset: 0x00004506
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

		// Token: 0x040003B6 RID: 950
		private int _dictionaryid;

		// Token: 0x040003B7 RID: 951
		private int _dicttypeid;

		// Token: 0x040003B8 RID: 952
		private string _dicttext;

		// Token: 0x040003B9 RID: 953
		private int _dictvalue;

		// Token: 0x040003BA RID: 954
		private int? _dicttextorder;

		// Token: 0x040003BB RID: 955
		private int? _dictparentvalue;

		// Token: 0x040003BC RID: 956
		private int? _dictdepth;
	}
}

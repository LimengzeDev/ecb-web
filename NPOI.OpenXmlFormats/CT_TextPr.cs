using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200055E RID: 1374
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextPr
	{
		// Token: 0x06003682 RID: 13954 RVA: 0x00086334 File Offset: 0x00084534
		public CT_TextPr()
		{
			this.promptField = true;
			this.fileTypeField = ST_FileType.win;
			this.codePageField = 1252U;
			this.firstRowField = 1U;
			this.sourceFileField = "";
			this.delimitedField = true;
			this.decimalField = ".";
			this.thousandsField = ",";
			this.tabField = true;
			this.spaceField = false;
			this.commaField = false;
			this.semicolonField = false;
			this.consecutiveField = false;
			this.qualifierField = ST_Qualifier.doubleQuote;
		}

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06003683 RID: 13955 RVA: 0x000863B9 File Offset: 0x000845B9
		// (set) Token: 0x06003684 RID: 13956 RVA: 0x000863C1 File Offset: 0x000845C1
		public CT_TextFields textFields
		{
			get
			{
				return this.textFieldsField;
			}
			set
			{
				this.textFieldsField = value;
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x000863CA File Offset: 0x000845CA
		// (set) Token: 0x06003686 RID: 13958 RVA: 0x000863D2 File Offset: 0x000845D2
		[XmlAttribute]
		[DefaultValue(true)]
		public bool prompt
		{
			get
			{
				return this.promptField;
			}
			set
			{
				this.promptField = value;
			}
		}

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06003687 RID: 13959 RVA: 0x000863DB File Offset: 0x000845DB
		// (set) Token: 0x06003688 RID: 13960 RVA: 0x000863E3 File Offset: 0x000845E3
		[DefaultValue(ST_FileType.win)]
		[XmlAttribute]
		public ST_FileType fileType
		{
			get
			{
				return this.fileTypeField;
			}
			set
			{
				this.fileTypeField = value;
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x06003689 RID: 13961 RVA: 0x000863EC File Offset: 0x000845EC
		// (set) Token: 0x0600368A RID: 13962 RVA: 0x000863F4 File Offset: 0x000845F4
		[XmlAttribute]
		[DefaultValue(typeof(uint), "1252")]
		public uint codePage
		{
			get
			{
				return this.codePageField;
			}
			set
			{
				this.codePageField = value;
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x000863FD File Offset: 0x000845FD
		// (set) Token: 0x0600368C RID: 13964 RVA: 0x00086405 File Offset: 0x00084605
		[XmlAttribute]
		[DefaultValue(typeof(uint), "1")]
		public uint firstRow
		{
			get
			{
				return this.firstRowField;
			}
			set
			{
				this.firstRowField = value;
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x0008640E File Offset: 0x0008460E
		// (set) Token: 0x0600368E RID: 13966 RVA: 0x00086416 File Offset: 0x00084616
		[XmlAttribute]
		[DefaultValue("")]
		public string sourceFile
		{
			get
			{
				return this.sourceFileField;
			}
			set
			{
				this.sourceFileField = value;
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x0008641F File Offset: 0x0008461F
		// (set) Token: 0x06003690 RID: 13968 RVA: 0x00086427 File Offset: 0x00084627
		[XmlAttribute]
		[DefaultValue(true)]
		public bool delimited
		{
			get
			{
				return this.delimitedField;
			}
			set
			{
				this.delimitedField = value;
			}
		}

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x00086430 File Offset: 0x00084630
		// (set) Token: 0x06003692 RID: 13970 RVA: 0x00086438 File Offset: 0x00084638
		[XmlAttribute]
		[DefaultValue(".")]
		public string @decimal
		{
			get
			{
				return this.decimalField;
			}
			set
			{
				this.decimalField = value;
			}
		}

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06003693 RID: 13971 RVA: 0x00086441 File Offset: 0x00084641
		// (set) Token: 0x06003694 RID: 13972 RVA: 0x00086449 File Offset: 0x00084649
		[DefaultValue(",")]
		[XmlAttribute]
		public string thousands
		{
			get
			{
				return this.thousandsField;
			}
			set
			{
				this.thousandsField = value;
			}
		}

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x06003695 RID: 13973 RVA: 0x00086452 File Offset: 0x00084652
		// (set) Token: 0x06003696 RID: 13974 RVA: 0x0008645A File Offset: 0x0008465A
		[XmlAttribute]
		[DefaultValue(true)]
		public bool tab
		{
			get
			{
				return this.tabField;
			}
			set
			{
				this.tabField = value;
			}
		}

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x00086463 File Offset: 0x00084663
		// (set) Token: 0x06003698 RID: 13976 RVA: 0x0008646B File Offset: 0x0008466B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool space
		{
			get
			{
				return this.spaceField;
			}
			set
			{
				this.spaceField = value;
			}
		}

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x06003699 RID: 13977 RVA: 0x00086474 File Offset: 0x00084674
		// (set) Token: 0x0600369A RID: 13978 RVA: 0x0008647C File Offset: 0x0008467C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool comma
		{
			get
			{
				return this.commaField;
			}
			set
			{
				this.commaField = value;
			}
		}

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x00086485 File Offset: 0x00084685
		// (set) Token: 0x0600369C RID: 13980 RVA: 0x0008648D File Offset: 0x0008468D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool semicolon
		{
			get
			{
				return this.semicolonField;
			}
			set
			{
				this.semicolonField = value;
			}
		}

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x0600369D RID: 13981 RVA: 0x00086496 File Offset: 0x00084696
		// (set) Token: 0x0600369E RID: 13982 RVA: 0x0008649E File Offset: 0x0008469E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool consecutive
		{
			get
			{
				return this.consecutiveField;
			}
			set
			{
				this.consecutiveField = value;
			}
		}

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x000864A7 File Offset: 0x000846A7
		// (set) Token: 0x060036A0 RID: 13984 RVA: 0x000864AF File Offset: 0x000846AF
		[XmlAttribute]
		[DefaultValue(ST_Qualifier.doubleQuote)]
		public ST_Qualifier qualifier
		{
			get
			{
				return this.qualifierField;
			}
			set
			{
				this.qualifierField = value;
			}
		}

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060036A1 RID: 13985 RVA: 0x000864B8 File Offset: 0x000846B8
		// (set) Token: 0x060036A2 RID: 13986 RVA: 0x000864C0 File Offset: 0x000846C0
		[XmlAttribute]
		public string delimiter
		{
			get
			{
				return this.delimiterField;
			}
			set
			{
				this.delimiterField = value;
			}
		}

		// Token: 0x040022A1 RID: 8865
		private CT_TextFields textFieldsField;

		// Token: 0x040022A2 RID: 8866
		private bool promptField;

		// Token: 0x040022A3 RID: 8867
		private ST_FileType fileTypeField;

		// Token: 0x040022A4 RID: 8868
		private uint codePageField;

		// Token: 0x040022A5 RID: 8869
		private uint firstRowField;

		// Token: 0x040022A6 RID: 8870
		private string sourceFileField;

		// Token: 0x040022A7 RID: 8871
		private bool delimitedField;

		// Token: 0x040022A8 RID: 8872
		private string decimalField;

		// Token: 0x040022A9 RID: 8873
		private string thousandsField;

		// Token: 0x040022AA RID: 8874
		private bool tabField;

		// Token: 0x040022AB RID: 8875
		private bool spaceField;

		// Token: 0x040022AC RID: 8876
		private bool commaField;

		// Token: 0x040022AD RID: 8877
		private bool semicolonField;

		// Token: 0x040022AE RID: 8878
		private bool consecutiveField;

		// Token: 0x040022AF RID: 8879
		private ST_Qualifier qualifierField;

		// Token: 0x040022B0 RID: 8880
		private string delimiterField;
	}
}

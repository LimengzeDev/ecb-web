using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200055A RID: 1370
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WebPr
	{
		// Token: 0x0600365D RID: 13917 RVA: 0x000861A8 File Offset: 0x000843A8
		public CT_WebPr()
		{
			this.xmlField = false;
			this.sourceDataField = false;
			this.parsePreField = false;
			this.consecutiveField = false;
			this.firstRowField = false;
			this.xl97Field = false;
			this.textDatesField = false;
			this.xl2000Field = false;
			this.htmlTablesField = false;
			this.htmlFormatField = ST_HtmlFmt.none;
		}

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x0600365E RID: 13918 RVA: 0x00086201 File Offset: 0x00084401
		// (set) Token: 0x0600365F RID: 13919 RVA: 0x00086209 File Offset: 0x00084409
		public CT_Tables tables
		{
			get
			{
				return this.tablesField;
			}
			set
			{
				this.tablesField = value;
			}
		}

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06003660 RID: 13920 RVA: 0x00086212 File Offset: 0x00084412
		// (set) Token: 0x06003661 RID: 13921 RVA: 0x0008621A File Offset: 0x0008441A
		[DefaultValue(false)]
		[XmlAttribute]
		public bool xml
		{
			get
			{
				return this.xmlField;
			}
			set
			{
				this.xmlField = value;
			}
		}

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06003662 RID: 13922 RVA: 0x00086223 File Offset: 0x00084423
		// (set) Token: 0x06003663 RID: 13923 RVA: 0x0008622B File Offset: 0x0008442B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool sourceData
		{
			get
			{
				return this.sourceDataField;
			}
			set
			{
				this.sourceDataField = value;
			}
		}

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06003664 RID: 13924 RVA: 0x00086234 File Offset: 0x00084434
		// (set) Token: 0x06003665 RID: 13925 RVA: 0x0008623C File Offset: 0x0008443C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool parsePre
		{
			get
			{
				return this.parsePreField;
			}
			set
			{
				this.parsePreField = value;
			}
		}

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06003666 RID: 13926 RVA: 0x00086245 File Offset: 0x00084445
		// (set) Token: 0x06003667 RID: 13927 RVA: 0x0008624D File Offset: 0x0008444D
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

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06003668 RID: 13928 RVA: 0x00086256 File Offset: 0x00084456
		// (set) Token: 0x06003669 RID: 13929 RVA: 0x0008625E File Offset: 0x0008445E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool firstRow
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

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x0600366A RID: 13930 RVA: 0x00086267 File Offset: 0x00084467
		// (set) Token: 0x0600366B RID: 13931 RVA: 0x0008626F File Offset: 0x0008446F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool xl97
		{
			get
			{
				return this.xl97Field;
			}
			set
			{
				this.xl97Field = value;
			}
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x0600366C RID: 13932 RVA: 0x00086278 File Offset: 0x00084478
		// (set) Token: 0x0600366D RID: 13933 RVA: 0x00086280 File Offset: 0x00084480
		[XmlAttribute]
		[DefaultValue(false)]
		public bool textDates
		{
			get
			{
				return this.textDatesField;
			}
			set
			{
				this.textDatesField = value;
			}
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600366E RID: 13934 RVA: 0x00086289 File Offset: 0x00084489
		// (set) Token: 0x0600366F RID: 13935 RVA: 0x00086291 File Offset: 0x00084491
		[XmlAttribute]
		[DefaultValue(false)]
		public bool xl2000
		{
			get
			{
				return this.xl2000Field;
			}
			set
			{
				this.xl2000Field = value;
			}
		}

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06003670 RID: 13936 RVA: 0x0008629A File Offset: 0x0008449A
		// (set) Token: 0x06003671 RID: 13937 RVA: 0x000862A2 File Offset: 0x000844A2
		[XmlAttribute]
		public string url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06003672 RID: 13938 RVA: 0x000862AB File Offset: 0x000844AB
		// (set) Token: 0x06003673 RID: 13939 RVA: 0x000862B3 File Offset: 0x000844B3
		[XmlAttribute]
		public string post
		{
			get
			{
				return this.postField;
			}
			set
			{
				this.postField = value;
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06003674 RID: 13940 RVA: 0x000862BC File Offset: 0x000844BC
		// (set) Token: 0x06003675 RID: 13941 RVA: 0x000862C4 File Offset: 0x000844C4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool htmlTables
		{
			get
			{
				return this.htmlTablesField;
			}
			set
			{
				this.htmlTablesField = value;
			}
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06003676 RID: 13942 RVA: 0x000862CD File Offset: 0x000844CD
		// (set) Token: 0x06003677 RID: 13943 RVA: 0x000862D5 File Offset: 0x000844D5
		[DefaultValue(ST_HtmlFmt.none)]
		[XmlAttribute]
		public ST_HtmlFmt htmlFormat
		{
			get
			{
				return this.htmlFormatField;
			}
			set
			{
				this.htmlFormatField = value;
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x000862DE File Offset: 0x000844DE
		// (set) Token: 0x06003679 RID: 13945 RVA: 0x000862E6 File Offset: 0x000844E6
		[XmlAttribute]
		public string editPage
		{
			get
			{
				return this.editPageField;
			}
			set
			{
				this.editPageField = value;
			}
		}

		// Token: 0x0400228C RID: 8844
		private CT_Tables tablesField;

		// Token: 0x0400228D RID: 8845
		private bool xmlField;

		// Token: 0x0400228E RID: 8846
		private bool sourceDataField;

		// Token: 0x0400228F RID: 8847
		private bool parsePreField;

		// Token: 0x04002290 RID: 8848
		private bool consecutiveField;

		// Token: 0x04002291 RID: 8849
		private bool firstRowField;

		// Token: 0x04002292 RID: 8850
		private bool xl97Field;

		// Token: 0x04002293 RID: 8851
		private bool textDatesField;

		// Token: 0x04002294 RID: 8852
		private bool xl2000Field;

		// Token: 0x04002295 RID: 8853
		private string urlField;

		// Token: 0x04002296 RID: 8854
		private string postField;

		// Token: 0x04002297 RID: 8855
		private bool htmlTablesField;

		// Token: 0x04002298 RID: 8856
		private ST_HtmlFmt htmlFormatField;

		// Token: 0x04002299 RID: 8857
		private string editPageField;
	}
}

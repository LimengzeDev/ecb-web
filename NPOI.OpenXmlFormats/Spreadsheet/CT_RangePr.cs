using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000203 RID: 515
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_RangePr
	{
		// Token: 0x060013FF RID: 5119 RVA: 0x0002F9D0 File Offset: 0x0002DBD0
		public static CT_RangePr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RangePr ct_RangePr = new CT_RangePr();
			if (node.Attributes["autoStart"] != null)
			{
				ct_RangePr.autoStart = XmlHelper.ReadBool(node.Attributes["autoStart"]);
			}
			if (node.Attributes["autoEnd"] != null)
			{
				ct_RangePr.autoEnd = XmlHelper.ReadBool(node.Attributes["autoEnd"]);
			}
			if (node.Attributes["groupBy"] != null)
			{
				ct_RangePr.groupBy = (ST_GroupBy)Enum.Parse(typeof(ST_GroupBy), node.Attributes["groupBy"].Value);
			}
			if (node.Attributes["startNum"] != null)
			{
				ct_RangePr.startNum = XmlHelper.ReadDouble(node.Attributes["startNum"]);
			}
			if (node.Attributes["endNum"] != null)
			{
				ct_RangePr.endNum = XmlHelper.ReadDouble(node.Attributes["endNum"]);
			}
			if (node.Attributes["startDate"] != null)
			{
				ct_RangePr.startDate = XmlHelper.ReadDateTime(node.Attributes["startDate"]);
			}
			if (node.Attributes["endDate"] != null)
			{
				ct_RangePr.endDate = XmlHelper.ReadDateTime(node.Attributes["endDate"]);
			}
			if (node.Attributes["groupInterval"] != null)
			{
				ct_RangePr.groupInterval = XmlHelper.ReadDouble(node.Attributes["groupInterval"]);
			}
			return ct_RangePr;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0002FB68 File Offset: 0x0002DD68
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "autoStart", this.autoStart);
			XmlHelper.WriteAttribute(sw, "autoEnd", this.autoEnd);
			XmlHelper.WriteAttribute(sw, "groupBy", this.groupBy.ToString());
			XmlHelper.WriteAttribute(sw, "startNum", this.startNum);
			XmlHelper.WriteAttribute(sw, "endNum", this.endNum);
			XmlHelper.WriteAttribute(sw, "startDate", this.startDate);
			XmlHelper.WriteAttribute(sw, "endDate", this.endDate);
			XmlHelper.WriteAttribute(sw, "groupInterval", this.groupInterval);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0002FC34 File Offset: 0x0002DE34
		public CT_RangePr()
		{
			this.autoStartField = true;
			this.autoEndField = true;
			this.groupByField = ST_GroupBy.range;
			this.groupIntervalField = 1.0;
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x0002FC60 File Offset: 0x0002DE60
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x0002FC68 File Offset: 0x0002DE68
		[XmlAttribute]
		[DefaultValue(true)]
		public bool autoStart
		{
			get
			{
				return this.autoStartField;
			}
			set
			{
				this.autoStartField = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x0002FC71 File Offset: 0x0002DE71
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x0002FC79 File Offset: 0x0002DE79
		[XmlAttribute]
		[DefaultValue(true)]
		public bool autoEnd
		{
			get
			{
				return this.autoEndField;
			}
			set
			{
				this.autoEndField = value;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0002FC82 File Offset: 0x0002DE82
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x0002FC8A File Offset: 0x0002DE8A
		[XmlAttribute]
		[DefaultValue(ST_GroupBy.range)]
		public ST_GroupBy groupBy
		{
			get
			{
				return this.groupByField;
			}
			set
			{
				this.groupByField = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0002FC93 File Offset: 0x0002DE93
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x0002FC9B File Offset: 0x0002DE9B
		[XmlAttribute]
		public double startNum
		{
			get
			{
				return this.startNumField;
			}
			set
			{
				this.startNumField = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0002FCA4 File Offset: 0x0002DEA4
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x0002FCAC File Offset: 0x0002DEAC
		[XmlIgnore]
		public bool startNumSpecified
		{
			get
			{
				return this.startNumFieldSpecified;
			}
			set
			{
				this.startNumFieldSpecified = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0002FCB5 File Offset: 0x0002DEB5
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x0002FCBD File Offset: 0x0002DEBD
		[XmlAttribute]
		public double endNum
		{
			get
			{
				return this.endNumField;
			}
			set
			{
				this.endNumField = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0002FCC6 File Offset: 0x0002DEC6
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x0002FCCE File Offset: 0x0002DECE
		[XmlIgnore]
		public bool endNumSpecified
		{
			get
			{
				return this.endNumFieldSpecified;
			}
			set
			{
				this.endNumFieldSpecified = value;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0002FCD7 File Offset: 0x0002DED7
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x0002FCDF File Offset: 0x0002DEDF
		[XmlAttribute]
		public DateTime? startDate
		{
			get
			{
				return this.startDateField;
			}
			set
			{
				this.startDateField = value;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0002FCE8 File Offset: 0x0002DEE8
		// (set) Token: 0x06001413 RID: 5139 RVA: 0x0002FCF0 File Offset: 0x0002DEF0
		[XmlIgnore]
		public bool startDateSpecified
		{
			get
			{
				return this.startDateFieldSpecified;
			}
			set
			{
				this.startDateFieldSpecified = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x0002FCF9 File Offset: 0x0002DEF9
		// (set) Token: 0x06001415 RID: 5141 RVA: 0x0002FD01 File Offset: 0x0002DF01
		[XmlAttribute]
		public DateTime? endDate
		{
			get
			{
				return this.endDateField;
			}
			set
			{
				this.endDateField = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x0002FD0A File Offset: 0x0002DF0A
		// (set) Token: 0x06001417 RID: 5143 RVA: 0x0002FD12 File Offset: 0x0002DF12
		[XmlIgnore]
		public bool endDateSpecified
		{
			get
			{
				return this.endDateFieldSpecified;
			}
			set
			{
				this.endDateFieldSpecified = value;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x0002FD1B File Offset: 0x0002DF1B
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x0002FD23 File Offset: 0x0002DF23
		[DefaultValue(1.0)]
		[XmlAttribute]
		public double groupInterval
		{
			get
			{
				return this.groupIntervalField;
			}
			set
			{
				this.groupIntervalField = value;
			}
		}

		// Token: 0x04000B00 RID: 2816
		private bool autoStartField;

		// Token: 0x04000B01 RID: 2817
		private bool autoEndField;

		// Token: 0x04000B02 RID: 2818
		private ST_GroupBy groupByField;

		// Token: 0x04000B03 RID: 2819
		private double startNumField;

		// Token: 0x04000B04 RID: 2820
		private bool startNumFieldSpecified;

		// Token: 0x04000B05 RID: 2821
		private double endNumField;

		// Token: 0x04000B06 RID: 2822
		private bool endNumFieldSpecified;

		// Token: 0x04000B07 RID: 2823
		private DateTime? startDateField;

		// Token: 0x04000B08 RID: 2824
		private bool startDateFieldSpecified;

		// Token: 0x04000B09 RID: 2825
		private DateTime? endDateField;

		// Token: 0x04000B0A RID: 2826
		private bool endDateFieldSpecified;

		// Token: 0x04000B0B RID: 2827
		private double groupIntervalField;
	}
}

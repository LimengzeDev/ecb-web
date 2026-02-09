using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000202 RID: 514
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_FieldGroup
	{
		// Token: 0x060013EE RID: 5102 RVA: 0x0002F76C File Offset: 0x0002D96C
		public static CT_FieldGroup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FieldGroup ct_FieldGroup = new CT_FieldGroup();
			if (node.Attributes["par"] != null)
			{
				ct_FieldGroup.par = XmlHelper.ReadUInt(node.Attributes["par"]);
			}
			if (node.Attributes["base"] != null)
			{
				ct_FieldGroup.@base = XmlHelper.ReadUInt(node.Attributes["base"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rangePr")
				{
					ct_FieldGroup.rangePr = CT_RangePr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "discretePr")
				{
					ct_FieldGroup.discretePr = CT_DiscretePr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "groupItems")
				{
					ct_FieldGroup.groupItems = CT_GroupItems.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FieldGroup;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0002F888 File Offset: 0x0002DA88
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "par", this.par);
			XmlHelper.WriteAttribute(sw, "base", this.@base);
			sw.Write(">");
			if (this.rangePr != null)
			{
				this.rangePr.Write(sw, "rangePr");
			}
			if (this.discretePr != null)
			{
				this.discretePr.Write(sw, "discretePr");
			}
			if (this.groupItems != null)
			{
				this.groupItems.Write(sw, "groupItems");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0002F92F File Offset: 0x0002DB2F
		public CT_FieldGroup()
		{
			this.groupItemsField = new CT_GroupItems();
			this.discretePrField = new CT_DiscretePr();
			this.rangePrField = new CT_RangePr();
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0002F958 File Offset: 0x0002DB58
		// (set) Token: 0x060013F2 RID: 5106 RVA: 0x0002F960 File Offset: 0x0002DB60
		[XmlElement(Order = 0)]
		public CT_RangePr rangePr
		{
			get
			{
				return this.rangePrField;
			}
			set
			{
				this.rangePrField = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0002F969 File Offset: 0x0002DB69
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x0002F971 File Offset: 0x0002DB71
		[XmlElement(Order = 1)]
		public CT_DiscretePr discretePr
		{
			get
			{
				return this.discretePrField;
			}
			set
			{
				this.discretePrField = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0002F97A File Offset: 0x0002DB7A
		// (set) Token: 0x060013F6 RID: 5110 RVA: 0x0002F982 File Offset: 0x0002DB82
		[XmlElement(Order = 2)]
		public CT_GroupItems groupItems
		{
			get
			{
				return this.groupItemsField;
			}
			set
			{
				this.groupItemsField = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x0002F98B File Offset: 0x0002DB8B
		// (set) Token: 0x060013F8 RID: 5112 RVA: 0x0002F993 File Offset: 0x0002DB93
		[XmlAttribute]
		public uint par
		{
			get
			{
				return this.parField;
			}
			set
			{
				this.parField = value;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x0002F99C File Offset: 0x0002DB9C
		// (set) Token: 0x060013FA RID: 5114 RVA: 0x0002F9A4 File Offset: 0x0002DBA4
		[XmlIgnore]
		public bool parSpecified
		{
			get
			{
				return this.parFieldSpecified;
			}
			set
			{
				this.parFieldSpecified = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x0002F9AD File Offset: 0x0002DBAD
		// (set) Token: 0x060013FC RID: 5116 RVA: 0x0002F9B5 File Offset: 0x0002DBB5
		[XmlAttribute]
		public uint @base
		{
			get
			{
				return this.baseField;
			}
			set
			{
				this.baseField = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x0002F9BE File Offset: 0x0002DBBE
		// (set) Token: 0x060013FE RID: 5118 RVA: 0x0002F9C6 File Offset: 0x0002DBC6
		[XmlIgnore]
		public bool baseSpecified
		{
			get
			{
				return this.baseFieldSpecified;
			}
			set
			{
				this.baseFieldSpecified = value;
			}
		}

		// Token: 0x04000AF9 RID: 2809
		private CT_RangePr rangePrField;

		// Token: 0x04000AFA RID: 2810
		private CT_DiscretePr discretePrField;

		// Token: 0x04000AFB RID: 2811
		private CT_GroupItems groupItemsField;

		// Token: 0x04000AFC RID: 2812
		private uint parField;

		// Token: 0x04000AFD RID: 2813
		private bool parFieldSpecified;

		// Token: 0x04000AFE RID: 2814
		private uint baseField;

		// Token: 0x04000AFF RID: 2815
		private bool baseFieldSpecified;
	}
}

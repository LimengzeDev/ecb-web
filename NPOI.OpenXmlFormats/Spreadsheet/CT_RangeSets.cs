using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001EF RID: 495
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_RangeSets
	{
		// Token: 0x0600125E RID: 4702 RVA: 0x0002BC38 File Offset: 0x00029E38
		public static CT_RangeSets Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RangeSets ct_RangeSets = new CT_RangeSets();
			if (node.Attributes["count"] != null)
			{
				ct_RangeSets.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_RangeSets.rangeSet = new List<CT_RangeSet>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rangeSet")
				{
					ct_RangeSets.rangeSet.Add(CT_RangeSet.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RangeSets;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0002BCF4 File Offset: 0x00029EF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.rangeSet != null)
			{
				foreach (CT_RangeSet ct_RangeSet in this.rangeSet)
				{
					ct_RangeSet.Write(sw, "rangeSet");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0002BD94 File Offset: 0x00029F94
		public CT_RangeSets()
		{
			this.rangeSetField = new List<CT_RangeSet>();
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x0002BDA7 File Offset: 0x00029FA7
		// (set) Token: 0x06001262 RID: 4706 RVA: 0x0002BDAF File Offset: 0x00029FAF
		[XmlElement("rangeSet", Order = 0)]
		public List<CT_RangeSet> rangeSet
		{
			get
			{
				return this.rangeSetField;
			}
			set
			{
				this.rangeSetField = value;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x0002BDB8 File Offset: 0x00029FB8
		// (set) Token: 0x06001264 RID: 4708 RVA: 0x0002BDC0 File Offset: 0x00029FC0
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x0002BDC9 File Offset: 0x00029FC9
		// (set) Token: 0x06001266 RID: 4710 RVA: 0x0002BDD1 File Offset: 0x00029FD1
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04000A49 RID: 2633
		private List<CT_RangeSet> rangeSetField;

		// Token: 0x04000A4A RID: 2634
		private uint countField;

		// Token: 0x04000A4B RID: 2635
		private bool countFieldSpecified;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000242 RID: 578
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_ChartFormats
	{
		// Token: 0x060017C0 RID: 6080 RVA: 0x000392B0 File Offset: 0x000374B0
		public static CT_ChartFormats Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartFormats ct_ChartFormats = new CT_ChartFormats();
			if (node.Attributes["count"] != null)
			{
				ct_ChartFormats.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_ChartFormats.chartFormat = new List<CT_ChartFormat>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "chartFormat")
				{
					ct_ChartFormats.chartFormat.Add(CT_ChartFormat.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ChartFormats;
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0003936C File Offset: 0x0003756C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.chartFormat != null)
			{
				foreach (CT_ChartFormat ct_ChartFormat in this.chartFormat)
				{
					ct_ChartFormat.Write(sw, "chartFormat");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0003940C File Offset: 0x0003760C
		public CT_ChartFormats()
		{
			this.chartFormatField = new List<CT_ChartFormat>();
			this.countField = 0U;
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x00039426 File Offset: 0x00037626
		// (set) Token: 0x060017C4 RID: 6084 RVA: 0x0003942E File Offset: 0x0003762E
		[XmlElement("chartFormat", Order = 0)]
		public List<CT_ChartFormat> chartFormat
		{
			get
			{
				return this.chartFormatField;
			}
			set
			{
				this.chartFormatField = value;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x00039437 File Offset: 0x00037637
		// (set) Token: 0x060017C6 RID: 6086 RVA: 0x0003943F File Offset: 0x0003763F
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x04000CBE RID: 3262
		private List<CT_ChartFormat> chartFormatField;

		// Token: 0x04000CBF RID: 3263
		private uint countField;
	}
}

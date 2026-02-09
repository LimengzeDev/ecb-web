using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000210 RID: 528
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PCDKPIs
	{
		// Token: 0x060014B9 RID: 5305 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public static CT_PCDKPIs Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PCDKPIs ct_PCDKPIs = new CT_PCDKPIs();
			if (node.Attributes["count"] != null)
			{
				ct_PCDKPIs.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PCDKPIs.kpi = new List<CT_PCDKPI>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "kpi")
				{
					ct_PCDKPIs.kpi.Add(CT_PCDKPI.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PCDKPIs;
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x000317A0 File Offset: 0x0002F9A0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.kpi != null)
			{
				foreach (CT_PCDKPI ct_PCDKPI in this.kpi)
				{
					ct_PCDKPI.Write(sw, "kpi");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x00031840 File Offset: 0x0002FA40
		public CT_PCDKPIs()
		{
			this.kpiField = new List<CT_PCDKPI>();
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x00031853 File Offset: 0x0002FA53
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x0003185B File Offset: 0x0002FA5B
		[XmlElement("kpi", Order = 0)]
		public List<CT_PCDKPI> kpi
		{
			get
			{
				return this.kpiField;
			}
			set
			{
				this.kpiField = value;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00031864 File Offset: 0x0002FA64
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x0003186C File Offset: 0x0002FA6C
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

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x00031875 File Offset: 0x0002FA75
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x0003187D File Offset: 0x0002FA7D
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

		// Token: 0x04000B54 RID: 2900
		private List<CT_PCDKPI> kpiField;

		// Token: 0x04000B55 RID: 2901
		private uint countField;

		// Token: 0x04000B56 RID: 2902
		private bool countFieldSpecified;
	}
}

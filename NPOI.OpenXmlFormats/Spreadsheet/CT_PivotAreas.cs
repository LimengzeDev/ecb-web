using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200023F RID: 575
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotAreas
	{
		// Token: 0x060017B7 RID: 6071 RVA: 0x0003910C File Offset: 0x0003730C
		public static CT_PivotAreas Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotAreas ct_PivotAreas = new CT_PivotAreas();
			if (node.Attributes["count"] != null)
			{
				ct_PivotAreas.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PivotAreas.pivotArea = new List<CT_PivotArea>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotArea")
				{
					ct_PivotAreas.pivotArea.Add(CT_PivotArea.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotAreas;
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000391C8 File Offset: 0x000373C8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.pivotArea != null)
			{
				foreach (CT_PivotArea ct_PivotArea in this.pivotArea)
				{
					ct_PivotArea.Write(sw, "pivotArea");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x00039268 File Offset: 0x00037468
		public CT_PivotAreas()
		{
			this.pivotAreaField = new List<CT_PivotArea>();
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060017BA RID: 6074 RVA: 0x0003927B File Offset: 0x0003747B
		// (set) Token: 0x060017BB RID: 6075 RVA: 0x00039283 File Offset: 0x00037483
		[XmlElement("pivotArea", Order = 0)]
		public List<CT_PivotArea> pivotArea
		{
			get
			{
				return this.pivotAreaField;
			}
			set
			{
				this.pivotAreaField = value;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060017BC RID: 6076 RVA: 0x0003928C File Offset: 0x0003748C
		// (set) Token: 0x060017BD RID: 6077 RVA: 0x00039294 File Offset: 0x00037494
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

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x0003929D File Offset: 0x0003749D
		// (set) Token: 0x060017BF RID: 6079 RVA: 0x000392A5 File Offset: 0x000374A5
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

		// Token: 0x04000CB2 RID: 3250
		private List<CT_PivotArea> pivotAreaField;

		// Token: 0x04000CB3 RID: 3251
		private uint countField;

		// Token: 0x04000CB4 RID: 3252
		private bool countFieldSpecified;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200021F RID: 543
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Dimensions
	{
		// Token: 0x0600155F RID: 5471 RVA: 0x00033254 File Offset: 0x00031454
		public static CT_Dimensions Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Dimensions ct_Dimensions = new CT_Dimensions();
			if (node.Attributes["count"] != null)
			{
				ct_Dimensions.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_Dimensions.dimension = new List<CT_PivotDimension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dimension")
				{
					ct_Dimensions.dimension.Add(CT_PivotDimension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Dimensions;
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x00033310 File Offset: 0x00031510
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.dimension != null)
			{
				foreach (CT_PivotDimension ct_PivotDimension in this.dimension)
				{
					ct_PivotDimension.Write(sw, "dimension");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000333B0 File Offset: 0x000315B0
		public CT_Dimensions()
		{
			this.dimensionField = new List<CT_PivotDimension>();
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x000333C3 File Offset: 0x000315C3
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x000333CB File Offset: 0x000315CB
		[XmlElement("dimension", Order = 0)]
		public List<CT_PivotDimension> dimension
		{
			get
			{
				return this.dimensionField;
			}
			set
			{
				this.dimensionField = value;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x000333D4 File Offset: 0x000315D4
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x000333DC File Offset: 0x000315DC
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

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x000333E5 File Offset: 0x000315E5
		// (set) Token: 0x06001567 RID: 5479 RVA: 0x000333ED File Offset: 0x000315ED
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

		// Token: 0x04000B9A RID: 2970
		private List<CT_PivotDimension> dimensionField;

		// Token: 0x04000B9B RID: 2971
		private uint countField;

		// Token: 0x04000B9C RID: 2972
		private bool countFieldSpecified;
	}
}

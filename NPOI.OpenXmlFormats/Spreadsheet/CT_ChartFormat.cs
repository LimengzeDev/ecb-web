using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000243 RID: 579
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_ChartFormat
	{
		// Token: 0x060017C7 RID: 6087 RVA: 0x00039448 File Offset: 0x00037648
		public static CT_ChartFormat Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartFormat ct_ChartFormat = new CT_ChartFormat();
			if (node.Attributes["chart"] != null)
			{
				ct_ChartFormat.chart = XmlHelper.ReadUInt(node.Attributes["chart"]);
			}
			if (node.Attributes["format"] != null)
			{
				ct_ChartFormat.format = XmlHelper.ReadUInt(node.Attributes["format"]);
			}
			if (node.Attributes["series"] != null)
			{
				ct_ChartFormat.series = XmlHelper.ReadBool(node.Attributes["series"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotArea")
				{
					ct_ChartFormat.pivotArea = CT_PivotArea.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ChartFormat;
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0003954C File Offset: 0x0003774C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "chart", this.chart);
			XmlHelper.WriteAttribute(sw, "format", this.format);
			XmlHelper.WriteAttribute(sw, "series", this.series);
			sw.Write(">");
			if (this.pivotArea != null)
			{
				this.pivotArea.Write(sw, "pivotArea");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000395D2 File Offset: 0x000377D2
		public CT_ChartFormat()
		{
			this.pivotAreaField = new CT_PivotArea();
			this.seriesField = false;
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x000395EC File Offset: 0x000377EC
		// (set) Token: 0x060017CB RID: 6091 RVA: 0x000395F4 File Offset: 0x000377F4
		[XmlElement(Order = 0)]
		public CT_PivotArea pivotArea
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

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x000395FD File Offset: 0x000377FD
		// (set) Token: 0x060017CD RID: 6093 RVA: 0x00039605 File Offset: 0x00037805
		[XmlAttribute]
		public uint chart
		{
			get
			{
				return this.chartField;
			}
			set
			{
				this.chartField = value;
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x0003960E File Offset: 0x0003780E
		// (set) Token: 0x060017CF RID: 6095 RVA: 0x00039616 File Offset: 0x00037816
		[XmlAttribute]
		public uint format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x0003961F File Offset: 0x0003781F
		// (set) Token: 0x060017D1 RID: 6097 RVA: 0x00039627 File Offset: 0x00037827
		[DefaultValue(false)]
		[XmlAttribute]
		public bool series
		{
			get
			{
				return this.seriesField;
			}
			set
			{
				this.seriesField = value;
			}
		}

		// Token: 0x04000CC0 RID: 3264
		private CT_PivotArea pivotAreaField;

		// Token: 0x04000CC1 RID: 3265
		private uint chartField;

		// Token: 0x04000CC2 RID: 3266
		private uint formatField;

		// Token: 0x04000CC3 RID: 3267
		private bool seriesField;
	}
}

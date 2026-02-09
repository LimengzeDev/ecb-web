using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000036 RID: 54
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Line3DChart
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000266 RID: 614 RVA: 0x000088EC File Offset: 0x00006AEC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x000088F4 File Offset: 0x00006AF4
		[XmlElement(Order = 0)]
		public CT_Grouping grouping
		{
			get
			{
				return this.groupingField;
			}
			set
			{
				this.groupingField = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000268 RID: 616 RVA: 0x000088FD File Offset: 0x00006AFD
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00008905 File Offset: 0x00006B05
		[XmlElement(Order = 1)]
		public CT_Boolean varyColors
		{
			get
			{
				return this.varyColorsField;
			}
			set
			{
				this.varyColorsField = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000890E File Offset: 0x00006B0E
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00008916 File Offset: 0x00006B16
		[XmlElement("ser", Order = 2)]
		public List<CT_LineSer> ser
		{
			get
			{
				return this.serField;
			}
			set
			{
				this.serField = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000891F File Offset: 0x00006B1F
		// (set) Token: 0x0600026D RID: 621 RVA: 0x00008927 File Offset: 0x00006B27
		[XmlElement(Order = 3)]
		public CT_DLbls dLbls
		{
			get
			{
				return this.dLblsField;
			}
			set
			{
				this.dLblsField = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00008930 File Offset: 0x00006B30
		// (set) Token: 0x0600026F RID: 623 RVA: 0x00008938 File Offset: 0x00006B38
		[XmlElement(Order = 4)]
		public CT_ChartLines dropLines
		{
			get
			{
				return this.dropLinesField;
			}
			set
			{
				this.dropLinesField = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00008941 File Offset: 0x00006B41
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00008949 File Offset: 0x00006B49
		[XmlElement(Order = 5)]
		public CT_GapAmount gapDepth
		{
			get
			{
				return this.gapDepthField;
			}
			set
			{
				this.gapDepthField = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00008952 File Offset: 0x00006B52
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000895A File Offset: 0x00006B5A
		[XmlElement("axId", Order = 6)]
		public List<CT_UnsignedInt> axId
		{
			get
			{
				return this.axIdField;
			}
			set
			{
				this.axIdField = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00008963 File Offset: 0x00006B63
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000896B File Offset: 0x00006B6B
		[XmlElement(Order = 7)]
		public List<CT_Extension> extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00008974 File Offset: 0x00006B74
		public static CT_Line3DChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Line3DChart ct_Line3DChart = new CT_Line3DChart();
			ct_Line3DChart.ser = new List<CT_LineSer>();
			ct_Line3DChart.axId = new List<CT_UnsignedInt>();
			ct_Line3DChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "grouping")
				{
					ct_Line3DChart.grouping = CT_Grouping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_Line3DChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_Line3DChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dropLines")
				{
					ct_Line3DChart.dropLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gapDepth")
				{
					ct_Line3DChart.gapDepth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_Line3DChart.ser.Add(CT_LineSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_Line3DChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Line3DChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Line3DChart;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00008B28 File Offset: 0x00006D28
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.grouping != null)
			{
				this.grouping.Write(sw, "grouping");
			}
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.dropLines != null)
			{
				this.dropLines.Write(sw, "dropLines");
			}
			if (this.gapDepth != null)
			{
				this.gapDepth.Write(sw, "gapDepth");
			}
			if (this.ser != null)
			{
				foreach (CT_LineSer ct_LineSer in this.ser)
				{
					ct_LineSer.Write(sw, "ser");
				}
			}
			if (this.axId != null)
			{
				foreach (CT_UnsignedInt ct_UnsignedInt in this.axId)
				{
					ct_UnsignedInt.Write(sw, "axId");
				}
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x0400010E RID: 270
		private CT_Grouping groupingField;

		// Token: 0x0400010F RID: 271
		private CT_Boolean varyColorsField;

		// Token: 0x04000110 RID: 272
		private List<CT_LineSer> serField;

		// Token: 0x04000111 RID: 273
		private CT_DLbls dLblsField;

		// Token: 0x04000112 RID: 274
		private CT_ChartLines dropLinesField;

		// Token: 0x04000113 RID: 275
		private CT_GapAmount gapDepthField;

		// Token: 0x04000114 RID: 276
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x04000115 RID: 277
		private List<CT_Extension> extLstField;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000024 RID: 36
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_RadarChart
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00005914 File Offset: 0x00003B14
		public static CT_RadarChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RadarChart ct_RadarChart = new CT_RadarChart();
			ct_RadarChart.ser = new List<CT_RadarSer>();
			ct_RadarChart.axId = new List<CT_UnsignedInt>();
			ct_RadarChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "radarStyle")
				{
					ct_RadarChart.radarStyle = CT_RadarStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_RadarChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_RadarChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_RadarChart.ser.Add(CT_RadarSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_RadarChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_RadarChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RadarChart;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005A74 File Offset: 0x00003C74
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.radarStyle != null)
			{
				this.radarStyle.Write(sw, "radarStyle");
			}
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.ser != null)
			{
				foreach (CT_RadarSer ct_RadarSer in this.ser)
				{
					ct_RadarSer.Write(sw, "ser");
				}
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00005BEC File Offset: 0x00003DEC
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00005BF4 File Offset: 0x00003DF4
		[XmlElement(Order = 0)]
		public CT_RadarStyle radarStyle
		{
			get
			{
				return this.radarStyleField;
			}
			set
			{
				this.radarStyleField = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00005BFD File Offset: 0x00003DFD
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00005C05 File Offset: 0x00003E05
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00005C0E File Offset: 0x00003E0E
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00005C16 File Offset: 0x00003E16
		[XmlElement("ser", Order = 2)]
		public List<CT_RadarSer> ser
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00005C1F File Offset: 0x00003E1F
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00005C27 File Offset: 0x00003E27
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00005C30 File Offset: 0x00003E30
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00005C38 File Offset: 0x00003E38
		[XmlElement("axId", Order = 4)]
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

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00005C41 File Offset: 0x00003E41
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00005C49 File Offset: 0x00003E49
		[XmlElement(Order = 5)]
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

		// Token: 0x040000A6 RID: 166
		private CT_RadarStyle radarStyleField;

		// Token: 0x040000A7 RID: 167
		private CT_Boolean varyColorsField;

		// Token: 0x040000A8 RID: 168
		private List<CT_RadarSer> serField;

		// Token: 0x040000A9 RID: 169
		private CT_DLbls dLblsField;

		// Token: 0x040000AA RID: 170
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x040000AB RID: 171
		private List<CT_Extension> extLstField;
	}
}

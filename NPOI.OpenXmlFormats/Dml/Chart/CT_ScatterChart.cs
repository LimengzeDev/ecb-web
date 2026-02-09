using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000031 RID: 49
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_ScatterChart
	{
		// Token: 0x06000209 RID: 521 RVA: 0x000076E0 File Offset: 0x000058E0
		public static CT_ScatterChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ScatterChart ct_ScatterChart = new CT_ScatterChart();
			ct_ScatterChart.ser = new List<CT_ScatterSer>();
			ct_ScatterChart.axId = new List<CT_UnsignedInt>();
			ct_ScatterChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scatterStyle")
				{
					ct_ScatterChart.scatterStyle = CT_ScatterStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_ScatterChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_ScatterChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_ScatterChart.ser.Add(CT_ScatterSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_ScatterChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ScatterChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ScatterChart;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00007840 File Offset: 0x00005A40
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.scatterStyle != null)
			{
				this.scatterStyle.Write(sw, "scatterStyle");
			}
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.ser != null)
			{
				foreach (CT_ScatterSer ct_ScatterSer in this.ser)
				{
					ct_ScatterSer.Write(sw, "ser");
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

		// Token: 0x0600020B RID: 523 RVA: 0x000079B8 File Offset: 0x00005BB8
		public CT_ScatterStyle AddNewScatterStyle()
		{
			this.scatterStyleField = new CT_ScatterStyle();
			return this.scatterStyleField;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000079CC File Offset: 0x00005BCC
		public CT_UnsignedInt AddNewAxId()
		{
			if (this.axIdField == null)
			{
				this.axIdField = new List<CT_UnsignedInt>();
			}
			CT_UnsignedInt ct_UnsignedInt = new CT_UnsignedInt();
			this.axIdField.Add(ct_UnsignedInt);
			return ct_UnsignedInt;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00007A00 File Offset: 0x00005C00
		public CT_ScatterSer AddNewSer()
		{
			if (this.serField == null)
			{
				this.serField = new List<CT_ScatterSer>();
			}
			CT_ScatterSer ct_ScatterSer = new CT_ScatterSer();
			this.serField.Add(ct_ScatterSer);
			return ct_ScatterSer;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00007A33 File Offset: 0x00005C33
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00007A3B File Offset: 0x00005C3B
		[XmlElement(Order = 0)]
		public CT_ScatterStyle scatterStyle
		{
			get
			{
				return this.scatterStyleField;
			}
			set
			{
				this.scatterStyleField = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00007A44 File Offset: 0x00005C44
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00007A4C File Offset: 0x00005C4C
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00007A55 File Offset: 0x00005C55
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00007A5D File Offset: 0x00005C5D
		[XmlElement("ser", Order = 2)]
		public List<CT_ScatterSer> ser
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

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00007A66 File Offset: 0x00005C66
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00007A6E File Offset: 0x00005C6E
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00007A77 File Offset: 0x00005C77
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00007A7F File Offset: 0x00005C7F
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00007A88 File Offset: 0x00005C88
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00007A90 File Offset: 0x00005C90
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

		// Token: 0x040000EB RID: 235
		private CT_ScatterStyle scatterStyleField;

		// Token: 0x040000EC RID: 236
		private CT_Boolean varyColorsField;

		// Token: 0x040000ED RID: 237
		private List<CT_ScatterSer> serField;

		// Token: 0x040000EE RID: 238
		private CT_DLbls dLblsField;

		// Token: 0x040000EF RID: 239
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x040000F0 RID: 240
		private List<CT_Extension> extLstField;
	}
}

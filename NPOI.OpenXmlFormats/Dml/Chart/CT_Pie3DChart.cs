using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000025 RID: 37
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Pie3DChart
	{
		// Token: 0x0600017D RID: 381 RVA: 0x00005C5C File Offset: 0x00003E5C
		public static CT_Pie3DChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Pie3DChart ct_Pie3DChart = new CT_Pie3DChart();
			ct_Pie3DChart.ser = new List<CT_PieSer>();
			ct_Pie3DChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "varyColors")
				{
					ct_Pie3DChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_Pie3DChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_Pie3DChart.ser.Add(CT_PieSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Pie3DChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Pie3DChart;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00005D64 File Offset: 0x00003F64
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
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
				foreach (CT_PieSer ct_PieSer in this.ser)
				{
					ct_PieSer.Write(sw, "ser");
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00005E74 File Offset: 0x00004074
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00005E7C File Offset: 0x0000407C
		[XmlElement(Order = 0)]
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00005E85 File Offset: 0x00004085
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00005E8D File Offset: 0x0000408D
		[XmlElement("ser", Order = 1)]
		public List<CT_PieSer> ser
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00005E96 File Offset: 0x00004096
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00005E9E File Offset: 0x0000409E
		[XmlElement(Order = 2)]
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00005EA7 File Offset: 0x000040A7
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00005EAF File Offset: 0x000040AF
		[XmlElement(Order = 3)]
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

		// Token: 0x040000AC RID: 172
		private CT_Boolean varyColorsField;

		// Token: 0x040000AD RID: 173
		private List<CT_PieSer> serField;

		// Token: 0x040000AE RID: 174
		private CT_DLbls dLblsField;

		// Token: 0x040000AF RID: 175
		private List<CT_Extension> extLstField;
	}
}

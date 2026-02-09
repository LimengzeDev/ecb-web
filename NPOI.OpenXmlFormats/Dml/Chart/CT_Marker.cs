using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C7 RID: 199
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Marker
	{
		// Token: 0x0600079A RID: 1946 RVA: 0x00011BAC File Offset: 0x0000FDAC
		public static CT_Marker Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Marker ct_Marker = new CT_Marker();
			ct_Marker.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "symbol")
				{
					ct_Marker.symbol = CT_MarkerStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "size")
				{
					ct_Marker.size = CT_MarkerSize.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Marker.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Marker.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Marker;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00011CA4 File Offset: 0x0000FEA4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.symbol != null)
			{
				this.symbol.Write(sw, "symbol");
			}
			if (this.size != null)
			{
				this.size.Write(sw, "size");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00011D7C File Offset: 0x0000FF7C
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x00011D84 File Offset: 0x0000FF84
		[XmlElement(Order = 0)]
		public CT_MarkerStyle symbol
		{
			get
			{
				return this.symbolField;
			}
			set
			{
				this.symbolField = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00011D8D File Offset: 0x0000FF8D
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x00011D95 File Offset: 0x0000FF95
		[XmlElement(Order = 1)]
		public CT_MarkerSize size
		{
			get
			{
				return this.sizeField;
			}
			set
			{
				this.sizeField = value;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00011D9E File Offset: 0x0000FF9E
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00011DA6 File Offset: 0x0000FFA6
		[XmlElement(Order = 2)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00011DAF File Offset: 0x0000FFAF
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00011DB7 File Offset: 0x0000FFB7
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

		// Token: 0x060007A4 RID: 1956 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		public CT_MarkerStyle AddNewSymbol()
		{
			this.symbolField = new CT_MarkerStyle();
			return this.symbolField;
		}

		// Token: 0x04000437 RID: 1079
		private CT_MarkerStyle symbolField;

		// Token: 0x04000438 RID: 1080
		private CT_MarkerSize sizeField;

		// Token: 0x04000439 RID: 1081
		private CT_ShapeProperties spPrField;

		// Token: 0x0400043A RID: 1082
		private List<CT_Extension> extLstField;
	}
}

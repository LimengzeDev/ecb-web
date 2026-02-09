using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F9 RID: 249
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_PivotFmt
	{
		// Token: 0x0600094E RID: 2382 RVA: 0x00016BD8 File Offset: 0x00014DD8
		public static CT_PivotFmt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotFmt ct_PivotFmt = new CT_PivotFmt();
			ct_PivotFmt.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_PivotFmt.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_PivotFmt.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_PivotFmt.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "marker")
				{
					ct_PivotFmt.marker = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbl")
				{
					ct_PivotFmt.dLbl = CT_DLbl.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotFmt.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotFmt;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00016D18 File Offset: 0x00014F18
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.marker != null)
			{
				this.marker.Write(sw, "marker");
			}
			if (this.dLbl != null)
			{
				this.dLbl.Write(sw, "dLbl");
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

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00016E24 File Offset: 0x00015024
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x00016E2C File Offset: 0x0001502C
		[XmlElement(Order = 0)]
		public CT_UnsignedInt idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00016E35 File Offset: 0x00015035
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x00016E3D File Offset: 0x0001503D
		[XmlElement(Order = 1)]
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

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00016E46 File Offset: 0x00015046
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00016E4E File Offset: 0x0001504E
		[XmlElement(Order = 2)]
		public CT_TextBody txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00016E57 File Offset: 0x00015057
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x00016E5F File Offset: 0x0001505F
		[XmlElement(Order = 3)]
		public CT_Marker marker
		{
			get
			{
				return this.markerField;
			}
			set
			{
				this.markerField = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x00016E68 File Offset: 0x00015068
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x00016E70 File Offset: 0x00015070
		[XmlElement(Order = 4)]
		public CT_DLbl dLbl
		{
			get
			{
				return this.dLblField;
			}
			set
			{
				this.dLblField = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00016E79 File Offset: 0x00015079
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x00016E81 File Offset: 0x00015081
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

		// Token: 0x0400050B RID: 1291
		private CT_UnsignedInt idxField;

		// Token: 0x0400050C RID: 1292
		private CT_ShapeProperties spPrField;

		// Token: 0x0400050D RID: 1293
		private CT_TextBody txPrField;

		// Token: 0x0400050E RID: 1294
		private CT_Marker markerField;

		// Token: 0x0400050F RID: 1295
		private CT_DLbl dLblField;

		// Token: 0x04000510 RID: 1296
		private List<CT_Extension> extLstField;
	}
}

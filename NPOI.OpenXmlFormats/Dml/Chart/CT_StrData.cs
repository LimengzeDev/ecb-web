using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000AC RID: 172
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_StrData
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x0000F0E8 File Offset: 0x0000D2E8
		public static CT_StrData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StrData ct_StrData = new CT_StrData();
			ct_StrData.pt = new List<CT_StrVal>();
			ct_StrData.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ptCount")
				{
					ct_StrData.ptCount = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pt")
				{
					ct_StrData.pt.Add(CT_StrVal.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_StrData.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_StrData;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.ptCount != null)
			{
				this.ptCount.Write(sw, "ptCount");
			}
			if (this.pt != null)
			{
				foreach (CT_StrVal ct_StrVal in this.pt)
				{
					ct_StrVal.Write(sw, "pt");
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

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x0000F2C8 File Offset: 0x0000D4C8
		[XmlElement(Order = 0)]
		public CT_UnsignedInt ptCount
		{
			get
			{
				return this.ptCountField;
			}
			set
			{
				this.ptCountField = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0000F2D1 File Offset: 0x0000D4D1
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x0000F2D9 File Offset: 0x0000D4D9
		[XmlElement("pt", Order = 1)]
		public List<CT_StrVal> pt
		{
			get
			{
				return this.ptField;
			}
			set
			{
				this.ptField = value;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0000F2E2 File Offset: 0x0000D4E2
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0000F2EA File Offset: 0x0000D4EA
		[XmlElement(Order = 2)]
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

		// Token: 0x06000682 RID: 1666 RVA: 0x0000F2F3 File Offset: 0x0000D4F3
		public CT_UnsignedInt AddNewPtCount()
		{
			this.ptCount = new CT_UnsignedInt();
			return this.ptCount;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0000F308 File Offset: 0x0000D508
		public CT_StrVal AddNewPt()
		{
			if (this.pt == null)
			{
				this.pt = new List<CT_StrVal>();
			}
			CT_StrVal ct_StrVal = new CT_StrVal();
			this.pt.Add(ct_StrVal);
			return ct_StrVal;
		}

		// Token: 0x040003AE RID: 942
		private CT_UnsignedInt ptCountField;

		// Token: 0x040003AF RID: 943
		private List<CT_StrVal> ptField;

		// Token: 0x040003B0 RID: 944
		private List<CT_Extension> extLstField;
	}
}

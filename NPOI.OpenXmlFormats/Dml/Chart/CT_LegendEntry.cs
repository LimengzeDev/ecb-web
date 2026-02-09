using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000093 RID: 147
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_LegendEntry
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		public static CT_LegendEntry Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LegendEntry ct_LegendEntry = new CT_LegendEntry();
			ct_LegendEntry.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_LegendEntry.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "Item")
				{
					ct_LegendEntry.Item = new object();
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_LegendEntry.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_LegendEntry;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.Item != null)
			{
				sw.Write("<Item/>");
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000CB80 File Offset: 0x0000AD80
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0000CB88 File Offset: 0x0000AD88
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0000CB91 File Offset: 0x0000AD91
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0000CB99 File Offset: 0x0000AD99
		[XmlElement("txPr", typeof(CT_TextBody), Order = 1)]
		[XmlElement("delete", typeof(CT_Boolean), Order = 1)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000CBA2 File Offset: 0x0000ADA2
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0000CBAA File Offset: 0x0000ADAA
		[XmlArray(Order = 2)]
		[XmlArrayItem("ext", IsNullable = false)]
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

		// Token: 0x0400034D RID: 845
		private CT_UnsignedInt idxField;

		// Token: 0x0400034E RID: 846
		private object itemField;

		// Token: 0x0400034F RID: 847
		private List<CT_Extension> extLstField;
	}
}

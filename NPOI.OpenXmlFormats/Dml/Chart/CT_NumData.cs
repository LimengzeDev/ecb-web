using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E1 RID: 225
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_NumData
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x00013FE0 File Offset: 0x000121E0
		public static CT_NumData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumData ct_NumData = new CT_NumData();
			ct_NumData.pt = new List<CT_NumVal>();
			ct_NumData.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "formatCode")
				{
					ct_NumData.formatCode = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "ptCount")
				{
					ct_NumData.ptCount = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pt")
				{
					ct_NumData.pt.Add(CT_NumVal.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NumData.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_NumData;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x000140E8 File Offset: 0x000122E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.formatCode != null)
			{
				sw.Write(string.Format("<c:formatCode>{0}</c:formatCode>", this.formatCode));
			}
			if (this.ptCount != null)
			{
				this.ptCount.Write(sw, "ptCount");
			}
			if (this.pt != null)
			{
				foreach (CT_NumVal ct_NumVal in this.pt)
				{
					ct_NumVal.Write(sw, "pt");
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

		// Token: 0x06000876 RID: 2166 RVA: 0x00014204 File Offset: 0x00012404
		public CT_NumVal AddNewPt()
		{
			if (this.ptField == null)
			{
				this.ptField = new List<CT_NumVal>();
			}
			CT_NumVal ct_NumVal = new CT_NumVal();
			this.ptField.Add(ct_NumVal);
			return ct_NumVal;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00014237 File Offset: 0x00012437
		public CT_UnsignedInt AddNewPtCount()
		{
			this.ptCountField = new CT_UnsignedInt();
			return this.ptCountField;
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0001424A File Offset: 0x0001244A
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x00014252 File Offset: 0x00012452
		[XmlElement(Order = 0)]
		public string formatCode
		{
			get
			{
				return this.formatCodeField;
			}
			set
			{
				this.formatCodeField = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0001425B File Offset: 0x0001245B
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x00014263 File Offset: 0x00012463
		[XmlElement(Order = 1)]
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

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x0001426C File Offset: 0x0001246C
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x00014274 File Offset: 0x00012474
		[XmlElement("pt", Order = 2)]
		public List<CT_NumVal> pt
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

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x0001427D File Offset: 0x0001247D
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x00014285 File Offset: 0x00012485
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

		// Token: 0x040004B4 RID: 1204
		private string formatCodeField;

		// Token: 0x040004B5 RID: 1205
		private CT_UnsignedInt ptCountField;

		// Token: 0x040004B6 RID: 1206
		private List<CT_NumVal> ptField;

		// Token: 0x040004B7 RID: 1207
		private List<CT_Extension> extLstField;
	}
}

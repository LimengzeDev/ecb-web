using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E5 RID: 229
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MultiLvlStrRef
	{
		// Token: 0x060008A4 RID: 2212 RVA: 0x0001485C File Offset: 0x00012A5C
		public static CT_MultiLvlStrRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MultiLvlStrRef ct_MultiLvlStrRef = new CT_MultiLvlStrRef();
			ct_MultiLvlStrRef.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "f")
				{
					ct_MultiLvlStrRef.f = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "multiLvlStrCache")
				{
					ct_MultiLvlStrRef.multiLvlStrCache = CT_MultiLvlStrData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_MultiLvlStrRef.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MultiLvlStrRef;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0001492C File Offset: 0x00012B2C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.f != null)
			{
				sw.Write(string.Format("<c:f>{0}</c:f>", this.f));
			}
			if (this.multiLvlStrCache != null)
			{
				this.multiLvlStrCache.Write(sw, "multiLvlStrCache");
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

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x000149F8 File Offset: 0x00012BF8
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00014A00 File Offset: 0x00012C00
		[XmlElement(Order = 0)]
		public string f
		{
			get
			{
				return this.fField;
			}
			set
			{
				this.fField = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00014A09 File Offset: 0x00012C09
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x00014A11 File Offset: 0x00012C11
		[XmlElement(Order = 1)]
		public CT_MultiLvlStrData multiLvlStrCache
		{
			get
			{
				return this.multiLvlStrCacheField;
			}
			set
			{
				this.multiLvlStrCacheField = value;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00014A1A File Offset: 0x00012C1A
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x00014A22 File Offset: 0x00012C22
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

		// Token: 0x040004C3 RID: 1219
		private string fField;

		// Token: 0x040004C4 RID: 1220
		private CT_MultiLvlStrData multiLvlStrCacheField;

		// Token: 0x040004C5 RID: 1221
		private List<CT_Extension> extLstField;
	}
}

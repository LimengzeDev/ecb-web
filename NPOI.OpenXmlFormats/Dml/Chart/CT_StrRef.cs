using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000AB RID: 171
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_StrRef
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x0000EF04 File Offset: 0x0000D104
		public static CT_StrRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StrRef ct_StrRef = new CT_StrRef();
			ct_StrRef.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "f")
				{
					ct_StrRef.f = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "strCache")
				{
					ct_StrRef.strCache = CT_StrData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_StrRef.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_StrRef;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.f != null)
			{
				sw.Write(string.Format("<c:f>{0}</c:f>", this.f));
			}
			if (this.strCache != null)
			{
				this.strCache.Write(sw, "strCache");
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

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0000F098 File Offset: 0x0000D298
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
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

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0000F0A9 File Offset: 0x0000D2A9
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0000F0B1 File Offset: 0x0000D2B1
		[XmlElement(Order = 1)]
		public CT_StrData strCache
		{
			get
			{
				return this.strCacheField;
			}
			set
			{
				this.strCacheField = value;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0000F0BA File Offset: 0x0000D2BA
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0000F0C2 File Offset: 0x0000D2C2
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

		// Token: 0x06000678 RID: 1656 RVA: 0x0000F0CB File Offset: 0x0000D2CB
		public CT_StrData AddNewStrCache()
		{
			this.strCache = new CT_StrData();
			return this.strCache;
		}

		// Token: 0x040003AB RID: 939
		private string fField;

		// Token: 0x040003AC RID: 940
		private CT_StrData strCacheField;

		// Token: 0x040003AD RID: 941
		private List<CT_Extension> extLstField;
	}
}

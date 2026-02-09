using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E3 RID: 227
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_NumRef
	{
		// Token: 0x0600088A RID: 2186 RVA: 0x00014414 File Offset: 0x00012614
		public static CT_NumRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumRef ct_NumRef = new CT_NumRef();
			ct_NumRef.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "f")
				{
					ct_NumRef.f = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "numCache")
				{
					ct_NumRef.numCache = CT_NumData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NumRef.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_NumRef;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000144E4 File Offset: 0x000126E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.f != null)
			{
				sw.Write(string.Format("<c:f>{0}</c:f>", this.f));
			}
			if (this.numCache != null)
			{
				this.numCache.Write(sw, "numCache");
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

		// Token: 0x0600088C RID: 2188 RVA: 0x000145A8 File Offset: 0x000127A8
		public CT_NumData AddNewNumCache()
		{
			this.numCacheField = new CT_NumData();
			return this.numCacheField;
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x000145BB File Offset: 0x000127BB
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x000145C3 File Offset: 0x000127C3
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

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x000145CC File Offset: 0x000127CC
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x000145D4 File Offset: 0x000127D4
		[XmlElement(Order = 1)]
		public CT_NumData numCache
		{
			get
			{
				return this.numCacheField;
			}
			set
			{
				this.numCacheField = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x000145DD File Offset: 0x000127DD
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x000145E5 File Offset: 0x000127E5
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

		// Token: 0x040004BB RID: 1211
		private string fField;

		// Token: 0x040004BC RID: 1212
		private CT_NumData numCacheField;

		// Token: 0x040004BD RID: 1213
		private List<CT_Extension> extLstField;
	}
}

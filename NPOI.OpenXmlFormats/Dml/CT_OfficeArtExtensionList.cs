using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D1 RID: 977
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_OfficeArtExtensionList
	{
		// Token: 0x06002660 RID: 9824 RVA: 0x00068C9B File Offset: 0x00066E9B
		public CT_OfficeArtExtensionList()
		{
			this.extField = new List<CT_OfficeArtExtension>();
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x00068CB0 File Offset: 0x00066EB0
		public static CT_OfficeArtExtensionList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OfficeArtExtensionList ct_OfficeArtExtensionList = new CT_OfficeArtExtensionList();
			ct_OfficeArtExtensionList.ext = new List<CT_OfficeArtExtension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ext")
				{
					ct_OfficeArtExtensionList.ext.Add(CT_OfficeArtExtension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_OfficeArtExtensionList;
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x00068D40 File Offset: 0x00066F40
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.ext != null)
			{
				foreach (CT_OfficeArtExtension ct_OfficeArtExtension in this.ext)
				{
					ct_OfficeArtExtension.Write(sw, "ext");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x00068DD0 File Offset: 0x00066FD0
		// (set) Token: 0x06002664 RID: 9828 RVA: 0x00068DD8 File Offset: 0x00066FD8
		[XmlElement("ext", Order = 0)]
		public List<CT_OfficeArtExtension> ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x04001877 RID: 6263
		private List<CT_OfficeArtExtension> extField;
	}
}

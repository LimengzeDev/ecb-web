using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200015A RID: 346
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_FontScheme
	{
		// Token: 0x06000DCE RID: 3534 RVA: 0x0001E324 File Offset: 0x0001C524
		public static CT_FontScheme Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FontScheme ct_FontScheme = new CT_FontScheme();
			ct_FontScheme.name = XmlHelper.ReadString(node.Attributes["name"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "majorFont")
				{
					ct_FontScheme.majorFont = CT_FontCollection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorFont")
				{
					ct_FontScheme.minorFont = CT_FontCollection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_FontScheme.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FontScheme;
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0001E400 File Offset: 0x0001C600
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			if (this.majorFont != null)
			{
				this.majorFont.Write(sw, "majorFont");
			}
			if (this.minorFont != null)
			{
				this.minorFont.Write(sw, "minorFont");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0001E49E File Offset: 0x0001C69E
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0001E4A6 File Offset: 0x0001C6A6
		[XmlElement(Order = 0)]
		public CT_FontCollection majorFont
		{
			get
			{
				return this.majorFontField;
			}
			set
			{
				this.majorFontField = value;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0001E4AF File Offset: 0x0001C6AF
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x0001E4B7 File Offset: 0x0001C6B7
		[XmlElement(Order = 1)]
		public CT_FontCollection minorFont
		{
			get
			{
				return this.minorFontField;
			}
			set
			{
				this.minorFontField = value;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0001E4C0 File Offset: 0x0001C6C0
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x0001E4C8 File Offset: 0x0001C6C8
		[XmlElement(Order = 2)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0001E4D1 File Offset: 0x0001C6D1
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x0001E4D9 File Offset: 0x0001C6D9
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04000712 RID: 1810
		private CT_FontCollection majorFontField;

		// Token: 0x04000713 RID: 1811
		private CT_FontCollection minorFontField;

		// Token: 0x04000714 RID: 1812
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000715 RID: 1813
		private string nameField;
	}
}

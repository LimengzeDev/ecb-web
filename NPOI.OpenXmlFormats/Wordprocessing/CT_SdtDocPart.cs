using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000332 RID: 818
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtDocPart
	{
		// Token: 0x0600224F RID: 8783 RVA: 0x00055FC4 File Offset: 0x000541C4
		public static CT_SdtDocPart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtDocPart ct_SdtDocPart = new CT_SdtDocPart();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "docPartGallery")
				{
					ct_SdtDocPart.docPartGallery = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "docPartCategory")
				{
					ct_SdtDocPart.docPartCategory = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "docPartUnique")
				{
					ct_SdtDocPart.docPartUnique = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SdtDocPart;
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x00056084 File Offset: 0x00054284
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.docPartGallery != null)
			{
				this.docPartGallery.Write(sw, "docPartGallery");
			}
			if (this.docPartCategory != null)
			{
				this.docPartCategory.Write(sw, "docPartCategory");
			}
			if (this.docPartUnique != null)
			{
				this.docPartUnique.Write(sw, "docPartUnique");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x00056109 File Offset: 0x00054309
		// (set) Token: 0x06002252 RID: 8786 RVA: 0x00056111 File Offset: 0x00054311
		[XmlElement(Order = 0)]
		public CT_String docPartGallery
		{
			get
			{
				return this.docPartGalleryField;
			}
			set
			{
				this.docPartGalleryField = value;
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x0005611A File Offset: 0x0005431A
		// (set) Token: 0x06002254 RID: 8788 RVA: 0x00056122 File Offset: 0x00054322
		[XmlElement(Order = 1)]
		public CT_String docPartCategory
		{
			get
			{
				return this.docPartCategoryField;
			}
			set
			{
				this.docPartCategoryField = value;
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x0005612B File Offset: 0x0005432B
		// (set) Token: 0x06002256 RID: 8790 RVA: 0x00056133 File Offset: 0x00054333
		[XmlElement(Order = 2)]
		public CT_OnOff docPartUnique
		{
			get
			{
				return this.docPartUniqueField;
			}
			set
			{
				this.docPartUniqueField = value;
			}
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x0005613C File Offset: 0x0005433C
		public CT_String AddNewDocPartGallery()
		{
			if (this.docPartGalleryField == null)
			{
				this.docPartGalleryField = new CT_String();
			}
			return this.docPartGalleryField;
		}

		// Token: 0x0400130F RID: 4879
		private CT_String docPartGalleryField;

		// Token: 0x04001310 RID: 4880
		private CT_String docPartCategoryField;

		// Token: 0x04001311 RID: 4881
		private CT_OnOff docPartUniqueField;
	}
}

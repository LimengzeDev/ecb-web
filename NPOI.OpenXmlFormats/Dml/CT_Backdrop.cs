using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000178 RID: 376
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Backdrop
	{
		// Token: 0x06000E94 RID: 3732 RVA: 0x000203F8 File Offset: 0x0001E5F8
		public static CT_Backdrop Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Backdrop ct_Backdrop = new CT_Backdrop();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "anchor")
				{
					ct_Backdrop.anchor = CT_Point3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "norm")
				{
					ct_Backdrop.norm = CT_Vector3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "up")
				{
					ct_Backdrop.up = CT_Vector3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Backdrop.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Backdrop;
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x000204E0 File Offset: 0x0001E6E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.anchor != null)
			{
				this.anchor.Write(sw, "anchor");
			}
			if (this.norm != null)
			{
				this.norm.Write(sw, "norm");
			}
			if (this.up != null)
			{
				this.up.Write(sw, "up");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x0002057E File Offset: 0x0001E77E
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00020586 File Offset: 0x0001E786
		[XmlElement(Order = 0)]
		public CT_Point3D anchor
		{
			get
			{
				return this.anchorField;
			}
			set
			{
				this.anchorField = value;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x0002058F File Offset: 0x0001E78F
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00020597 File Offset: 0x0001E797
		[XmlElement(Order = 1)]
		public CT_Vector3D norm
		{
			get
			{
				return this.normField;
			}
			set
			{
				this.normField = value;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x000205A0 File Offset: 0x0001E7A0
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x000205A8 File Offset: 0x0001E7A8
		[XmlElement(Order = 2)]
		public CT_Vector3D up
		{
			get
			{
				return this.upField;
			}
			set
			{
				this.upField = value;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x000205B1 File Offset: 0x0001E7B1
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x000205B9 File Offset: 0x0001E7B9
		[XmlElement(Order = 3)]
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

		// Token: 0x040007B5 RID: 1973
		private CT_Point3D anchorField;

		// Token: 0x040007B6 RID: 1974
		private CT_Vector3D normField;

		// Token: 0x040007B7 RID: 1975
		private CT_Vector3D upField;

		// Token: 0x040007B8 RID: 1976
		private CT_OfficeArtExtensionList extLstField;
	}
}

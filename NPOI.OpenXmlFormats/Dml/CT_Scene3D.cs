using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000177 RID: 375
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Scene3D
	{
		// Token: 0x06000E89 RID: 3721 RVA: 0x00020224 File Offset: 0x0001E424
		public static CT_Scene3D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Scene3D ct_Scene3D = new CT_Scene3D();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "camera")
				{
					ct_Scene3D.camera = CT_Camera.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lightRig")
				{
					ct_Scene3D.lightRig = CT_LightRig.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "backdrop")
				{
					ct_Scene3D.backdrop = CT_Backdrop.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Scene3D.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Scene3D;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0002030C File Offset: 0x0001E50C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.camera != null)
			{
				this.camera.Write(sw, "camera");
			}
			if (this.lightRig != null)
			{
				this.lightRig.Write(sw, "lightRig");
			}
			if (this.backdrop != null)
			{
				this.backdrop.Write(sw, "backdrop");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x000203AA File Offset: 0x0001E5AA
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x000203B2 File Offset: 0x0001E5B2
		[XmlElement(Order = 0)]
		public CT_Camera camera
		{
			get
			{
				return this.cameraField;
			}
			set
			{
				this.cameraField = value;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x000203BB File Offset: 0x0001E5BB
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x000203C3 File Offset: 0x0001E5C3
		[XmlElement(Order = 1)]
		public CT_LightRig lightRig
		{
			get
			{
				return this.lightRigField;
			}
			set
			{
				this.lightRigField = value;
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x000203CC File Offset: 0x0001E5CC
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x000203D4 File Offset: 0x0001E5D4
		[XmlElement(Order = 2)]
		public CT_Backdrop backdrop
		{
			get
			{
				return this.backdropField;
			}
			set
			{
				this.backdropField = value;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000203DD File Offset: 0x0001E5DD
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x000203E5 File Offset: 0x0001E5E5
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

		// Token: 0x040007B1 RID: 1969
		private CT_Camera cameraField;

		// Token: 0x040007B2 RID: 1970
		private CT_LightRig lightRigField;

		// Token: 0x040007B3 RID: 1971
		private CT_Backdrop backdropField;

		// Token: 0x040007B4 RID: 1972
		private CT_OfficeArtExtensionList extLstField;
	}
}

using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000159 RID: 345
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_EffectStyleItem
	{
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0001E150 File Offset: 0x0001C350
		public static CT_EffectStyleItem Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EffectStyleItem ct_EffectStyleItem = new CT_EffectStyleItem();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "effectLst")
				{
					ct_EffectStyleItem.effectLst = CT_EffectList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectDag")
				{
					ct_EffectStyleItem.effectDag = CT_EffectContainer.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scene3d")
				{
					ct_EffectStyleItem.scene3d = CT_Scene3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sp3d")
				{
					ct_EffectStyleItem.sp3d = CT_Shape3D.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_EffectStyleItem;
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0001E238 File Offset: 0x0001C438
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.effectLst != null)
			{
				this.effectLst.Write(sw, "effectLst");
			}
			if (this.effectDag != null)
			{
				this.effectDag.Write(sw, "effectDag");
			}
			if (this.scene3d != null)
			{
				this.scene3d.Write(sw, "scene3d");
			}
			if (this.sp3d != null)
			{
				this.sp3d.Write(sw, "sp3d");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0001E2DE File Offset: 0x0001C4DE
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0001E2E6 File Offset: 0x0001C4E6
		[XmlElement(Order = 0)]
		public CT_EffectList effectLst
		{
			get
			{
				return this.effectLstField;
			}
			set
			{
				this.effectLstField = value;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0001E2EF File Offset: 0x0001C4EF
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x0001E2F7 File Offset: 0x0001C4F7
		[XmlElement(Order = 1)]
		public CT_EffectContainer effectDag
		{
			get
			{
				return this.effectDagField;
			}
			set
			{
				this.effectDagField = value;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0001E300 File Offset: 0x0001C500
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x0001E308 File Offset: 0x0001C508
		[XmlElement(Order = 2)]
		public CT_Scene3D scene3d
		{
			get
			{
				return this.scene3dField;
			}
			set
			{
				this.scene3dField = value;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0001E311 File Offset: 0x0001C511
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x0001E319 File Offset: 0x0001C519
		[XmlElement(Order = 3)]
		public CT_Shape3D sp3d
		{
			get
			{
				return this.sp3dField;
			}
			set
			{
				this.sp3dField = value;
			}
		}

		// Token: 0x0400070E RID: 1806
		private CT_EffectList effectLstField;

		// Token: 0x0400070F RID: 1807
		private CT_EffectContainer effectDagField;

		// Token: 0x04000710 RID: 1808
		private CT_Scene3D scene3dField;

		// Token: 0x04000711 RID: 1809
		private CT_Shape3D sp3dField;
	}
}

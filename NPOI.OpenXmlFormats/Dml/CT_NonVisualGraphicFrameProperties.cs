using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000417 RID: 1047
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_NonVisualGraphicFrameProperties
	{
		// Token: 0x060028A0 RID: 10400 RVA: 0x0006D74C File Offset: 0x0006B94C
		public static CT_NonVisualGraphicFrameProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualGraphicFrameProperties ct_NonVisualGraphicFrameProperties = new CT_NonVisualGraphicFrameProperties();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "graphicFrameLocks")
				{
					ct_NonVisualGraphicFrameProperties.graphicFrameLocks = CT_GraphicalObjectFrameLocking.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualGraphicFrameProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualGraphicFrameProperties;
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x0006D7EC File Offset: 0x0006B9EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.graphicFrameLocks != null)
			{
				this.graphicFrameLocks.Write(sw, "graphicFrameLocks");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x0006D858 File Offset: 0x0006BA58
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x0006D860 File Offset: 0x0006BA60
		[XmlElement(Order = 0)]
		public CT_GraphicalObjectFrameLocking graphicFrameLocks
		{
			get
			{
				return this.graphicFrameLocksField;
			}
			set
			{
				this.graphicFrameLocksField = value;
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x060028A4 RID: 10404 RVA: 0x0006D869 File Offset: 0x0006BA69
		// (set) Token: 0x060028A5 RID: 10405 RVA: 0x0006D871 File Offset: 0x0006BA71
		[XmlElement(Order = 1)]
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

		// Token: 0x04001A96 RID: 6806
		private CT_GraphicalObjectFrameLocking graphicFrameLocksField;

		// Token: 0x04001A97 RID: 6807
		private CT_OfficeArtExtensionList extLstField;
	}
}

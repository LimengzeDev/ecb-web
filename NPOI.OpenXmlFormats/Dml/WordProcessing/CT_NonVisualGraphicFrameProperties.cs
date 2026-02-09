using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000182 RID: 386
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot("inline", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = false)]
	[Serializable]
	public class CT_NonVisualGraphicFrameProperties
	{
		// Token: 0x06000EE3 RID: 3811 RVA: 0x000210A8 File Offset: 0x0001F2A8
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

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00021148 File Offset: 0x0001F348
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			sw.Write(">");
			if (this.graphicFrameLocks != null)
			{
				this.graphicFrameLocks.Write(sw, "graphicFrameLocks");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</wp:{0}>", nodeName));
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x000211B4 File Offset: 0x0001F3B4
		// (set) Token: 0x06000EE6 RID: 3814 RVA: 0x000211BC File Offset: 0x0001F3BC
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

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x000211C5 File Offset: 0x0001F3C5
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x000211CD File Offset: 0x0001F3CD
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

		// Token: 0x04000833 RID: 2099
		private CT_GraphicalObjectFrameLocking graphicFrameLocksField;

		// Token: 0x04000834 RID: 2100
		private CT_OfficeArtExtensionList extLstField;
	}
}

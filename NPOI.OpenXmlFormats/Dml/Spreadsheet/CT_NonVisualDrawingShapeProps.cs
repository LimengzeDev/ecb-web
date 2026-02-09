using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200011F RID: 287
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NonVisualDrawingShapeProps
	{
		// Token: 0x06000AC1 RID: 2753 RVA: 0x00019388 File Offset: 0x00017588
		public static CT_NonVisualDrawingShapeProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualDrawingShapeProps ct_NonVisualDrawingShapeProps = new CT_NonVisualDrawingShapeProps();
			ct_NonVisualDrawingShapeProps.txBox = XmlHelper.ReadBool(node.Attributes["txBox"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spLocks")
				{
					ct_NonVisualDrawingShapeProps.spLocks = CT_ShapeLocking.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualDrawingShapeProps.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualDrawingShapeProps;
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00019444 File Offset: 0x00017644
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "txBox", this.txBox, false);
			sw.Write(">");
			if (this.spLocks != null)
			{
				this.spLocks.Write(sw, "spLocks");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x000194C2 File Offset: 0x000176C2
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x000194CA File Offset: 0x000176CA
		[XmlElement(Order = 0)]
		public CT_ShapeLocking spLocks
		{
			get
			{
				return this.spLocksField;
			}
			set
			{
				this.spLocksField = value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x000194D3 File Offset: 0x000176D3
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x000194DB File Offset: 0x000176DB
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

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x000194E4 File Offset: 0x000176E4
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x000194EC File Offset: 0x000176EC
		[XmlAttribute]
		[DefaultValue(false)]
		public bool txBox
		{
			get
			{
				return this.txBoxField;
			}
			set
			{
				this.txBoxField = value;
			}
		}

		// Token: 0x0400058F RID: 1423
		private CT_ShapeLocking spLocksField;

		// Token: 0x04000590 RID: 1424
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000591 RID: 1425
		private bool txBoxField;
	}
}

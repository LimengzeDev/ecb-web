using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000413 RID: 1043
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NonVisualDrawingShapeProps
	{
		// Token: 0x0600287A RID: 10362 RVA: 0x0006D128 File Offset: 0x0006B328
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

		// Token: 0x0600287B RID: 10363 RVA: 0x0006D1E4 File Offset: 0x0006B3E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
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
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x0006D262 File Offset: 0x0006B462
		// (set) Token: 0x0600287D RID: 10365 RVA: 0x0006D26A File Offset: 0x0006B46A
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

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x0006D273 File Offset: 0x0006B473
		// (set) Token: 0x0600287F RID: 10367 RVA: 0x0006D27B File Offset: 0x0006B47B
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

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x0006D284 File Offset: 0x0006B484
		// (set) Token: 0x06002881 RID: 10369 RVA: 0x0006D28C File Offset: 0x0006B48C
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x04001A8A RID: 6794
		private CT_ShapeLocking spLocksField;

		// Token: 0x04001A8B RID: 6795
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A8C RID: 6796
		private bool txBoxField;
	}
}

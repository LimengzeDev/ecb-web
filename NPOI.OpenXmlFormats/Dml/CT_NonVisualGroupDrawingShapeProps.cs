using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000416 RID: 1046
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NonVisualGroupDrawingShapeProps
	{
		// Token: 0x06002898 RID: 10392 RVA: 0x0006D60C File Offset: 0x0006B80C
		public static CT_NonVisualGroupDrawingShapeProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualGroupDrawingShapeProps ct_NonVisualGroupDrawingShapeProps = new CT_NonVisualGroupDrawingShapeProps();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "grpSpLocks")
				{
					ct_NonVisualGroupDrawingShapeProps.grpSpLocks = CT_GroupLocking.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualGroupDrawingShapeProps.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualGroupDrawingShapeProps;
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x0006D6AC File Offset: 0x0006B8AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.grpSpLocks != null)
			{
				this.grpSpLocks.Write(sw, "grpSpLocks");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x0600289B RID: 10395 RVA: 0x0006D720 File Offset: 0x0006B920
		// (set) Token: 0x0600289C RID: 10396 RVA: 0x0006D728 File Offset: 0x0006B928
		[XmlElement(Order = 0)]
		public CT_GroupLocking grpSpLocks
		{
			get
			{
				return this.grpSpLocksField;
			}
			set
			{
				this.grpSpLocksField = value;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x0600289D RID: 10397 RVA: 0x0006D731 File Offset: 0x0006B931
		// (set) Token: 0x0600289E RID: 10398 RVA: 0x0006D739 File Offset: 0x0006B939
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

		// Token: 0x04001A94 RID: 6804
		private CT_GroupLocking grpSpLocksField;

		// Token: 0x04001A95 RID: 6805
		private CT_OfficeArtExtensionList extLstField;
	}
}

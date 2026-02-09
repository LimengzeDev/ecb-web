using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000453 RID: 1107
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_StretchInfoProperties
	{
		// Token: 0x06002C1F RID: 11295 RVA: 0x00074E4C File Offset: 0x0007304C
		public static CT_StretchInfoProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StretchInfoProperties ct_StretchInfoProperties = new CT_StretchInfoProperties();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fillRect")
				{
					ct_StretchInfoProperties.fillRect = CT_RelativeRect.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_StretchInfoProperties;
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x00074ECC File Offset: 0x000730CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.fillRect != null)
			{
				this.fillRect.Write(sw, "fillRect");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x00074F1F File Offset: 0x0007311F
		public CT_RelativeRect AddNewFillRect()
		{
			this.fillRectField = new CT_RelativeRect();
			return this.fillRectField;
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06002C22 RID: 11298 RVA: 0x00074F32 File Offset: 0x00073132
		// (set) Token: 0x06002C23 RID: 11299 RVA: 0x00074F3A File Offset: 0x0007313A
		[XmlElement(Order = 0)]
		public CT_RelativeRect fillRect
		{
			get
			{
				return this.fillRectField;
			}
			set
			{
				this.fillRectField = value;
			}
		}

		// Token: 0x04001C18 RID: 7192
		private CT_RelativeRect fillRectField;
	}
}

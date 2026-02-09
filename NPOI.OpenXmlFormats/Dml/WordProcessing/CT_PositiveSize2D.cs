using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000180 RID: 384
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot("inline", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = false)]
	[Serializable]
	public class CT_PositiveSize2D
	{
		// Token: 0x06000EC8 RID: 3784 RVA: 0x00020D08 File Offset: 0x0001EF08
		public static CT_PositiveSize2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PositiveSize2D
			{
				cx = XmlHelper.ReadLong(node.Attributes["cx"]),
				cy = XmlHelper.ReadLong(node.Attributes["cy"])
			};
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00020D58 File Offset: 0x0001EF58
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "cx", (double)this.cx, true);
			XmlHelper.WriteAttribute(sw, "cy", (double)this.cy, true);
			sw.Write("/>");
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00020DA7 File Offset: 0x0001EFA7
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x00020DAF File Offset: 0x0001EFAF
		[XmlAttribute]
		public long cx
		{
			get
			{
				return this.cxField;
			}
			set
			{
				this.cxField = value;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00020DB8 File Offset: 0x0001EFB8
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00020DC0 File Offset: 0x0001EFC0
		[XmlAttribute]
		public long cy
		{
			get
			{
				return this.cyField;
			}
			set
			{
				this.cyField = value;
			}
		}

		// Token: 0x0400082A RID: 2090
		private long cxField;

		// Token: 0x0400082B RID: 2091
		private long cyField;
	}
}

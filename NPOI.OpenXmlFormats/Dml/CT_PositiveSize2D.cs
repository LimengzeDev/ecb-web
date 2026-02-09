using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003C1 RID: 961
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PositiveSize2D
	{
		// Token: 0x0600261D RID: 9757 RVA: 0x000667C8 File Offset: 0x000649C8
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

		// Token: 0x0600261E RID: 9758 RVA: 0x00066818 File Offset: 0x00064A18
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "cx", (double)this.cx, true);
			XmlHelper.WriteAttribute(sw, "cy", (double)this.cy, true);
			sw.Write("/>");
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x00066867 File Offset: 0x00064A67
		// (set) Token: 0x06002620 RID: 9760 RVA: 0x0006686F File Offset: 0x00064A6F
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

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06002621 RID: 9761 RVA: 0x00066878 File Offset: 0x00064A78
		// (set) Token: 0x06002622 RID: 9762 RVA: 0x00066880 File Offset: 0x00064A80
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

		// Token: 0x04001782 RID: 6018
		private long cxField;

		// Token: 0x04001783 RID: 6019
		private long cyField;
	}
}

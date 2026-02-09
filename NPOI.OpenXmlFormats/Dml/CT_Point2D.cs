using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003C0 RID: 960
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Point2D
	{
		// Token: 0x06002616 RID: 9750 RVA: 0x000666FC File Offset: 0x000648FC
		public static CT_Point2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Point2D
			{
				x = XmlHelper.ReadLong(node.Attributes["x"]),
				y = XmlHelper.ReadLong(node.Attributes["y"])
			};
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x0006674C File Offset: 0x0006494C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "x", (double)this.x, true);
			XmlHelper.WriteAttribute(sw, "y", (double)this.y, true);
			sw.Write("/>");
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06002618 RID: 9752 RVA: 0x0006679B File Offset: 0x0006499B
		// (set) Token: 0x06002619 RID: 9753 RVA: 0x000667A3 File Offset: 0x000649A3
		[XmlAttribute]
		public long x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x0600261A RID: 9754 RVA: 0x000667AC File Offset: 0x000649AC
		// (set) Token: 0x0600261B RID: 9755 RVA: 0x000667B4 File Offset: 0x000649B4
		[XmlAttribute]
		public long y
		{
			get
			{
				return this.yField;
			}
			set
			{
				this.yField = value;
			}
		}

		// Token: 0x04001780 RID: 6016
		private long xField;

		// Token: 0x04001781 RID: 6017
		private long yField;
	}
}

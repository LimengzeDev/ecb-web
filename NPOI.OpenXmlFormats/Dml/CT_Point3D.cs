using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D5 RID: 981
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Point3D
	{
		// Token: 0x0600268E RID: 9870 RVA: 0x00069394 File Offset: 0x00067594
		public static CT_Point3D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Point3D
			{
				x = XmlHelper.ReadLong(node.Attributes["x"]),
				y = XmlHelper.ReadLong(node.Attributes["y"]),
				z = XmlHelper.ReadLong(node.Attributes["z"])
			};
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x00069400 File Offset: 0x00067600
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "x", (double)this.x);
			XmlHelper.WriteAttribute(sw, "y", (double)this.y);
			XmlHelper.WriteAttribute(sw, "z", (double)this.z);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06002690 RID: 9872 RVA: 0x00069470 File Offset: 0x00067670
		// (set) Token: 0x06002691 RID: 9873 RVA: 0x00069478 File Offset: 0x00067678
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

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06002692 RID: 9874 RVA: 0x00069481 File Offset: 0x00067681
		// (set) Token: 0x06002693 RID: 9875 RVA: 0x00069489 File Offset: 0x00067689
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

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x00069492 File Offset: 0x00067692
		// (set) Token: 0x06002695 RID: 9877 RVA: 0x0006949A File Offset: 0x0006769A
		[XmlAttribute]
		public long z
		{
			get
			{
				return this.zField;
			}
			set
			{
				this.zField = value;
			}
		}

		// Token: 0x04001886 RID: 6278
		private long xField;

		// Token: 0x04001887 RID: 6279
		private long yField;

		// Token: 0x04001888 RID: 6280
		private long zField;
	}
}

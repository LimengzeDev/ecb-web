using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D6 RID: 982
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Vector3D
	{
		// Token: 0x06002697 RID: 9879 RVA: 0x000694AC File Offset: 0x000676AC
		public static CT_Vector3D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Vector3D
			{
				dx = XmlHelper.ReadLong(node.Attributes["dx"]),
				dy = XmlHelper.ReadLong(node.Attributes["dy"]),
				dz = XmlHelper.ReadLong(node.Attributes["dz"])
			};
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x00069518 File Offset: 0x00067718
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "dx", (double)this.dx);
			XmlHelper.WriteAttribute(sw, "dy", (double)this.dy);
			XmlHelper.WriteAttribute(sw, "dz", (double)this.dz);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06002699 RID: 9881 RVA: 0x00069588 File Offset: 0x00067788
		// (set) Token: 0x0600269A RID: 9882 RVA: 0x00069590 File Offset: 0x00067790
		[XmlAttribute]
		public long dx
		{
			get
			{
				return this.dxField;
			}
			set
			{
				this.dxField = value;
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x00069599 File Offset: 0x00067799
		// (set) Token: 0x0600269C RID: 9884 RVA: 0x000695A1 File Offset: 0x000677A1
		[XmlAttribute]
		public long dy
		{
			get
			{
				return this.dyField;
			}
			set
			{
				this.dyField = value;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x000695AA File Offset: 0x000677AA
		// (set) Token: 0x0600269E RID: 9886 RVA: 0x000695B2 File Offset: 0x000677B2
		[XmlAttribute]
		public long dz
		{
			get
			{
				return this.dzField;
			}
			set
			{
				this.dzField = value;
			}
		}

		// Token: 0x04001889 RID: 6281
		private long dxField;

		// Token: 0x0400188A RID: 6282
		private long dyField;

		// Token: 0x0400188B RID: 6283
		private long dzField;
	}
}

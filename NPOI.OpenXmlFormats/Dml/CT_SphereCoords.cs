using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D7 RID: 983
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SphereCoords
	{
		// Token: 0x060026A0 RID: 9888 RVA: 0x000695C4 File Offset: 0x000677C4
		public static CT_SphereCoords Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SphereCoords
			{
				lat = XmlHelper.ReadInt(node.Attributes["lat"]),
				lon = XmlHelper.ReadInt(node.Attributes["lon"]),
				rev = XmlHelper.ReadInt(node.Attributes["rev"])
			};
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x00069630 File Offset: 0x00067830
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "lat", this.lat);
			XmlHelper.WriteAttribute(sw, "lon", this.lon);
			XmlHelper.WriteAttribute(sw, "rev", this.rev);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x0006969D File Offset: 0x0006789D
		// (set) Token: 0x060026A3 RID: 9891 RVA: 0x000696A5 File Offset: 0x000678A5
		[XmlAttribute]
		public int lat
		{
			get
			{
				return this.latField;
			}
			set
			{
				this.latField = value;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x000696AE File Offset: 0x000678AE
		// (set) Token: 0x060026A5 RID: 9893 RVA: 0x000696B6 File Offset: 0x000678B6
		[XmlAttribute]
		public int lon
		{
			get
			{
				return this.lonField;
			}
			set
			{
				this.lonField = value;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060026A6 RID: 9894 RVA: 0x000696BF File Offset: 0x000678BF
		// (set) Token: 0x060026A7 RID: 9895 RVA: 0x000696C7 File Offset: 0x000678C7
		[XmlAttribute]
		public int rev
		{
			get
			{
				return this.revField;
			}
			set
			{
				this.revField = value;
			}
		}

		// Token: 0x0400188C RID: 6284
		private int latField;

		// Token: 0x0400188D RID: 6285
		private int lonField;

		// Token: 0x0400188E RID: 6286
		private int revField;
	}
}

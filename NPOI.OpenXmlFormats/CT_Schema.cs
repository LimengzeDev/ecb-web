using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x020003B7 RID: 951
	[XmlType(Namespace = "http://schemas.openxmlformats.org/schemaLibrary/2006/main")]
	[Serializable]
	public class CT_Schema
	{
		// Token: 0x060025ED RID: 9709 RVA: 0x0006642C File Offset: 0x0006462C
		public static CT_Schema Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Schema
			{
				uri = XmlHelper.ReadString(node.Attributes["w:uri"]),
				manifestLocation = XmlHelper.ReadString(node.Attributes["w:manifestLocation"]),
				schemaLocation = XmlHelper.ReadString(node.Attributes["w:schemaLocation"])
			};
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x00066498 File Offset: 0x00064698
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:manifestLocation", this.manifestLocation);
			XmlHelper.WriteAttribute(sw, "w:schemaLocation", this.schemaLocation);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x00066505 File Offset: 0x00064705
		public CT_Schema()
		{
			this.uriField = "";
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x00066518 File Offset: 0x00064718
		// (set) Token: 0x060025F1 RID: 9713 RVA: 0x00066520 File Offset: 0x00064720
		[DefaultValue("")]
		[XmlAttribute]
		public string uri
		{
			get
			{
				return this.uriField;
			}
			set
			{
				this.uriField = value;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x00066529 File Offset: 0x00064729
		// (set) Token: 0x060025F3 RID: 9715 RVA: 0x00066531 File Offset: 0x00064731
		[XmlAttribute]
		public string manifestLocation
		{
			get
			{
				return this.manifestLocationField;
			}
			set
			{
				this.manifestLocationField = value;
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x0006653A File Offset: 0x0006473A
		// (set) Token: 0x060025F5 RID: 9717 RVA: 0x00066542 File Offset: 0x00064742
		[XmlAttribute]
		public string schemaLocation
		{
			get
			{
				return this.schemaLocationField;
			}
			set
			{
				this.schemaLocationField = value;
			}
		}

		// Token: 0x04001772 RID: 6002
		private string uriField;

		// Token: 0x04001773 RID: 6003
		private string manifestLocationField;

		// Token: 0x04001774 RID: 6004
		private string schemaLocationField;
	}
}

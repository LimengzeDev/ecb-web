using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000156 RID: 342
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_SupplementalFont
	{
		// Token: 0x06000DAC RID: 3500 RVA: 0x0001DDE4 File Offset: 0x0001BFE4
		public static CT_SupplementalFont Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SupplementalFont
			{
				script = XmlHelper.ReadString(node.Attributes["script"]),
				typeface = XmlHelper.ReadString(node.Attributes["typeface"])
			};
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0001DE34 File Offset: 0x0001C034
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "script", this.script);
			XmlHelper.WriteAttribute(sw, "typeface", this.typeface);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0001DE90 File Offset: 0x0001C090
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x0001DE98 File Offset: 0x0001C098
		[XmlAttribute]
		public string script
		{
			get
			{
				return this.scriptField;
			}
			set
			{
				this.scriptField = value;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0001DEA1 File Offset: 0x0001C0A1
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x0001DEA9 File Offset: 0x0001C0A9
		[XmlAttribute]
		public string typeface
		{
			get
			{
				return this.typefaceField;
			}
			set
			{
				this.typefaceField = value;
			}
		}

		// Token: 0x04000706 RID: 1798
		private string scriptField;

		// Token: 0x04000707 RID: 1799
		private string typefaceField;
	}
}

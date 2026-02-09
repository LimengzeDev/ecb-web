using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200021A RID: 538
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_ServerFormat
	{
		// Token: 0x06001526 RID: 5414 RVA: 0x00032974 File Offset: 0x00030B74
		public static CT_ServerFormat Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_ServerFormat
			{
				culture = XmlHelper.ReadString(node.Attributes["culture"]),
				format = XmlHelper.ReadString(node.Attributes["format"])
			};
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x000329C4 File Offset: 0x00030BC4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "culture", this.culture);
			XmlHelper.WriteAttribute(sw, "format", this.format);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001528 RID: 5416 RVA: 0x00032A20 File Offset: 0x00030C20
		// (set) Token: 0x06001529 RID: 5417 RVA: 0x00032A28 File Offset: 0x00030C28
		[XmlAttribute]
		public string culture
		{
			get
			{
				return this.cultureField;
			}
			set
			{
				this.cultureField = value;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00032A31 File Offset: 0x00030C31
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x00032A39 File Offset: 0x00030C39
		[XmlAttribute]
		public string format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x04000B85 RID: 2949
		private string cultureField;

		// Token: 0x04000B86 RID: 2950
		private string formatField;
	}
}

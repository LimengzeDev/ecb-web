using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200059A RID: 1434
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_OleSize
	{
		// Token: 0x06003882 RID: 14466 RVA: 0x00088DC8 File Offset: 0x00086FC8
		public static CT_OleSize Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_OleSize
			{
				@ref = XmlHelper.ReadString(node.Attributes["ref"])
			};
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x00088DFC File Offset: 0x00086FFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06003884 RID: 14468 RVA: 0x00088E3C File Offset: 0x0008703C
		// (set) Token: 0x06003885 RID: 14469 RVA: 0x00088E44 File Offset: 0x00087044
		[XmlAttribute]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x040023A5 RID: 9125
		private string refField;
	}
}

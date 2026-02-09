using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000295 RID: 661
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SmartTagType
	{
		// Token: 0x06001E31 RID: 7729 RVA: 0x00047F18 File Offset: 0x00046118
		public static CT_SmartTagType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SmartTagType
			{
				namespaceUri = XmlHelper.ReadString(node.Attributes["namespaceUri"]),
				name = XmlHelper.ReadString(node.Attributes["name"]),
				url = XmlHelper.ReadString(node.Attributes["url"])
			};
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x00047F84 File Offset: 0x00046184
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "namespaceUri", this.namespaceUri);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "url", this.url);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00047FF1 File Offset: 0x000461F1
		// (set) Token: 0x06001E34 RID: 7732 RVA: 0x00047FF9 File Offset: 0x000461F9
		public string namespaceUri
		{
			get
			{
				return this.namespaceUriField;
			}
			set
			{
				this.namespaceUriField = value;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00048002 File Offset: 0x00046202
		// (set) Token: 0x06001E36 RID: 7734 RVA: 0x0004800A File Offset: 0x0004620A
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x00048013 File Offset: 0x00046213
		// (set) Token: 0x06001E38 RID: 7736 RVA: 0x0004801B File Offset: 0x0004621B
		public string url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x04000F62 RID: 3938
		private string namespaceUriField;

		// Token: 0x04000F63 RID: 3939
		private string nameField;

		// Token: 0x04000F64 RID: 3940
		private string urlField;
	}
}

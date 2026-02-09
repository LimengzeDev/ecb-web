using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000293 RID: 659
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PivotCache
	{
		// Token: 0x06001E25 RID: 7717 RVA: 0x00047D00 File Offset: 0x00045F00
		public static CT_PivotCache Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PivotCache
			{
				cacheId = XmlHelper.ReadUInt(node.Attributes["cacheId"]),
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x00047D54 File Offset: 0x00045F54
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "cacheId", this.cacheId);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00047DB0 File Offset: 0x00045FB0
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x00047DB8 File Offset: 0x00045FB8
		[XmlAttribute]
		public uint cacheId
		{
			get
			{
				return this.cacheIdField;
			}
			set
			{
				this.cacheIdField = value;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x00047DC1 File Offset: 0x00045FC1
		// (set) Token: 0x06001E2A RID: 7722 RVA: 0x00047DC9 File Offset: 0x00045FC9
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04000F5F RID: 3935
		private uint cacheIdField;

		// Token: 0x04000F60 RID: 3936
		private string idField;
	}
}

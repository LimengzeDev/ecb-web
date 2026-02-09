using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A4 RID: 420
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_UnSignedInteger
	{
		// Token: 0x0600100C RID: 4108 RVA: 0x00023184 File Offset: 0x00021384
		public static CT_UnSignedInteger Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_UnSignedInteger
			{
				val = XmlHelper.ReadUInt(node.Attributes["m:val"])
			};
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x000231B8 File Offset: 0x000213B8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x000231F8 File Offset: 0x000213F8
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00023200 File Offset: 0x00021400
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public uint val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x040008E3 RID: 2275
		private uint valField;
	}
}

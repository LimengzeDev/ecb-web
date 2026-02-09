using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A8 RID: 424
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_YAlign
	{
		// Token: 0x0600101B RID: 4123 RVA: 0x00023370 File Offset: 0x00021570
		public static CT_YAlign Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_YAlign ct_YAlign = new CT_YAlign();
			if (node.Attributes["m:val"] != null)
			{
				ct_YAlign.val = (ST_YAlign)Enum.Parse(typeof(ST_YAlign), node.Attributes["m:val"].Value);
			}
			return ct_YAlign;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x000233CC File Offset: 0x000215CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00023421 File Offset: 0x00021621
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00023429 File Offset: 0x00021629
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_YAlign val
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

		// Token: 0x040008EA RID: 2282
		private ST_YAlign valField;
	}
}

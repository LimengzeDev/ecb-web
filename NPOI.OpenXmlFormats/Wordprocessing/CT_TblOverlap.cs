using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000658 RID: 1624
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblOverlap
	{
		// Token: 0x06004480 RID: 17536 RVA: 0x000A4000 File Offset: 0x000A2200
		public static CT_TblOverlap Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblOverlap ct_TblOverlap = new CT_TblOverlap();
			if (node.Attributes["w:val"] != null)
			{
				ct_TblOverlap.val = (ST_TblOverlap)Enum.Parse(typeof(ST_TblOverlap), node.Attributes["w:val"].Value);
			}
			return ct_TblOverlap;
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x000A405C File Offset: 0x000A225C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A13 RID: 6675
		// (get) Token: 0x06004482 RID: 17538 RVA: 0x000A40B1 File Offset: 0x000A22B1
		// (set) Token: 0x06004483 RID: 17539 RVA: 0x000A40B9 File Offset: 0x000A22B9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TblOverlap val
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

		// Token: 0x04002B45 RID: 11077
		private ST_TblOverlap valField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x02000198 RID: 408
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_OMathJc
	{
		// Token: 0x06000FDC RID: 4060 RVA: 0x00022BE0 File Offset: 0x00020DE0
		public static CT_OMathJc Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OMathJc ct_OMathJc = new CT_OMathJc();
			if (node.Attributes["m:val"] != null)
			{
				ct_OMathJc.val = (ST_Jc)Enum.Parse(typeof(ST_Jc), node.Attributes["m:val"].Value);
			}
			return ct_OMathJc;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00022C3A File Offset: 0x00020E3A
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00022C73 File Offset: 0x00020E73
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x00022C7B File Offset: 0x00020E7B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Jc val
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

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00022C84 File Offset: 0x00020E84
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x00022C8C File Offset: 0x00020E8C
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x040008C4 RID: 2244
		private ST_Jc valField;

		// Token: 0x040008C5 RID: 2245
		private bool valFieldSpecified;
	}
}

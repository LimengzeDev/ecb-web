using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B0 RID: 432
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Script
	{
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0002369E File Offset: 0x0002189E
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x000236A6 File Offset: 0x000218A6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Script val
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

		// Token: 0x06001031 RID: 4145 RVA: 0x000236B0 File Offset: 0x000218B0
		public static CT_Script Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Script ct_Script = new CT_Script();
			if (node.Attributes["m:val"] != null)
			{
				ct_Script.val = (ST_Script)Enum.Parse(typeof(ST_Script), node.Attributes["m:val"].Value);
			}
			return ct_Script;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0002370A File Offset: 0x0002190A
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x040008FD RID: 2301
		private ST_Script valField;
	}
}

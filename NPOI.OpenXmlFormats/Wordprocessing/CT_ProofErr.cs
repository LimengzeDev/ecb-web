using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200036F RID: 879
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_ProofErr
	{
		// Token: 0x060023C0 RID: 9152 RVA: 0x0005D058 File Offset: 0x0005B258
		public static CT_ProofErr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ProofErr ct_ProofErr = new CT_ProofErr();
			if (node.Attributes["w:type"] != null)
			{
				ct_ProofErr.type = (ST_ProofErr)Enum.Parse(typeof(ST_ProofErr), node.Attributes["w:type"].Value);
			}
			return ct_ProofErr;
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x0005D0B4 File Offset: 0x0005B2B4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x060023C2 RID: 9154 RVA: 0x0005D109 File Offset: 0x0005B309
		// (set) Token: 0x060023C3 RID: 9155 RVA: 0x0005D111 File Offset: 0x0005B311
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ProofErr type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x040014B3 RID: 5299
		private ST_ProofErr typeField;
	}
}

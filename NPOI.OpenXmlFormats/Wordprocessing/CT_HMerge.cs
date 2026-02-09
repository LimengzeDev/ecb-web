using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000676 RID: 1654
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_HMerge
	{
		// Token: 0x060045E3 RID: 17891 RVA: 0x000A94E8 File Offset: 0x000A76E8
		public static CT_HMerge Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HMerge ct_HMerge = new CT_HMerge();
			if (node.Attributes["w:val"] != null)
			{
				ct_HMerge.val = (ST_Merge)Enum.Parse(typeof(ST_Merge), node.Attributes["w:val"].Value);
			}
			return ct_HMerge;
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x000A9544 File Offset: 0x000A7744
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x000A9599 File Offset: 0x000A7799
		// (set) Token: 0x060045E6 RID: 17894 RVA: 0x000A95A1 File Offset: 0x000A77A1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Merge val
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

		// Token: 0x17001A80 RID: 6784
		// (get) Token: 0x060045E7 RID: 17895 RVA: 0x000A95AA File Offset: 0x000A77AA
		// (set) Token: 0x060045E8 RID: 17896 RVA: 0x000A95B2 File Offset: 0x000A77B2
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

		// Token: 0x04002BEB RID: 11243
		private ST_Merge valField;

		// Token: 0x04002BEC RID: 11244
		private bool valFieldSpecified;
	}
}

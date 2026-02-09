using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200062C RID: 1580
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Proof
	{
		// Token: 0x06004261 RID: 16993 RVA: 0x0009E37C File Offset: 0x0009C57C
		public static CT_Proof Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Proof ct_Proof = new CT_Proof();
			if (node.Attributes["w:spelling"] != null)
			{
				ct_Proof.spelling = (ST_Proof)Enum.Parse(typeof(ST_Proof), node.Attributes["w:spelling"].Value);
			}
			if (node.Attributes["w:grammar"] != null)
			{
				ct_Proof.grammar = (ST_Proof)Enum.Parse(typeof(ST_Proof), node.Attributes["w:grammar"].Value);
			}
			return ct_Proof;
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x0009E418 File Offset: 0x0009C618
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:spelling", this.spelling.ToString());
			XmlHelper.WriteAttribute(sw, "w:grammar", this.grammar.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x06004263 RID: 16995 RVA: 0x0009E488 File Offset: 0x0009C688
		// (set) Token: 0x06004264 RID: 16996 RVA: 0x0009E490 File Offset: 0x0009C690
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Proof spelling
		{
			get
			{
				return this.spellingField;
			}
			set
			{
				this.spellingField = value;
			}
		}

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x06004265 RID: 16997 RVA: 0x0009E499 File Offset: 0x0009C699
		// (set) Token: 0x06004266 RID: 16998 RVA: 0x0009E4A1 File Offset: 0x0009C6A1
		[XmlIgnore]
		public bool spellingSpecified
		{
			get
			{
				return this.spellingFieldSpecified;
			}
			set
			{
				this.spellingFieldSpecified = value;
			}
		}

		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x06004267 RID: 16999 RVA: 0x0009E4AA File Offset: 0x0009C6AA
		// (set) Token: 0x06004268 RID: 17000 RVA: 0x0009E4B2 File Offset: 0x0009C6B2
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Proof grammar
		{
			get
			{
				return this.grammarField;
			}
			set
			{
				this.grammarField = value;
			}
		}

		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x06004269 RID: 17001 RVA: 0x0009E4BB File Offset: 0x0009C6BB
		// (set) Token: 0x0600426A RID: 17002 RVA: 0x0009E4C3 File Offset: 0x0009C6C3
		[XmlIgnore]
		public bool grammarSpecified
		{
			get
			{
				return this.grammarFieldSpecified;
			}
			set
			{
				this.grammarFieldSpecified = value;
			}
		}

		// Token: 0x04002A17 RID: 10775
		private ST_Proof spellingField;

		// Token: 0x04002A18 RID: 10776
		private bool spellingFieldSpecified;

		// Token: 0x04002A19 RID: 10777
		private ST_Proof grammarField;

		// Token: 0x04002A1A RID: 10778
		private bool grammarFieldSpecified;
	}
}

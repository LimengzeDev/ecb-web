using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200061D RID: 1565
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Br
	{
		// Token: 0x06004134 RID: 16692 RVA: 0x0009B4E4 File Offset: 0x000996E4
		public static CT_Br Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Br ct_Br = new CT_Br();
			if (node.Attributes["w:type"] != null)
			{
				ct_Br.type = (ST_BrType)Enum.Parse(typeof(ST_BrType), node.Attributes["w:type"].Value);
			}
			if (node.Attributes["w:clear"] != null)
			{
				ct_Br.clear = (ST_BrClear)Enum.Parse(typeof(ST_BrClear), node.Attributes["w:clear"].Value);
			}
			return ct_Br;
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x0009B580 File Offset: 0x00099780
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "w:clear", this.clear.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x0009B5F0 File Offset: 0x000997F0
		// (set) Token: 0x06004137 RID: 16695 RVA: 0x0009B5F8 File Offset: 0x000997F8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_BrType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
				this.typeFieldSpecified = true;
			}
		}

		// Token: 0x170018B1 RID: 6321
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x0009B608 File Offset: 0x00099808
		// (set) Token: 0x06004139 RID: 16697 RVA: 0x0009B610 File Offset: 0x00099810
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x0600413A RID: 16698 RVA: 0x0009B619 File Offset: 0x00099819
		// (set) Token: 0x0600413B RID: 16699 RVA: 0x0009B621 File Offset: 0x00099821
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_BrClear clear
		{
			get
			{
				return this.clearField;
			}
			set
			{
				this.clearField = value;
				this.clearFieldSpecified = true;
			}
		}

		// Token: 0x170018B3 RID: 6323
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x0009B631 File Offset: 0x00099831
		// (set) Token: 0x0600413D RID: 16701 RVA: 0x0009B639 File Offset: 0x00099839
		[XmlIgnore]
		public bool clearSpecified
		{
			get
			{
				return this.clearFieldSpecified;
			}
			set
			{
				this.clearFieldSpecified = value;
			}
		}

		// Token: 0x04002964 RID: 10596
		private ST_BrType typeField;

		// Token: 0x04002965 RID: 10597
		private bool typeFieldSpecified;

		// Token: 0x04002966 RID: 10598
		private ST_BrClear clearField;

		// Token: 0x04002967 RID: 10599
		private bool clearFieldSpecified;
	}
}

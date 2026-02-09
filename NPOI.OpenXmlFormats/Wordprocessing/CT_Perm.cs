using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200031C RID: 796
	[XmlInclude(typeof(CT_PermStart))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Perm
	{
		// Token: 0x060021A6 RID: 8614 RVA: 0x00053E24 File Offset: 0x00052024
		public static CT_Perm Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Perm ct_Perm = new CT_Perm();
			ct_Perm.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			if (node.Attributes["w:displacedByCustomXml"] != null)
			{
				ct_Perm.displacedByCustomXml = (ST_DisplacedByCustomXml)Enum.Parse(typeof(ST_DisplacedByCustomXml), node.Attributes["w:displacedByCustomXml"].Value);
			}
			return ct_Perm;
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x00053E9C File Offset: 0x0005209C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			XmlHelper.WriteAttribute(sw, "w:displacedByCustomXml", this.displacedByCustomXml.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x00053F02 File Offset: 0x00052102
		// (set) Token: 0x060021A9 RID: 8617 RVA: 0x00053F0A File Offset: 0x0005210A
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

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x00053F13 File Offset: 0x00052113
		// (set) Token: 0x060021AB RID: 8619 RVA: 0x00053F1B File Offset: 0x0005211B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DisplacedByCustomXml displacedByCustomXml
		{
			get
			{
				return this.displacedByCustomXmlField;
			}
			set
			{
				this.displacedByCustomXmlField = value;
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x00053F24 File Offset: 0x00052124
		// (set) Token: 0x060021AD RID: 8621 RVA: 0x00053F2C File Offset: 0x0005212C
		[XmlIgnore]
		public bool displacedByCustomXmlSpecified
		{
			get
			{
				return this.displacedByCustomXmlFieldSpecified;
			}
			set
			{
				this.displacedByCustomXmlFieldSpecified = value;
			}
		}

		// Token: 0x04001296 RID: 4758
		private string idField;

		// Token: 0x04001297 RID: 4759
		private ST_DisplacedByCustomXml displacedByCustomXmlField;

		// Token: 0x04001298 RID: 4760
		private bool displacedByCustomXmlFieldSpecified;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200031D RID: 797
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PermStart : CT_Perm
	{
		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x060021AF RID: 8623 RVA: 0x00053F3D File Offset: 0x0005213D
		// (set) Token: 0x060021B0 RID: 8624 RVA: 0x00053F45 File Offset: 0x00052145
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_EdGrp edGrp
		{
			get
			{
				return this.edGrpField;
			}
			set
			{
				this.edGrpField = value;
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060021B1 RID: 8625 RVA: 0x00053F4E File Offset: 0x0005214E
		// (set) Token: 0x060021B2 RID: 8626 RVA: 0x00053F56 File Offset: 0x00052156
		[XmlIgnore]
		public bool edGrpSpecified
		{
			get
			{
				return this.edGrpFieldSpecified;
			}
			set
			{
				this.edGrpFieldSpecified = value;
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x00053F5F File Offset: 0x0005215F
		// (set) Token: 0x060021B4 RID: 8628 RVA: 0x00053F67 File Offset: 0x00052167
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string ed
		{
			get
			{
				return this.edField;
			}
			set
			{
				this.edField = value;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x00053F70 File Offset: 0x00052170
		// (set) Token: 0x060021B6 RID: 8630 RVA: 0x00053F78 File Offset: 0x00052178
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string colFirst
		{
			get
			{
				return this.colFirstField;
			}
			set
			{
				this.colFirstField = value;
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060021B7 RID: 8631 RVA: 0x00053F81 File Offset: 0x00052181
		// (set) Token: 0x060021B8 RID: 8632 RVA: 0x00053F89 File Offset: 0x00052189
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string colLast
		{
			get
			{
				return this.colLastField;
			}
			set
			{
				this.colLastField = value;
			}
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x00053F94 File Offset: 0x00052194
		public new static CT_PermStart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PermStart ct_PermStart = new CT_PermStart();
			if (node.Attributes["w:edGrp"] != null)
			{
				ct_PermStart.edGrp = (ST_EdGrp)Enum.Parse(typeof(ST_EdGrp), node.Attributes["w:edGrp"].Value);
			}
			ct_PermStart.ed = XmlHelper.ReadString(node.Attributes["w:ed"]);
			ct_PermStart.colFirst = XmlHelper.ReadString(node.Attributes["w:colFirst"]);
			ct_PermStart.colLast = XmlHelper.ReadString(node.Attributes["w:colLast"]);
			ct_PermStart.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			if (node.Attributes["w:displacedByCustomXml"] != null)
			{
				ct_PermStart.displacedByCustomXml = (ST_DisplacedByCustomXml)Enum.Parse(typeof(ST_DisplacedByCustomXml), node.Attributes["w:displacedByCustomXml"].Value);
			}
			return ct_PermStart;
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x0005409C File Offset: 0x0005229C
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:edGrp", this.edGrp.ToString());
			XmlHelper.WriteAttribute(sw, "w:ed", this.ed);
			XmlHelper.WriteAttribute(sw, "w:colFirst", this.colFirst);
			XmlHelper.WriteAttribute(sw, "w:colLast", this.colLast);
			XmlHelper.WriteAttribute(sw, "w:id", base.id);
			XmlHelper.WriteAttribute(sw, "w:displacedByCustomXml", base.displacedByCustomXml.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001299 RID: 4761
		private ST_EdGrp edGrpField;

		// Token: 0x0400129A RID: 4762
		private bool edGrpFieldSpecified;

		// Token: 0x0400129B RID: 4763
		private string edField;

		// Token: 0x0400129C RID: 4764
		private string colFirstField;

		// Token: 0x0400129D RID: 4765
		private string colLastField;
	}
}

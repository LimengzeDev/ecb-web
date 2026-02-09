using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200065E RID: 1630
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblPPr
	{
		// Token: 0x060044BF RID: 17599 RVA: 0x000A4954 File Offset: 0x000A2B54
		public static CT_TblPPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPPr ct_TblPPr = new CT_TblPPr();
			ct_TblPPr.leftFromText = XmlHelper.ReadULong(node.Attributes["w:leftFromText"]);
			ct_TblPPr.rightFromText = XmlHelper.ReadULong(node.Attributes["w:rightFromText"]);
			ct_TblPPr.topFromText = XmlHelper.ReadULong(node.Attributes["w:topFromText"]);
			ct_TblPPr.bottomFromText = XmlHelper.ReadULong(node.Attributes["w:bottomFromText"]);
			if (node.Attributes["w:vertAnchor"] != null)
			{
				ct_TblPPr.vertAnchor = (ST_VAnchor)Enum.Parse(typeof(ST_VAnchor), node.Attributes["w:vertAnchor"].Value);
			}
			if (node.Attributes["w:horzAnchor"] != null)
			{
				ct_TblPPr.horzAnchor = (ST_HAnchor)Enum.Parse(typeof(ST_HAnchor), node.Attributes["w:horzAnchor"].Value);
			}
			if (node.Attributes["w:tblpXSpec"] != null)
			{
				ct_TblPPr.tblpXSpec = (ST_XAlign)Enum.Parse(typeof(ST_XAlign), node.Attributes["w:tblpXSpec"].Value);
			}
			ct_TblPPr.tblpX = XmlHelper.ReadString(node.Attributes["w:tblpX"]);
			if (node.Attributes["w:tblpYSpec"] != null)
			{
				ct_TblPPr.tblpYSpec = (ST_YAlign)Enum.Parse(typeof(ST_YAlign), node.Attributes["w:tblpYSpec"].Value);
			}
			ct_TblPPr.tblpY = XmlHelper.ReadString(node.Attributes["w:tblpY"]);
			return ct_TblPPr;
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x000A4B14 File Offset: 0x000A2D14
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:leftFromText", this.leftFromText);
			XmlHelper.WriteAttribute(sw, "w:rightFromText", this.rightFromText);
			XmlHelper.WriteAttribute(sw, "w:topFromText", this.topFromText);
			XmlHelper.WriteAttribute(sw, "w:bottomFromText", this.bottomFromText);
			XmlHelper.WriteAttribute(sw, "w:vertAnchor", this.vertAnchor.ToString());
			XmlHelper.WriteAttribute(sw, "w:horzAnchor", this.horzAnchor.ToString());
			if (this.tblpXSpecFieldSpecified)
			{
				XmlHelper.WriteAttribute(sw, "w:tblpXSpec", this.tblpXSpec.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:tblpX", this.tblpX);
			if (this.tblpYSpecFieldSpecified)
			{
				XmlHelper.WriteAttribute(sw, "w:tblpYSpec", this.tblpYSpec.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:tblpY", this.tblpY);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x060044C1 RID: 17601 RVA: 0x000A4C38 File Offset: 0x000A2E38
		// (set) Token: 0x060044C2 RID: 17602 RVA: 0x000A4C40 File Offset: 0x000A2E40
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong leftFromText
		{
			get
			{
				return this.leftFromTextField;
			}
			set
			{
				this.leftFromTextField = value;
			}
		}

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x060044C3 RID: 17603 RVA: 0x000A4C49 File Offset: 0x000A2E49
		// (set) Token: 0x060044C4 RID: 17604 RVA: 0x000A4C51 File Offset: 0x000A2E51
		[XmlIgnore]
		public bool leftFromTextSpecified
		{
			get
			{
				return this.leftFromTextFieldSpecified;
			}
			set
			{
				this.leftFromTextFieldSpecified = value;
			}
		}

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x060044C5 RID: 17605 RVA: 0x000A4C5A File Offset: 0x000A2E5A
		// (set) Token: 0x060044C6 RID: 17606 RVA: 0x000A4C62 File Offset: 0x000A2E62
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong rightFromText
		{
			get
			{
				return this.rightFromTextField;
			}
			set
			{
				this.rightFromTextField = value;
			}
		}

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x060044C7 RID: 17607 RVA: 0x000A4C6B File Offset: 0x000A2E6B
		// (set) Token: 0x060044C8 RID: 17608 RVA: 0x000A4C73 File Offset: 0x000A2E73
		[XmlIgnore]
		public bool rightFromTextSpecified
		{
			get
			{
				return this.rightFromTextFieldSpecified;
			}
			set
			{
				this.rightFromTextFieldSpecified = value;
			}
		}

		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x060044C9 RID: 17609 RVA: 0x000A4C7C File Offset: 0x000A2E7C
		// (set) Token: 0x060044CA RID: 17610 RVA: 0x000A4C84 File Offset: 0x000A2E84
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong topFromText
		{
			get
			{
				return this.topFromTextField;
			}
			set
			{
				this.topFromTextField = value;
			}
		}

		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x060044CB RID: 17611 RVA: 0x000A4C8D File Offset: 0x000A2E8D
		// (set) Token: 0x060044CC RID: 17612 RVA: 0x000A4C95 File Offset: 0x000A2E95
		[XmlIgnore]
		public bool topFromTextSpecified
		{
			get
			{
				return this.topFromTextFieldSpecified;
			}
			set
			{
				this.topFromTextFieldSpecified = value;
			}
		}

		// Token: 0x17001A2D RID: 6701
		// (get) Token: 0x060044CD RID: 17613 RVA: 0x000A4C9E File Offset: 0x000A2E9E
		// (set) Token: 0x060044CE RID: 17614 RVA: 0x000A4CA6 File Offset: 0x000A2EA6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong bottomFromText
		{
			get
			{
				return this.bottomFromTextField;
			}
			set
			{
				this.bottomFromTextField = value;
			}
		}

		// Token: 0x17001A2E RID: 6702
		// (get) Token: 0x060044CF RID: 17615 RVA: 0x000A4CAF File Offset: 0x000A2EAF
		// (set) Token: 0x060044D0 RID: 17616 RVA: 0x000A4CB7 File Offset: 0x000A2EB7
		[XmlIgnore]
		public bool bottomFromTextSpecified
		{
			get
			{
				return this.bottomFromTextFieldSpecified;
			}
			set
			{
				this.bottomFromTextFieldSpecified = value;
			}
		}

		// Token: 0x17001A2F RID: 6703
		// (get) Token: 0x060044D1 RID: 17617 RVA: 0x000A4CC0 File Offset: 0x000A2EC0
		// (set) Token: 0x060044D2 RID: 17618 RVA: 0x000A4CC8 File Offset: 0x000A2EC8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_VAnchor vertAnchor
		{
			get
			{
				return this.vertAnchorField;
			}
			set
			{
				this.vertAnchorField = value;
			}
		}

		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x060044D3 RID: 17619 RVA: 0x000A4CD1 File Offset: 0x000A2ED1
		// (set) Token: 0x060044D4 RID: 17620 RVA: 0x000A4CD9 File Offset: 0x000A2ED9
		[XmlIgnore]
		public bool vertAnchorSpecified
		{
			get
			{
				return this.vertAnchorFieldSpecified;
			}
			set
			{
				this.vertAnchorFieldSpecified = value;
			}
		}

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x060044D5 RID: 17621 RVA: 0x000A4CE2 File Offset: 0x000A2EE2
		// (set) Token: 0x060044D6 RID: 17622 RVA: 0x000A4CEA File Offset: 0x000A2EEA
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_HAnchor horzAnchor
		{
			get
			{
				return this.horzAnchorField;
			}
			set
			{
				this.horzAnchorField = value;
			}
		}

		// Token: 0x17001A32 RID: 6706
		// (get) Token: 0x060044D7 RID: 17623 RVA: 0x000A4CF3 File Offset: 0x000A2EF3
		// (set) Token: 0x060044D8 RID: 17624 RVA: 0x000A4CFB File Offset: 0x000A2EFB
		[XmlIgnore]
		public bool horzAnchorSpecified
		{
			get
			{
				return this.horzAnchorFieldSpecified;
			}
			set
			{
				this.horzAnchorFieldSpecified = value;
			}
		}

		// Token: 0x17001A33 RID: 6707
		// (get) Token: 0x060044D9 RID: 17625 RVA: 0x000A4D04 File Offset: 0x000A2F04
		// (set) Token: 0x060044DA RID: 17626 RVA: 0x000A4D0C File Offset: 0x000A2F0C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_XAlign tblpXSpec
		{
			get
			{
				return this.tblpXSpecField;
			}
			set
			{
				this.tblpXSpecFieldSpecified = true;
				this.tblpXSpecField = value;
			}
		}

		// Token: 0x17001A34 RID: 6708
		// (get) Token: 0x060044DB RID: 17627 RVA: 0x000A4D1C File Offset: 0x000A2F1C
		// (set) Token: 0x060044DC RID: 17628 RVA: 0x000A4D24 File Offset: 0x000A2F24
		[XmlIgnore]
		public bool tblpXSpecSpecified
		{
			get
			{
				return this.tblpXSpecFieldSpecified;
			}
			set
			{
				this.tblpXSpecFieldSpecified = value;
			}
		}

		// Token: 0x17001A35 RID: 6709
		// (get) Token: 0x060044DD RID: 17629 RVA: 0x000A4D2D File Offset: 0x000A2F2D
		// (set) Token: 0x060044DE RID: 17630 RVA: 0x000A4D35 File Offset: 0x000A2F35
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string tblpX
		{
			get
			{
				return this.tblpXField;
			}
			set
			{
				this.tblpXField = value;
			}
		}

		// Token: 0x17001A36 RID: 6710
		// (get) Token: 0x060044DF RID: 17631 RVA: 0x000A4D3E File Offset: 0x000A2F3E
		// (set) Token: 0x060044E0 RID: 17632 RVA: 0x000A4D46 File Offset: 0x000A2F46
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_YAlign tblpYSpec
		{
			get
			{
				return this.tblpYSpecField;
			}
			set
			{
				this.tblpYSpecFieldSpecified = true;
				this.tblpYSpecField = value;
			}
		}

		// Token: 0x17001A37 RID: 6711
		// (get) Token: 0x060044E1 RID: 17633 RVA: 0x000A4D56 File Offset: 0x000A2F56
		// (set) Token: 0x060044E2 RID: 17634 RVA: 0x000A4D5E File Offset: 0x000A2F5E
		[XmlIgnore]
		public bool tblpYSpecSpecified
		{
			get
			{
				return this.tblpYSpecFieldSpecified;
			}
			set
			{
				this.tblpYSpecFieldSpecified = value;
			}
		}

		// Token: 0x17001A38 RID: 6712
		// (get) Token: 0x060044E3 RID: 17635 RVA: 0x000A4D67 File Offset: 0x000A2F67
		// (set) Token: 0x060044E4 RID: 17636 RVA: 0x000A4D6F File Offset: 0x000A2F6F
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string tblpY
		{
			get
			{
				return this.tblpYField;
			}
			set
			{
				this.tblpYField = value;
			}
		}

		// Token: 0x04002B61 RID: 11105
		private ulong leftFromTextField;

		// Token: 0x04002B62 RID: 11106
		private bool leftFromTextFieldSpecified;

		// Token: 0x04002B63 RID: 11107
		private ulong rightFromTextField;

		// Token: 0x04002B64 RID: 11108
		private bool rightFromTextFieldSpecified;

		// Token: 0x04002B65 RID: 11109
		private ulong topFromTextField;

		// Token: 0x04002B66 RID: 11110
		private bool topFromTextFieldSpecified;

		// Token: 0x04002B67 RID: 11111
		private ulong bottomFromTextField;

		// Token: 0x04002B68 RID: 11112
		private bool bottomFromTextFieldSpecified;

		// Token: 0x04002B69 RID: 11113
		private ST_VAnchor vertAnchorField;

		// Token: 0x04002B6A RID: 11114
		private bool vertAnchorFieldSpecified;

		// Token: 0x04002B6B RID: 11115
		private ST_HAnchor horzAnchorField;

		// Token: 0x04002B6C RID: 11116
		private bool horzAnchorFieldSpecified;

		// Token: 0x04002B6D RID: 11117
		private ST_XAlign tblpXSpecField;

		// Token: 0x04002B6E RID: 11118
		private bool tblpXSpecFieldSpecified;

		// Token: 0x04002B6F RID: 11119
		private string tblpXField;

		// Token: 0x04002B70 RID: 11120
		private ST_YAlign tblpYSpecField;

		// Token: 0x04002B71 RID: 11121
		private bool tblpYSpecFieldSpecified;

		// Token: 0x04002B72 RID: 11122
		private string tblpYField;
	}
}

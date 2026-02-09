using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200063E RID: 1598
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocProtect
	{
		// Token: 0x060042E6 RID: 17126 RVA: 0x0009F810 File Offset: 0x0009DA10
		public static CT_DocProtect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DocProtect ct_DocProtect = new CT_DocProtect();
			if (node.Attributes["w:edit"] != null)
			{
				ct_DocProtect.edit = (ST_DocProtect)Enum.Parse(typeof(ST_DocProtect), node.Attributes["w:edit"].Value);
			}
			if (node.Attributes["w:formatting"] != null)
			{
				ct_DocProtect.formatting = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:formatting"].Value);
			}
			if (node.Attributes["w:enforcement"] != null)
			{
				ct_DocProtect.enforcement = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:enforcement"].Value);
			}
			if (node.Attributes["w:cryptProviderType"] != null)
			{
				ct_DocProtect.cryptProviderType = (ST_CryptProv)Enum.Parse(typeof(ST_CryptProv), node.Attributes["w:cryptProviderType"].Value);
			}
			if (node.Attributes["w:cryptAlgorithmClass"] != null)
			{
				ct_DocProtect.cryptAlgorithmClass = (ST_AlgClass)Enum.Parse(typeof(ST_AlgClass), node.Attributes["w:cryptAlgorithmClass"].Value);
			}
			if (node.Attributes["w:cryptAlgorithmType"] != null)
			{
				ct_DocProtect.cryptAlgorithmType = (ST_AlgType)Enum.Parse(typeof(ST_AlgType), node.Attributes["w:cryptAlgorithmType"].Value);
			}
			ct_DocProtect.cryptAlgorithmSid = XmlHelper.ReadString(node.Attributes["w:cryptAlgorithmSid"]);
			ct_DocProtect.cryptSpinCount = XmlHelper.ReadString(node.Attributes["w:cryptSpinCount"]);
			ct_DocProtect.cryptProvider = XmlHelper.ReadString(node.Attributes["w:cryptProvider"]);
			ct_DocProtect.algIdExt = XmlHelper.ReadBytes(node.Attributes["w:algIdExt"]);
			ct_DocProtect.algIdExtSource = XmlHelper.ReadString(node.Attributes["w:algIdExtSource"]);
			ct_DocProtect.cryptProviderTypeExt = XmlHelper.ReadBytes(node.Attributes["w:cryptProviderTypeExt"]);
			ct_DocProtect.cryptProviderTypeExtSource = XmlHelper.ReadString(node.Attributes["w:cryptProviderTypeExtSource"]);
			ct_DocProtect.hash = XmlHelper.ReadString(node.Attributes["w:hash"]);
			ct_DocProtect.salt = XmlHelper.ReadString(node.Attributes["w:salt"]);
			return ct_DocProtect;
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x0009FAA4 File Offset: 0x0009DCA4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:edit", this.edit.ToString());
			XmlHelper.WriteAttribute(sw, "w:formatting", this.formatting.ToString());
			XmlHelper.WriteAttribute(sw, "w:enforcement", this.enforcement.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptProviderType", this.cryptProviderType.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptAlgorithmClass", this.cryptAlgorithmClass.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptAlgorithmType", this.cryptAlgorithmType.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptAlgorithmSid", this.cryptAlgorithmSid);
			XmlHelper.WriteAttribute(sw, "w:cryptSpinCount", this.cryptSpinCount);
			XmlHelper.WriteAttribute(sw, "w:cryptProvider", this.cryptProvider);
			XmlHelper.WriteAttribute(sw, "w:algIdExt", this.algIdExt);
			XmlHelper.WriteAttribute(sw, "w:algIdExtSource", this.algIdExtSource);
			XmlHelper.WriteAttribute(sw, "w:cryptProviderTypeExt", this.cryptProviderTypeExt);
			XmlHelper.WriteAttribute(sw, "w:cryptProviderTypeExtSource", this.cryptProviderTypeExtSource);
			XmlHelper.WriteAttribute(sw, "w:hash", this.hash);
			XmlHelper.WriteAttribute(sw, "w:salt", this.salt);
			sw.Write("/>");
		}

		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x060042E8 RID: 17128 RVA: 0x0009FC08 File Offset: 0x0009DE08
		// (set) Token: 0x060042E9 RID: 17129 RVA: 0x0009FC10 File Offset: 0x0009DE10
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DocProtect edit
		{
			get
			{
				return this.editField;
			}
			set
			{
				this.editField = value;
			}
		}

		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x060042EA RID: 17130 RVA: 0x0009FC19 File Offset: 0x0009DE19
		// (set) Token: 0x060042EB RID: 17131 RVA: 0x0009FC27 File Offset: 0x0009DE27
		[XmlIgnore]
		public bool editSpecified
		{
			get
			{
				return this.editField != ST_DocProtect.none;
			}
			set
			{
				this.editFieldSpecified = value;
			}
		}

		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x060042EC RID: 17132 RVA: 0x0009FC30 File Offset: 0x0009DE30
		// (set) Token: 0x060042ED RID: 17133 RVA: 0x0009FC38 File Offset: 0x0009DE38
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff formatting
		{
			get
			{
				return this.formattingField;
			}
			set
			{
				this.formattingField = value;
			}
		}

		// Token: 0x1700196E RID: 6510
		// (get) Token: 0x060042EE RID: 17134 RVA: 0x0009FC41 File Offset: 0x0009DE41
		// (set) Token: 0x060042EF RID: 17135 RVA: 0x0009FC49 File Offset: 0x0009DE49
		[XmlIgnore]
		public bool formattingSpecified
		{
			get
			{
				return this.formattingFieldSpecified;
			}
			set
			{
				this.formattingFieldSpecified = value;
			}
		}

		// Token: 0x1700196F RID: 6511
		// (get) Token: 0x060042F0 RID: 17136 RVA: 0x0009FC52 File Offset: 0x0009DE52
		// (set) Token: 0x060042F1 RID: 17137 RVA: 0x0009FC5A File Offset: 0x0009DE5A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff enforcement
		{
			get
			{
				return this.enforcementField;
			}
			set
			{
				this.enforcementField = value;
			}
		}

		// Token: 0x17001970 RID: 6512
		// (get) Token: 0x060042F2 RID: 17138 RVA: 0x0009FC63 File Offset: 0x0009DE63
		// (set) Token: 0x060042F3 RID: 17139 RVA: 0x0009FC71 File Offset: 0x0009DE71
		[XmlIgnore]
		public bool enforcementSpecified
		{
			get
			{
				return this.editField != ST_DocProtect.none;
			}
			set
			{
				this.enforcementFieldSpecified = value;
			}
		}

		// Token: 0x17001971 RID: 6513
		// (get) Token: 0x060042F4 RID: 17140 RVA: 0x0009FC7A File Offset: 0x0009DE7A
		// (set) Token: 0x060042F5 RID: 17141 RVA: 0x0009FC82 File Offset: 0x0009DE82
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_CryptProv cryptProviderType
		{
			get
			{
				return this.cryptProviderTypeField;
			}
			set
			{
				this.cryptProviderTypeField = value;
			}
		}

		// Token: 0x17001972 RID: 6514
		// (get) Token: 0x060042F6 RID: 17142 RVA: 0x0009FC8B File Offset: 0x0009DE8B
		// (set) Token: 0x060042F7 RID: 17143 RVA: 0x0009FC93 File Offset: 0x0009DE93
		[XmlIgnore]
		public bool cryptProviderTypeSpecified
		{
			get
			{
				return this.cryptProviderTypeFieldSpecified;
			}
			set
			{
				this.cryptProviderTypeFieldSpecified = value;
			}
		}

		// Token: 0x17001973 RID: 6515
		// (get) Token: 0x060042F8 RID: 17144 RVA: 0x0009FC9C File Offset: 0x0009DE9C
		// (set) Token: 0x060042F9 RID: 17145 RVA: 0x0009FCA4 File Offset: 0x0009DEA4
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_AlgClass cryptAlgorithmClass
		{
			get
			{
				return this.cryptAlgorithmClassField;
			}
			set
			{
				this.cryptAlgorithmClassField = value;
			}
		}

		// Token: 0x17001974 RID: 6516
		// (get) Token: 0x060042FA RID: 17146 RVA: 0x0009FCAD File Offset: 0x0009DEAD
		// (set) Token: 0x060042FB RID: 17147 RVA: 0x0009FCB5 File Offset: 0x0009DEB5
		[XmlIgnore]
		public bool cryptAlgorithmClassSpecified
		{
			get
			{
				return this.cryptAlgorithmClassFieldSpecified;
			}
			set
			{
				this.cryptAlgorithmClassFieldSpecified = value;
			}
		}

		// Token: 0x17001975 RID: 6517
		// (get) Token: 0x060042FC RID: 17148 RVA: 0x0009FCBE File Offset: 0x0009DEBE
		// (set) Token: 0x060042FD RID: 17149 RVA: 0x0009FCC6 File Offset: 0x0009DEC6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_AlgType cryptAlgorithmType
		{
			get
			{
				return this.cryptAlgorithmTypeField;
			}
			set
			{
				this.cryptAlgorithmTypeField = value;
			}
		}

		// Token: 0x17001976 RID: 6518
		// (get) Token: 0x060042FE RID: 17150 RVA: 0x0009FCCF File Offset: 0x0009DECF
		// (set) Token: 0x060042FF RID: 17151 RVA: 0x0009FCD7 File Offset: 0x0009DED7
		[XmlIgnore]
		public bool cryptAlgorithmTypeSpecified
		{
			get
			{
				return this.cryptAlgorithmTypeFieldSpecified;
			}
			set
			{
				this.cryptAlgorithmTypeFieldSpecified = value;
			}
		}

		// Token: 0x17001977 RID: 6519
		// (get) Token: 0x06004300 RID: 17152 RVA: 0x0009FCE0 File Offset: 0x0009DEE0
		// (set) Token: 0x06004301 RID: 17153 RVA: 0x0009FCE8 File Offset: 0x0009DEE8
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string cryptAlgorithmSid
		{
			get
			{
				return this.cryptAlgorithmSidField;
			}
			set
			{
				this.cryptAlgorithmSidField = value;
			}
		}

		// Token: 0x17001978 RID: 6520
		// (get) Token: 0x06004302 RID: 17154 RVA: 0x0009FCF1 File Offset: 0x0009DEF1
		// (set) Token: 0x06004303 RID: 17155 RVA: 0x0009FCF9 File Offset: 0x0009DEF9
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string cryptSpinCount
		{
			get
			{
				return this.cryptSpinCountField;
			}
			set
			{
				this.cryptSpinCountField = value;
			}
		}

		// Token: 0x17001979 RID: 6521
		// (get) Token: 0x06004304 RID: 17156 RVA: 0x0009FD02 File Offset: 0x0009DF02
		// (set) Token: 0x06004305 RID: 17157 RVA: 0x0009FD0A File Offset: 0x0009DF0A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string cryptProvider
		{
			get
			{
				return this.cryptProviderField;
			}
			set
			{
				this.cryptProviderField = value;
			}
		}

		// Token: 0x1700197A RID: 6522
		// (get) Token: 0x06004306 RID: 17158 RVA: 0x0009FD13 File Offset: 0x0009DF13
		// (set) Token: 0x06004307 RID: 17159 RVA: 0x0009FD1B File Offset: 0x0009DF1B
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] algIdExt
		{
			get
			{
				return this.algIdExtField;
			}
			set
			{
				this.algIdExtField = value;
			}
		}

		// Token: 0x1700197B RID: 6523
		// (get) Token: 0x06004308 RID: 17160 RVA: 0x0009FD24 File Offset: 0x0009DF24
		// (set) Token: 0x06004309 RID: 17161 RVA: 0x0009FD2C File Offset: 0x0009DF2C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string algIdExtSource
		{
			get
			{
				return this.algIdExtSourceField;
			}
			set
			{
				this.algIdExtSourceField = value;
			}
		}

		// Token: 0x1700197C RID: 6524
		// (get) Token: 0x0600430A RID: 17162 RVA: 0x0009FD35 File Offset: 0x0009DF35
		// (set) Token: 0x0600430B RID: 17163 RVA: 0x0009FD3D File Offset: 0x0009DF3D
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] cryptProviderTypeExt
		{
			get
			{
				return this.cryptProviderTypeExtField;
			}
			set
			{
				this.cryptProviderTypeExtField = value;
			}
		}

		// Token: 0x1700197D RID: 6525
		// (get) Token: 0x0600430C RID: 17164 RVA: 0x0009FD46 File Offset: 0x0009DF46
		// (set) Token: 0x0600430D RID: 17165 RVA: 0x0009FD4E File Offset: 0x0009DF4E
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string cryptProviderTypeExtSource
		{
			get
			{
				return this.cryptProviderTypeExtSourceField;
			}
			set
			{
				this.cryptProviderTypeExtSourceField = value;
			}
		}

		// Token: 0x1700197E RID: 6526
		// (get) Token: 0x0600430E RID: 17166 RVA: 0x0009FD57 File Offset: 0x0009DF57
		// (set) Token: 0x0600430F RID: 17167 RVA: 0x0009FD5F File Offset: 0x0009DF5F
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "base64Binary")]
		public string hash
		{
			get
			{
				return this.hashField;
			}
			set
			{
				this.hashField = value;
			}
		}

		// Token: 0x1700197F RID: 6527
		// (get) Token: 0x06004310 RID: 17168 RVA: 0x0009FD68 File Offset: 0x0009DF68
		// (set) Token: 0x06004311 RID: 17169 RVA: 0x0009FD70 File Offset: 0x0009DF70
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "base64Binary")]
		public string salt
		{
			get
			{
				return this.saltField;
			}
			set
			{
				this.saltField = value;
			}
		}

		// Token: 0x04002A70 RID: 10864
		private ST_DocProtect editField;

		// Token: 0x04002A71 RID: 10865
		private bool editFieldSpecified;

		// Token: 0x04002A72 RID: 10866
		private ST_OnOff formattingField;

		// Token: 0x04002A73 RID: 10867
		private bool formattingFieldSpecified;

		// Token: 0x04002A74 RID: 10868
		private ST_OnOff enforcementField;

		// Token: 0x04002A75 RID: 10869
		private bool enforcementFieldSpecified;

		// Token: 0x04002A76 RID: 10870
		private ST_CryptProv cryptProviderTypeField;

		// Token: 0x04002A77 RID: 10871
		private bool cryptProviderTypeFieldSpecified;

		// Token: 0x04002A78 RID: 10872
		private ST_AlgClass cryptAlgorithmClassField;

		// Token: 0x04002A79 RID: 10873
		private bool cryptAlgorithmClassFieldSpecified;

		// Token: 0x04002A7A RID: 10874
		private ST_AlgType cryptAlgorithmTypeField;

		// Token: 0x04002A7B RID: 10875
		private bool cryptAlgorithmTypeFieldSpecified;

		// Token: 0x04002A7C RID: 10876
		private string cryptAlgorithmSidField;

		// Token: 0x04002A7D RID: 10877
		private string cryptSpinCountField;

		// Token: 0x04002A7E RID: 10878
		private string cryptProviderField;

		// Token: 0x04002A7F RID: 10879
		private byte[] algIdExtField;

		// Token: 0x04002A80 RID: 10880
		private string algIdExtSourceField;

		// Token: 0x04002A81 RID: 10881
		private byte[] cryptProviderTypeExtField;

		// Token: 0x04002A82 RID: 10882
		private string cryptProviderTypeExtSourceField;

		// Token: 0x04002A83 RID: 10883
		private string hashField;

		// Token: 0x04002A84 RID: 10884
		private string saltField;
	}
}

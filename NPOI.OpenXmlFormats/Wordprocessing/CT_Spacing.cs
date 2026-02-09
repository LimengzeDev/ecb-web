using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000613 RID: 1555
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Spacing
	{
		// Token: 0x06003FC4 RID: 16324 RVA: 0x000965E8 File Offset: 0x000947E8
		public static CT_Spacing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Spacing ct_Spacing = new CT_Spacing();
			ct_Spacing.before = XmlHelper.ReadULong(node.Attributes["w:before"]);
			ct_Spacing.beforeLines = XmlHelper.ReadString(node.Attributes["w:beforeLines"]);
			if (node.Attributes["w:beforeAutospacing"] != null)
			{
				ct_Spacing.beforeAutospacing = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:beforeAutospacing"].Value);
			}
			ct_Spacing.after = XmlHelper.ReadULong(node.Attributes["w:after"]);
			ct_Spacing.afterLines = XmlHelper.ReadString(node.Attributes["w:afterLines"]);
			if (node.Attributes["w:afterAutospacing"] != null)
			{
				ct_Spacing.afterAutospacing = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:afterAutospacing"].Value);
			}
			ct_Spacing.line = XmlHelper.ReadString(node.Attributes["w:line"]);
			if (node.Attributes["w:lineRule"] != null)
			{
				ct_Spacing.lineRule = (ST_LineSpacingRule)Enum.Parse(typeof(ST_LineSpacingRule), node.Attributes["w:lineRule"].Value);
			}
			return ct_Spacing;
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x0009674C File Offset: 0x0009494C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:before", this.before);
			XmlHelper.WriteAttribute(sw, "w:beforeLines", this.beforeLines);
			if (this.beforeAutospacing != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:beforeAutospacing", this.beforeAutospacing.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:after", this.after);
			XmlHelper.WriteAttribute(sw, "w:afterLines", this.afterLines);
			if (this.afterAutospacing != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:afterAutospacing", this.afterAutospacing.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:line", this.line);
			if (this.lineRule != ST_LineSpacingRule.nil)
			{
				XmlHelper.WriteAttribute(sw, "w:lineRule", this.lineRule.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x00096837 File Offset: 0x00094A37
		// (set) Token: 0x06003FC7 RID: 16327 RVA: 0x0009683F File Offset: 0x00094A3F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong before
		{
			get
			{
				return this.beforeField;
			}
			set
			{
				this.beforeField = value;
			}
		}

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x00096848 File Offset: 0x00094A48
		// (set) Token: 0x06003FC9 RID: 16329 RVA: 0x00096850 File Offset: 0x00094A50
		[XmlIgnore]
		public bool beforeSpecified
		{
			get
			{
				return this.beforeFieldSpecified;
			}
			set
			{
				this.beforeFieldSpecified = value;
			}
		}

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x00096859 File Offset: 0x00094A59
		// (set) Token: 0x06003FCB RID: 16331 RVA: 0x00096861 File Offset: 0x00094A61
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string beforeLines
		{
			get
			{
				return this.beforeLinesField;
			}
			set
			{
				this.beforeLinesField = value;
			}
		}

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06003FCC RID: 16332 RVA: 0x0009686A File Offset: 0x00094A6A
		// (set) Token: 0x06003FCD RID: 16333 RVA: 0x00096872 File Offset: 0x00094A72
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff beforeAutospacing
		{
			get
			{
				return this.beforeAutospacingField;
			}
			set
			{
				this.beforeAutospacingField = value;
			}
		}

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x06003FCE RID: 16334 RVA: 0x0009687B File Offset: 0x00094A7B
		// (set) Token: 0x06003FCF RID: 16335 RVA: 0x00096883 File Offset: 0x00094A83
		[XmlIgnore]
		public bool beforeAutospacingSpecified
		{
			get
			{
				return this.beforeAutospacingFieldSpecified;
			}
			set
			{
				this.beforeAutospacingFieldSpecified = value;
			}
		}

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x06003FD0 RID: 16336 RVA: 0x0009688C File Offset: 0x00094A8C
		// (set) Token: 0x06003FD1 RID: 16337 RVA: 0x00096894 File Offset: 0x00094A94
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong after
		{
			get
			{
				return this.afterField;
			}
			set
			{
				this.afterField = value;
			}
		}

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x0009689D File Offset: 0x00094A9D
		// (set) Token: 0x06003FD3 RID: 16339 RVA: 0x000968A5 File Offset: 0x00094AA5
		[XmlIgnore]
		public bool afterSpecified
		{
			get
			{
				return this.afterFieldSpecified;
			}
			set
			{
				this.afterFieldSpecified = value;
			}
		}

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x000968AE File Offset: 0x00094AAE
		// (set) Token: 0x06003FD5 RID: 16341 RVA: 0x000968B6 File Offset: 0x00094AB6
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string afterLines
		{
			get
			{
				return this.afterLinesField;
			}
			set
			{
				this.afterLinesField = value;
			}
		}

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x000968BF File Offset: 0x00094ABF
		// (set) Token: 0x06003FD7 RID: 16343 RVA: 0x000968C7 File Offset: 0x00094AC7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff afterAutospacing
		{
			get
			{
				return this.afterAutospacingField;
			}
			set
			{
				this.afterAutospacingField = value;
			}
		}

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x06003FD8 RID: 16344 RVA: 0x000968D0 File Offset: 0x00094AD0
		// (set) Token: 0x06003FD9 RID: 16345 RVA: 0x000968D8 File Offset: 0x00094AD8
		[XmlIgnore]
		public bool afterAutospacingSpecified
		{
			get
			{
				return this.afterAutospacingFieldSpecified;
			}
			set
			{
				this.afterAutospacingFieldSpecified = value;
			}
		}

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06003FDA RID: 16346 RVA: 0x000968E1 File Offset: 0x00094AE1
		// (set) Token: 0x06003FDB RID: 16347 RVA: 0x000968E9 File Offset: 0x00094AE9
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string line
		{
			get
			{
				return this.lineField;
			}
			set
			{
				this.lineField = value;
			}
		}

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x06003FDC RID: 16348 RVA: 0x000968F2 File Offset: 0x00094AF2
		// (set) Token: 0x06003FDD RID: 16349 RVA: 0x000968FA File Offset: 0x00094AFA
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_LineSpacingRule lineRule
		{
			get
			{
				return this.lineRuleField;
			}
			set
			{
				this.lineRuleField = value;
			}
		}

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x06003FDE RID: 16350 RVA: 0x00096903 File Offset: 0x00094B03
		// (set) Token: 0x06003FDF RID: 16351 RVA: 0x0009690B File Offset: 0x00094B0B
		[XmlIgnore]
		public bool lineRuleSpecified
		{
			get
			{
				return this.lineRuleFieldSpecified;
			}
			set
			{
				this.lineRuleFieldSpecified = value;
			}
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x00096914 File Offset: 0x00094B14
		public bool IsSetBefore()
		{
			return this.beforeField != 0UL;
		}

		// Token: 0x06003FE1 RID: 16353 RVA: 0x00096923 File Offset: 0x00094B23
		public bool IsSetBeforeLines()
		{
			return !string.IsNullOrEmpty(this.beforeLinesField);
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x00096933 File Offset: 0x00094B33
		public bool IsSetLineRule()
		{
			return this.lineRuleField != ST_LineSpacingRule.nil;
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x00096941 File Offset: 0x00094B41
		public bool IsSetAfter()
		{
			return this.afterField != 0UL;
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x00096950 File Offset: 0x00094B50
		public bool IsSetAfterLines()
		{
			return !string.IsNullOrEmpty(this.afterLinesField);
		}

		// Token: 0x040028A3 RID: 10403
		private ulong beforeField;

		// Token: 0x040028A4 RID: 10404
		private bool beforeFieldSpecified;

		// Token: 0x040028A5 RID: 10405
		private string beforeLinesField;

		// Token: 0x040028A6 RID: 10406
		private ST_OnOff beforeAutospacingField;

		// Token: 0x040028A7 RID: 10407
		private bool beforeAutospacingFieldSpecified;

		// Token: 0x040028A8 RID: 10408
		private ulong afterField;

		// Token: 0x040028A9 RID: 10409
		private bool afterFieldSpecified;

		// Token: 0x040028AA RID: 10410
		private string afterLinesField;

		// Token: 0x040028AB RID: 10411
		private ST_OnOff afterAutospacingField;

		// Token: 0x040028AC RID: 10412
		private bool afterAutospacingFieldSpecified;

		// Token: 0x040028AD RID: 10413
		private string lineField;

		// Token: 0x040028AE RID: 10414
		private ST_LineSpacingRule lineRuleField;

		// Token: 0x040028AF RID: 10415
		private bool lineRuleFieldSpecified;
	}
}

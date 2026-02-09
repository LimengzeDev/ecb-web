using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003B4 RID: 948
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Border
	{
		// Token: 0x060025CB RID: 9675 RVA: 0x0006605C File Offset: 0x0006425C
		public CT_Border()
		{
			this.themeColor = ST_ThemeColor.none;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0006606C File Offset: 0x0006426C
		public static CT_Border Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Border ct_Border = new CT_Border();
			if (node.Attributes["w:val"] != null)
			{
				ct_Border.val = (ST_Border)Enum.Parse(typeof(ST_Border), node.Attributes["w:val"].Value);
			}
			ct_Border.color = XmlHelper.ReadString(node.Attributes["w:color"]);
			if (node.Attributes["w:themeColor"] != null)
			{
				ct_Border.themeColor = (ST_ThemeColor)Enum.Parse(typeof(ST_ThemeColor), node.Attributes["w:themeColor"].Value);
			}
			ct_Border.themeTint = XmlHelper.ReadBytes(node.Attributes["w:themeTint"]);
			ct_Border.themeShade = XmlHelper.ReadBytes(node.Attributes["w:themeShade"]);
			ct_Border.sz = XmlHelper.ReadULong(node.Attributes["w:sz"]);
			ct_Border.space = XmlHelper.ReadULong(node.Attributes["w:space"]);
			if (node.Attributes["w:shadow"] != null)
			{
				ct_Border.shadow = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:shadow"].Value);
			}
			if (node.Attributes["w:frame"] != null)
			{
				ct_Border.frame = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:frame"].Value);
			}
			return ct_Border;
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x00066210 File Offset: 0x00064410
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			if (this.themeColor != ST_ThemeColor.none)
			{
				XmlHelper.WriteAttribute(sw, "w:themeColor", this.themeColor.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:themeTint", this.themeTint);
			XmlHelper.WriteAttribute(sw, "w:themeShade", this.themeShade);
			XmlHelper.WriteAttribute(sw, "w:sz", this.sz);
			XmlHelper.WriteAttribute(sw, "w:space", this.space, true);
			XmlHelper.WriteAttribute(sw, "w:color", this.color);
			if (this.shadow != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:shadow", this.shadow.ToString());
			}
			if (this.frame != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:frame", this.frame.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x00066317 File Offset: 0x00064517
		// (set) Token: 0x060025CF RID: 9679 RVA: 0x0006631F File Offset: 0x0006451F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Border val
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

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x00066328 File Offset: 0x00064528
		// (set) Token: 0x060025D1 RID: 9681 RVA: 0x00066330 File Offset: 0x00064530
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x00066339 File Offset: 0x00064539
		// (set) Token: 0x060025D3 RID: 9683 RVA: 0x00066341 File Offset: 0x00064541
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ThemeColor themeColor
		{
			get
			{
				return this.themeColorField;
			}
			set
			{
				this.themeColorField = value;
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x0006634A File Offset: 0x0006454A
		// (set) Token: 0x060025D5 RID: 9685 RVA: 0x00066352 File Offset: 0x00064552
		[XmlIgnore]
		public bool themeColorSpecified
		{
			get
			{
				return this.themeColorFieldSpecified;
			}
			set
			{
				this.themeColorFieldSpecified = value;
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x0006635B File Offset: 0x0006455B
		// (set) Token: 0x060025D7 RID: 9687 RVA: 0x00066363 File Offset: 0x00064563
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] themeTint
		{
			get
			{
				return this.themeTintField;
			}
			set
			{
				this.themeTintField = value;
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x0006636C File Offset: 0x0006456C
		// (set) Token: 0x060025D9 RID: 9689 RVA: 0x00066374 File Offset: 0x00064574
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] themeShade
		{
			get
			{
				return this.themeShadeField;
			}
			set
			{
				this.themeShadeField = value;
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x060025DA RID: 9690 RVA: 0x0006637D File Offset: 0x0006457D
		// (set) Token: 0x060025DB RID: 9691 RVA: 0x00066385 File Offset: 0x00064585
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x060025DC RID: 9692 RVA: 0x0006638E File Offset: 0x0006458E
		// (set) Token: 0x060025DD RID: 9693 RVA: 0x00066396 File Offset: 0x00064596
		[XmlIgnore]
		public bool szSpecified
		{
			get
			{
				return this.szFieldSpecified;
			}
			set
			{
				this.szFieldSpecified = value;
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060025DE RID: 9694 RVA: 0x0006639F File Offset: 0x0006459F
		// (set) Token: 0x060025DF RID: 9695 RVA: 0x000663A7 File Offset: 0x000645A7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong space
		{
			get
			{
				return this.spaceField;
			}
			set
			{
				this.spaceField = value;
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060025E0 RID: 9696 RVA: 0x000663B0 File Offset: 0x000645B0
		// (set) Token: 0x060025E1 RID: 9697 RVA: 0x000663B8 File Offset: 0x000645B8
		[XmlIgnore]
		public bool spaceSpecified
		{
			get
			{
				return this.spaceFieldSpecified;
			}
			set
			{
				this.spaceFieldSpecified = value;
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x000663C1 File Offset: 0x000645C1
		// (set) Token: 0x060025E3 RID: 9699 RVA: 0x000663C9 File Offset: 0x000645C9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060025E4 RID: 9700 RVA: 0x000663D2 File Offset: 0x000645D2
		// (set) Token: 0x060025E5 RID: 9701 RVA: 0x000663DA File Offset: 0x000645DA
		[XmlIgnore]
		public bool shadowSpecified
		{
			get
			{
				return this.shadowFieldSpecified;
			}
			set
			{
				this.shadowFieldSpecified = value;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x000663E3 File Offset: 0x000645E3
		// (set) Token: 0x060025E7 RID: 9703 RVA: 0x000663EB File Offset: 0x000645EB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff frame
		{
			get
			{
				return this.frameField;
			}
			set
			{
				this.frameField = value;
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060025E8 RID: 9704 RVA: 0x000663F4 File Offset: 0x000645F4
		// (set) Token: 0x060025E9 RID: 9705 RVA: 0x000663FC File Offset: 0x000645FC
		[XmlIgnore]
		public bool frameSpecified
		{
			get
			{
				return this.frameFieldSpecified;
			}
			set
			{
				this.frameFieldSpecified = value;
			}
		}

		// Token: 0x040016A3 RID: 5795
		private ST_Border valField;

		// Token: 0x040016A4 RID: 5796
		private string colorField;

		// Token: 0x040016A5 RID: 5797
		private ST_ThemeColor themeColorField;

		// Token: 0x040016A6 RID: 5798
		private bool themeColorFieldSpecified;

		// Token: 0x040016A7 RID: 5799
		private byte[] themeTintField;

		// Token: 0x040016A8 RID: 5800
		private byte[] themeShadeField;

		// Token: 0x040016A9 RID: 5801
		private ulong szField;

		// Token: 0x040016AA RID: 5802
		private bool szFieldSpecified;

		// Token: 0x040016AB RID: 5803
		private ulong spaceField;

		// Token: 0x040016AC RID: 5804
		private bool spaceFieldSpecified;

		// Token: 0x040016AD RID: 5805
		private ST_OnOff shadowField;

		// Token: 0x040016AE RID: 5806
		private bool shadowFieldSpecified;

		// Token: 0x040016AF RID: 5807
		private ST_OnOff frameField;

		// Token: 0x040016B0 RID: 5808
		private bool frameFieldSpecified;
	}
}

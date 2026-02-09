using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003AB RID: 939
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Shd
	{
		// Token: 0x06002585 RID: 9605 RVA: 0x00065770 File Offset: 0x00063970
		public CT_Shd()
		{
			this.themeColorField = ST_ThemeColor.none;
			this.themeFillField = ST_ThemeColor.none;
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x00065788 File Offset: 0x00063988
		public static CT_Shd Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shd ct_Shd = new CT_Shd();
			if (node.Attributes["w:val"] != null)
			{
				ct_Shd.val = (ST_Shd)Enum.Parse(typeof(ST_Shd), node.Attributes["w:val"].Value);
			}
			ct_Shd.color = XmlHelper.ReadString(node.Attributes["w:color"]);
			if (node.Attributes["w:themeColor"] != null)
			{
				ct_Shd.themeColor = (ST_ThemeColor)Enum.Parse(typeof(ST_ThemeColor), node.Attributes["w:themeColor"].Value);
			}
			ct_Shd.themeTint = XmlHelper.ReadBytes(node.Attributes["w:themeTint"]);
			ct_Shd.themeShade = XmlHelper.ReadBytes(node.Attributes["w:themeShade"]);
			ct_Shd.fill = XmlHelper.ReadString(node.Attributes["w:fill"]);
			if (node.Attributes["w:themeFill"] != null)
			{
				ct_Shd.themeFill = (ST_ThemeColor)Enum.Parse(typeof(ST_ThemeColor), node.Attributes["w:themeFill"].Value);
			}
			ct_Shd.themeFillTint = XmlHelper.ReadBytes(node.Attributes["w:themeFillTint"]);
			ct_Shd.themeFillShade = XmlHelper.ReadBytes(node.Attributes["w:themeFillShade"]);
			return ct_Shd;
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x00065908 File Offset: 0x00063B08
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			XmlHelper.WriteAttribute(sw, "w:color", this.color);
			if (this.themeColor != ST_ThemeColor.none)
			{
				XmlHelper.WriteAttribute(sw, "w:themeColor", this.themeColor.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:themeTint", this.themeTint);
			XmlHelper.WriteAttribute(sw, "w:themeShade", this.themeShade);
			XmlHelper.WriteAttribute(sw, "w:fill", this.fill);
			if (this.themeFill != ST_ThemeColor.none)
			{
				XmlHelper.WriteAttribute(sw, "w:themeFill", this.themeFill.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:themeFillTint", this.themeFillTint);
			XmlHelper.WriteAttribute(sw, "w:themeFillShade", this.themeFillShade);
			sw.Write("/>");
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x000659F8 File Offset: 0x00063BF8
		// (set) Token: 0x06002589 RID: 9609 RVA: 0x00065A00 File Offset: 0x00063C00
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Shd val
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

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x00065A09 File Offset: 0x00063C09
		// (set) Token: 0x0600258B RID: 9611 RVA: 0x00065A11 File Offset: 0x00063C11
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

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x00065A1A File Offset: 0x00063C1A
		// (set) Token: 0x0600258D RID: 9613 RVA: 0x00065A22 File Offset: 0x00063C22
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

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x00065A2B File Offset: 0x00063C2B
		// (set) Token: 0x0600258F RID: 9615 RVA: 0x00065A33 File Offset: 0x00063C33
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

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06002590 RID: 9616 RVA: 0x00065A3C File Offset: 0x00063C3C
		// (set) Token: 0x06002591 RID: 9617 RVA: 0x00065A44 File Offset: 0x00063C44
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

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06002592 RID: 9618 RVA: 0x00065A4D File Offset: 0x00063C4D
		// (set) Token: 0x06002593 RID: 9619 RVA: 0x00065A55 File Offset: 0x00063C55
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

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x00065A5E File Offset: 0x00063C5E
		// (set) Token: 0x06002595 RID: 9621 RVA: 0x00065A66 File Offset: 0x00063C66
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x00065A6F File Offset: 0x00063C6F
		// (set) Token: 0x06002597 RID: 9623 RVA: 0x00065A77 File Offset: 0x00063C77
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ThemeColor themeFill
		{
			get
			{
				return this.themeFillField;
			}
			set
			{
				this.themeFillField = value;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x00065A80 File Offset: 0x00063C80
		// (set) Token: 0x06002599 RID: 9625 RVA: 0x00065A88 File Offset: 0x00063C88
		[XmlIgnore]
		public bool themeFillSpecified
		{
			get
			{
				return this.themeFillFieldSpecified;
			}
			set
			{
				this.themeFillFieldSpecified = value;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x0600259A RID: 9626 RVA: 0x00065A91 File Offset: 0x00063C91
		// (set) Token: 0x0600259B RID: 9627 RVA: 0x00065A99 File Offset: 0x00063C99
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] themeFillTint
		{
			get
			{
				return this.themeFillTintField;
			}
			set
			{
				this.themeFillTintField = value;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x0600259C RID: 9628 RVA: 0x00065AA2 File Offset: 0x00063CA2
		// (set) Token: 0x0600259D RID: 9629 RVA: 0x00065AAA File Offset: 0x00063CAA
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] themeFillShade
		{
			get
			{
				return this.themeFillShadeField;
			}
			set
			{
				this.themeFillShadeField = value;
			}
		}

		// Token: 0x04001647 RID: 5703
		private ST_Shd valField;

		// Token: 0x04001648 RID: 5704
		private string colorField;

		// Token: 0x04001649 RID: 5705
		private ST_ThemeColor themeColorField;

		// Token: 0x0400164A RID: 5706
		private bool themeColorFieldSpecified;

		// Token: 0x0400164B RID: 5707
		private byte[] themeTintField;

		// Token: 0x0400164C RID: 5708
		private byte[] themeShadeField;

		// Token: 0x0400164D RID: 5709
		private string fillField;

		// Token: 0x0400164E RID: 5710
		private ST_ThemeColor themeFillField;

		// Token: 0x0400164F RID: 5711
		private bool themeFillFieldSpecified;

		// Token: 0x04001650 RID: 5712
		private byte[] themeFillTintField;

		// Token: 0x04001651 RID: 5713
		private byte[] themeFillShadeField;
	}
}

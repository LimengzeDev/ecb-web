using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003B0 RID: 944
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Underline
	{
		// Token: 0x060025B5 RID: 9653 RVA: 0x00065DA1 File Offset: 0x00063FA1
		public CT_Underline()
		{
			this.themeColorField = ST_ThemeColor.none;
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00065DB0 File Offset: 0x00063FB0
		public static CT_Underline Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Underline ct_Underline = new CT_Underline();
			if (node.Attributes["w:val"] != null)
			{
				ct_Underline.val = (ST_Underline)Enum.Parse(typeof(ST_Underline), node.Attributes["w:val"].Value);
			}
			ct_Underline.color = XmlHelper.ReadString(node.Attributes["w:color"]);
			if (node.Attributes["w:themeColor"] != null)
			{
				ct_Underline.themeColor = (ST_ThemeColor)Enum.Parse(typeof(ST_ThemeColor), node.Attributes["w:themeColor"].Value);
			}
			ct_Underline.themeTint = XmlHelper.ReadBytes(node.Attributes["w:themeTint"]);
			ct_Underline.themeShade = XmlHelper.ReadBytes(node.Attributes["w:themeShade"]);
			return ct_Underline;
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x00065E9C File Offset: 0x0006409C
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
			sw.Write("/>");
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x00065F36 File Offset: 0x00064136
		// (set) Token: 0x060025B9 RID: 9657 RVA: 0x00065F3E File Offset: 0x0006413E
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Underline val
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

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00065F47 File Offset: 0x00064147
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x00065F4F File Offset: 0x0006414F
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

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x00065F58 File Offset: 0x00064158
		// (set) Token: 0x060025BD RID: 9661 RVA: 0x00065F60 File Offset: 0x00064160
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

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x00065F69 File Offset: 0x00064169
		// (set) Token: 0x060025BF RID: 9663 RVA: 0x00065F71 File Offset: 0x00064171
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

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x00065F7A File Offset: 0x0006417A
		// (set) Token: 0x060025C1 RID: 9665 RVA: 0x00065F82 File Offset: 0x00064182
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

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x00065F8B File Offset: 0x0006418B
		// (set) Token: 0x060025C3 RID: 9667 RVA: 0x00065F93 File Offset: 0x00064193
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

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x00065F9C File Offset: 0x0006419C
		// (set) Token: 0x060025C5 RID: 9669 RVA: 0x00065FA4 File Offset: 0x000641A4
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

		// Token: 0x04001680 RID: 5760
		private ST_Underline valField;

		// Token: 0x04001681 RID: 5761
		private bool valFieldSpecified;

		// Token: 0x04001682 RID: 5762
		private string colorField;

		// Token: 0x04001683 RID: 5763
		private ST_ThemeColor themeColorField;

		// Token: 0x04001684 RID: 5764
		private bool themeColorFieldSpecified;

		// Token: 0x04001685 RID: 5765
		private byte[] themeTintField;

		// Token: 0x04001686 RID: 5766
		private byte[] themeShadeField;
	}
}

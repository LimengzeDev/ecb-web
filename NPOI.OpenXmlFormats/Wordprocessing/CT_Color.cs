using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003AF RID: 943
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Color
	{
		// Token: 0x060025A8 RID: 9640 RVA: 0x00065C0E File Offset: 0x00063E0E
		public CT_Color()
		{
			this.themeColorField = ST_ThemeColor.none;
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x00065C20 File Offset: 0x00063E20
		public static CT_Color Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Color ct_Color = new CT_Color();
			ct_Color.val = XmlHelper.ReadString(node.Attributes["w:val"]);
			if (node.Attributes["w:themeColor"] != null)
			{
				ct_Color.themeColor = (ST_ThemeColor)Enum.Parse(typeof(ST_ThemeColor), node.Attributes["w:themeColor"].Value);
			}
			ct_Color.themeTint = XmlHelper.ReadBytes(node.Attributes["w:themeTint"]);
			ct_Color.themeShade = XmlHelper.ReadBytes(node.Attributes["w:themeShade"]);
			return ct_Color;
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x00065CCC File Offset: 0x00063ECC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val, true);
			if (this.themeColorField != ST_ThemeColor.none)
			{
				XmlHelper.WriteAttribute(sw, "w:themeColor", this.themeColor.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:themeTint", this.themeTint);
			XmlHelper.WriteAttribute(sw, "w:themeShade", this.themeShade);
			sw.Write("/>");
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x00065D4C File Offset: 0x00063F4C
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x00065D54 File Offset: 0x00063F54
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string val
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

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x00065D5D File Offset: 0x00063F5D
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x00065D65 File Offset: 0x00063F65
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

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x00065D6E File Offset: 0x00063F6E
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x00065D76 File Offset: 0x00063F76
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

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00065D7F File Offset: 0x00063F7F
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x00065D87 File Offset: 0x00063F87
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

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x00065D90 File Offset: 0x00063F90
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x00065D98 File Offset: 0x00063F98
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

		// Token: 0x0400167B RID: 5755
		private string valField;

		// Token: 0x0400167C RID: 5756
		private ST_ThemeColor themeColorField;

		// Token: 0x0400167D RID: 5757
		private bool themeColorFieldSpecified;

		// Token: 0x0400167E RID: 5758
		private byte[] themeTintField;

		// Token: 0x0400167F RID: 5759
		private byte[] themeShadeField;
	}
}

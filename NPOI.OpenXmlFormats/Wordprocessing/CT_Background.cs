using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000389 RID: 905
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Background : CT_PictureBase
	{
		// Token: 0x0600245E RID: 9310 RVA: 0x000603F0 File Offset: 0x0005E5F0
		public CT_Background()
		{
			this.themeColorField = ST_ThemeColor.none;
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x00060400 File Offset: 0x0005E600
		public static CT_Background Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Background ct_Background = new CT_Background();
			ct_Background.color = XmlHelper.ReadString(node.Attributes["w:color"]);
			if (node.Attributes["w:themeColor"] != null)
			{
				ct_Background.themeColor = (ST_ThemeColor)Enum.Parse(typeof(ST_ThemeColor), node.Attributes["w:themeColor"].Value);
			}
			ct_Background.themeTint = XmlHelper.ReadBytes(node.Attributes["w:themeTint"]);
			ct_Background.themeShade = XmlHelper.ReadBytes(node.Attributes["w:themeShade"]);
			return ct_Background;
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000604AC File Offset: 0x0005E6AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.themeColorField != ST_ThemeColor.none)
			{
				XmlHelper.WriteAttribute(sw, "w:themeColor", this.themeColor.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:themeTint", this.themeTint);
			XmlHelper.WriteAttribute(sw, "w:themeShade", this.themeShade);
			XmlHelper.WriteAttribute(sw, "w:color", this.color);
			sw.Write("/>");
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x0006052B File Offset: 0x0005E72B
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x00060533 File Offset: 0x0005E733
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

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x0006053C File Offset: 0x0005E73C
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x00060544 File Offset: 0x0005E744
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

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x0006054D File Offset: 0x0005E74D
		// (set) Token: 0x06002466 RID: 9318 RVA: 0x00060555 File Offset: 0x0005E755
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

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x0006055E File Offset: 0x0005E75E
		// (set) Token: 0x06002468 RID: 9320 RVA: 0x00060566 File Offset: 0x0005E766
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

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x0006056F File Offset: 0x0005E76F
		// (set) Token: 0x0600246A RID: 9322 RVA: 0x00060577 File Offset: 0x0005E777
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

		// Token: 0x04001526 RID: 5414
		private string colorField;

		// Token: 0x04001527 RID: 5415
		private ST_ThemeColor themeColorField;

		// Token: 0x04001528 RID: 5416
		private bool themeColorFieldSpecified;

		// Token: 0x04001529 RID: 5417
		private byte[] themeTintField;

		// Token: 0x0400152A RID: 5418
		private byte[] themeShadeField;
	}
}

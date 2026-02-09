using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E8 RID: 744
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Fonts
	{
		// Token: 0x06002001 RID: 8193 RVA: 0x0004FE40 File Offset: 0x0004E040
		public CT_Fonts()
		{
			this.hintField = ST_Hint.@default;
			this.csthemeField = ST_Theme.majorEastAsia;
			this.eastAsiaThemeField = ST_Theme.majorEastAsia;
			this.hAnsiThemeField = ST_Theme.majorEastAsia;
			this.asciiThemeField = ST_Theme.majorEastAsia;
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0004FE6C File Offset: 0x0004E06C
		public static CT_Fonts Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Fonts ct_Fonts = new CT_Fonts();
			ct_Fonts.ascii = XmlHelper.ReadString(node.Attributes["w:ascii"]);
			ct_Fonts.hAnsi = XmlHelper.ReadString(node.Attributes["w:hAnsi"]);
			ct_Fonts.eastAsia = XmlHelper.ReadString(node.Attributes["w:eastAsia"]);
			ct_Fonts.cs = XmlHelper.ReadString(node.Attributes["w:cs"]);
			if (node.Attributes["w:hint"] != null && node.Attributes["w:hint"].Value != "default")
			{
				ct_Fonts.hint = (ST_Hint)Enum.Parse(typeof(ST_Hint), node.Attributes["w:hint"].Value);
			}
			if (node.Attributes["w:asciiTheme"] != null)
			{
				ct_Fonts.asciiTheme = (ST_Theme)Enum.Parse(typeof(ST_Theme), node.Attributes["w:asciiTheme"].Value);
			}
			if (node.Attributes["w:hAnsiTheme"] != null)
			{
				ct_Fonts.hAnsiTheme = (ST_Theme)Enum.Parse(typeof(ST_Theme), node.Attributes["w:hAnsiTheme"].Value);
			}
			if (node.Attributes["w:eastAsiaTheme"] != null)
			{
				ct_Fonts.eastAsiaTheme = (ST_Theme)Enum.Parse(typeof(ST_Theme), node.Attributes["w:eastAsiaTheme"].Value);
			}
			if (node.Attributes["w:cstheme"] != null)
			{
				ct_Fonts.cstheme = (ST_Theme)Enum.Parse(typeof(ST_Theme), node.Attributes["w:cstheme"].Value);
			}
			return ct_Fonts;
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x00050058 File Offset: 0x0004E258
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:ascii", this.ascii);
			XmlHelper.WriteAttribute(sw, "w:eastAsia", this.eastAsia);
			XmlHelper.WriteAttribute(sw, "w:hAnsi", this.hAnsi);
			XmlHelper.WriteAttribute(sw, "w:cs", this.cs);
			if (this.hint != ST_Hint.@default)
			{
				XmlHelper.WriteAttribute(sw, "w:hint", this.hint.ToString());
			}
			if (this.asciiTheme != ST_Theme.majorEastAsia)
			{
				XmlHelper.WriteAttribute(sw, "w:asciiTheme", this.asciiTheme.ToString());
			}
			if (this.eastAsiaTheme != ST_Theme.majorEastAsia)
			{
				XmlHelper.WriteAttribute(sw, "w:eastAsiaTheme", this.eastAsiaTheme.ToString());
			}
			if (this.hAnsiTheme != ST_Theme.majorEastAsia)
			{
				XmlHelper.WriteAttribute(sw, "w:hAnsiTheme", this.hAnsiTheme.ToString());
			}
			if (this.cstheme != ST_Theme.majorEastAsia)
			{
				XmlHelper.WriteAttribute(sw, "w:cstheme", this.cstheme.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002004 RID: 8196 RVA: 0x00050174 File Offset: 0x0004E374
		// (set) Token: 0x06002005 RID: 8197 RVA: 0x0005017C File Offset: 0x0004E37C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Hint hint
		{
			get
			{
				return this.hintField;
			}
			set
			{
				this.hintField = value;
				this.hintFieldSpecified = true;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x0005018C File Offset: 0x0004E38C
		// (set) Token: 0x06002007 RID: 8199 RVA: 0x00050194 File Offset: 0x0004E394
		[XmlIgnore]
		public bool hintSpecified
		{
			get
			{
				return this.hintFieldSpecified;
			}
			set
			{
				this.hintFieldSpecified = value;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x0005019D File Offset: 0x0004E39D
		// (set) Token: 0x06002009 RID: 8201 RVA: 0x000501A5 File Offset: 0x0004E3A5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string ascii
		{
			get
			{
				return this.asciiField;
			}
			set
			{
				this.asciiField = value;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600200A RID: 8202 RVA: 0x000501AE File Offset: 0x0004E3AE
		// (set) Token: 0x0600200B RID: 8203 RVA: 0x000501B6 File Offset: 0x0004E3B6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string hAnsi
		{
			get
			{
				return this.hAnsiField;
			}
			set
			{
				this.hAnsiField = value;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x000501BF File Offset: 0x0004E3BF
		// (set) Token: 0x0600200D RID: 8205 RVA: 0x000501C7 File Offset: 0x0004E3C7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string eastAsia
		{
			get
			{
				return this.eastAsiaField;
			}
			set
			{
				this.eastAsiaField = value;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600200E RID: 8206 RVA: 0x000501D0 File Offset: 0x0004E3D0
		// (set) Token: 0x0600200F RID: 8207 RVA: 0x000501D8 File Offset: 0x0004E3D8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string cs
		{
			get
			{
				return this.csField;
			}
			set
			{
				this.csField = value;
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002010 RID: 8208 RVA: 0x000501E1 File Offset: 0x0004E3E1
		// (set) Token: 0x06002011 RID: 8209 RVA: 0x000501E9 File Offset: 0x0004E3E9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Theme asciiTheme
		{
			get
			{
				return this.asciiThemeField;
			}
			set
			{
				this.asciiThemeField = value;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002012 RID: 8210 RVA: 0x000501F2 File Offset: 0x0004E3F2
		// (set) Token: 0x06002013 RID: 8211 RVA: 0x000501FA File Offset: 0x0004E3FA
		[XmlIgnore]
		public bool asciiThemeSpecified
		{
			get
			{
				return this.asciiThemeFieldSpecified;
			}
			set
			{
				this.asciiThemeFieldSpecified = value;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x00050203 File Offset: 0x0004E403
		// (set) Token: 0x06002015 RID: 8213 RVA: 0x0005020B File Offset: 0x0004E40B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Theme hAnsiTheme
		{
			get
			{
				return this.hAnsiThemeField;
			}
			set
			{
				this.hAnsiThemeField = value;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x00050214 File Offset: 0x0004E414
		// (set) Token: 0x06002017 RID: 8215 RVA: 0x0005021C File Offset: 0x0004E41C
		[XmlIgnore]
		public bool hAnsiThemeSpecified
		{
			get
			{
				return this.hAnsiThemeFieldSpecified;
			}
			set
			{
				this.hAnsiThemeFieldSpecified = value;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x00050225 File Offset: 0x0004E425
		// (set) Token: 0x06002019 RID: 8217 RVA: 0x0005022D File Offset: 0x0004E42D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Theme eastAsiaTheme
		{
			get
			{
				return this.eastAsiaThemeField;
			}
			set
			{
				this.eastAsiaThemeField = value;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x00050236 File Offset: 0x0004E436
		// (set) Token: 0x0600201B RID: 8219 RVA: 0x0005023E File Offset: 0x0004E43E
		[XmlIgnore]
		public bool eastAsiaThemeSpecified
		{
			get
			{
				return this.eastAsiaThemeFieldSpecified;
			}
			set
			{
				this.eastAsiaThemeFieldSpecified = value;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600201C RID: 8220 RVA: 0x00050247 File Offset: 0x0004E447
		// (set) Token: 0x0600201D RID: 8221 RVA: 0x0005024F File Offset: 0x0004E44F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Theme cstheme
		{
			get
			{
				return this.csthemeField;
			}
			set
			{
				this.csthemeField = value;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600201E RID: 8222 RVA: 0x00050258 File Offset: 0x0004E458
		// (set) Token: 0x0600201F RID: 8223 RVA: 0x00050260 File Offset: 0x0004E460
		[XmlIgnore]
		public bool csthemeSpecified
		{
			get
			{
				return this.csthemeFieldSpecified;
			}
			set
			{
				this.csthemeFieldSpecified = value;
			}
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x00050269 File Offset: 0x0004E469
		public bool IsSetHAnsi()
		{
			return !string.IsNullOrEmpty(this.hAnsiField);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00050279 File Offset: 0x0004E479
		public bool IsSetCs()
		{
			return !string.IsNullOrEmpty(this.csField);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x00050289 File Offset: 0x0004E489
		public bool IsSetEastAsia()
		{
			return !string.IsNullOrEmpty(this.eastAsiaField);
		}

		// Token: 0x0400115D RID: 4445
		private ST_Hint hintField;

		// Token: 0x0400115E RID: 4446
		private bool hintFieldSpecified;

		// Token: 0x0400115F RID: 4447
		private string asciiField;

		// Token: 0x04001160 RID: 4448
		private string hAnsiField;

		// Token: 0x04001161 RID: 4449
		private string eastAsiaField;

		// Token: 0x04001162 RID: 4450
		private string csField;

		// Token: 0x04001163 RID: 4451
		private ST_Theme asciiThemeField;

		// Token: 0x04001164 RID: 4452
		private bool asciiThemeFieldSpecified;

		// Token: 0x04001165 RID: 4453
		private ST_Theme hAnsiThemeField;

		// Token: 0x04001166 RID: 4454
		private bool hAnsiThemeFieldSpecified;

		// Token: 0x04001167 RID: 4455
		private ST_Theme eastAsiaThemeField;

		// Token: 0x04001168 RID: 4456
		private bool eastAsiaThemeFieldSpecified;

		// Token: 0x04001169 RID: 4457
		private ST_Theme csthemeField;

		// Token: 0x0400116A RID: 4458
		private bool csthemeFieldSpecified;
	}
}

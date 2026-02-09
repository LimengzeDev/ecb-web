using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005BA RID: 1466
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextPath
	{
		// Token: 0x06003A82 RID: 14978 RVA: 0x0008CDD4 File Offset: 0x0008AFD4
		public static CT_TextPath Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextPath ct_TextPath = new CT_TextPath();
			ct_TextPath.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			ct_TextPath.style = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["style"]);
			if (node.Attributes["on"] != null)
			{
				ct_TextPath.on = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["on"]);
			}
			if (node.Attributes["fitshape"] != null)
			{
				ct_TextPath.fitshape = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["fitshape"]);
			}
			if (node.Attributes["fitpath"] != null)
			{
				ct_TextPath.fitpath = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["fitpath"]);
			}
			if (node.Attributes["trim"] != null)
			{
				ct_TextPath.trim = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["trim"]);
			}
			if (node.Attributes["xscale"] != null)
			{
				ct_TextPath.xscale = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["xscale"]);
			}
			ct_TextPath.@string = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["string"]);
			return ct_TextPath;
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x0008CF20 File Offset: 0x0008B120
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "style", this.style);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "on", this.on);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "fitshape", this.fitshape);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "fitpath", this.fitpath);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "trim", this.trim);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "xscale", this.xscale);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "string", this.@string);
			sw.Write(">");
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06003A84 RID: 14980 RVA: 0x0008CFE2 File Offset: 0x0008B1E2
		// (set) Token: 0x06003A85 RID: 14981 RVA: 0x0008CFEA File Offset: 0x0008B1EA
		[XmlAttribute]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06003A86 RID: 14982 RVA: 0x0008CFF3 File Offset: 0x0008B1F3
		// (set) Token: 0x06003A87 RID: 14983 RVA: 0x0008CFFB File Offset: 0x0008B1FB
		[XmlAttribute]
		public string style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06003A88 RID: 14984 RVA: 0x0008D004 File Offset: 0x0008B204
		// (set) Token: 0x06003A89 RID: 14985 RVA: 0x0008D00C File Offset: 0x0008B20C
		[XmlAttribute]
		public ST_TrueFalse on
		{
			get
			{
				return this.onField;
			}
			set
			{
				this.onField = value;
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06003A8A RID: 14986 RVA: 0x0008D015 File Offset: 0x0008B215
		// (set) Token: 0x06003A8B RID: 14987 RVA: 0x0008D01D File Offset: 0x0008B21D
		[XmlIgnore]
		public bool onSpecified
		{
			get
			{
				return this.onFieldSpecified;
			}
			set
			{
				this.onFieldSpecified = value;
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06003A8C RID: 14988 RVA: 0x0008D026 File Offset: 0x0008B226
		// (set) Token: 0x06003A8D RID: 14989 RVA: 0x0008D02E File Offset: 0x0008B22E
		[XmlAttribute]
		public ST_TrueFalse fitshape
		{
			get
			{
				return this.fitshapeField;
			}
			set
			{
				this.fitshapeField = value;
			}
		}

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06003A8E RID: 14990 RVA: 0x0008D037 File Offset: 0x0008B237
		// (set) Token: 0x06003A8F RID: 14991 RVA: 0x0008D03F File Offset: 0x0008B23F
		[XmlIgnore]
		public bool fitshapeSpecified
		{
			get
			{
				return this.fitshapeFieldSpecified;
			}
			set
			{
				this.fitshapeFieldSpecified = value;
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06003A90 RID: 14992 RVA: 0x0008D048 File Offset: 0x0008B248
		// (set) Token: 0x06003A91 RID: 14993 RVA: 0x0008D050 File Offset: 0x0008B250
		[XmlAttribute]
		public ST_TrueFalse fitpath
		{
			get
			{
				return this.fitpathField;
			}
			set
			{
				this.fitpathField = value;
			}
		}

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06003A92 RID: 14994 RVA: 0x0008D059 File Offset: 0x0008B259
		// (set) Token: 0x06003A93 RID: 14995 RVA: 0x0008D061 File Offset: 0x0008B261
		[XmlIgnore]
		public bool fitpathSpecified
		{
			get
			{
				return this.fitpathFieldSpecified;
			}
			set
			{
				this.fitpathFieldSpecified = value;
			}
		}

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x0008D06A File Offset: 0x0008B26A
		// (set) Token: 0x06003A95 RID: 14997 RVA: 0x0008D072 File Offset: 0x0008B272
		[XmlAttribute]
		public ST_TrueFalse trim
		{
			get
			{
				return this.trimField;
			}
			set
			{
				this.trimField = value;
			}
		}

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x0008D07B File Offset: 0x0008B27B
		// (set) Token: 0x06003A97 RID: 14999 RVA: 0x0008D083 File Offset: 0x0008B283
		[XmlIgnore]
		public bool trimSpecified
		{
			get
			{
				return this.trimFieldSpecified;
			}
			set
			{
				this.trimFieldSpecified = value;
			}
		}

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06003A98 RID: 15000 RVA: 0x0008D08C File Offset: 0x0008B28C
		// (set) Token: 0x06003A99 RID: 15001 RVA: 0x0008D094 File Offset: 0x0008B294
		[XmlAttribute]
		public ST_TrueFalse xscale
		{
			get
			{
				return this.xscaleField;
			}
			set
			{
				this.xscaleField = value;
			}
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06003A9A RID: 15002 RVA: 0x0008D09D File Offset: 0x0008B29D
		// (set) Token: 0x06003A9B RID: 15003 RVA: 0x0008D0A5 File Offset: 0x0008B2A5
		[XmlIgnore]
		public bool xscaleSpecified
		{
			get
			{
				return this.xscaleFieldSpecified;
			}
			set
			{
				this.xscaleFieldSpecified = value;
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x0008D0AE File Offset: 0x0008B2AE
		// (set) Token: 0x06003A9D RID: 15005 RVA: 0x0008D0B6 File Offset: 0x0008B2B6
		[XmlAttribute]
		public string @string
		{
			get
			{
				return this.stringField;
			}
			set
			{
				this.stringField = value;
			}
		}

		// Token: 0x040024C6 RID: 9414
		private string idField;

		// Token: 0x040024C7 RID: 9415
		private string styleField;

		// Token: 0x040024C8 RID: 9416
		private ST_TrueFalse onField;

		// Token: 0x040024C9 RID: 9417
		private bool onFieldSpecified;

		// Token: 0x040024CA RID: 9418
		private ST_TrueFalse fitshapeField;

		// Token: 0x040024CB RID: 9419
		private bool fitshapeFieldSpecified;

		// Token: 0x040024CC RID: 9420
		private ST_TrueFalse fitpathField;

		// Token: 0x040024CD RID: 9421
		private bool fitpathFieldSpecified;

		// Token: 0x040024CE RID: 9422
		private ST_TrueFalse trimField;

		// Token: 0x040024CF RID: 9423
		private bool trimFieldSpecified;

		// Token: 0x040024D0 RID: 9424
		private ST_TrueFalse xscaleField;

		// Token: 0x040024D1 RID: 9425
		private bool xscaleFieldSpecified;

		// Token: 0x040024D2 RID: 9426
		private string stringField;
	}
}

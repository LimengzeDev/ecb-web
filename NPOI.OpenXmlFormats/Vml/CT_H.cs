using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005AD RID: 1453
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_H
	{
		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x0600398A RID: 14730 RVA: 0x0008B0AC File Offset: 0x000892AC
		// (set) Token: 0x0600398B RID: 14731 RVA: 0x0008B0B4 File Offset: 0x000892B4
		[XmlAttribute]
		public string position
		{
			get
			{
				return this.positionField;
			}
			set
			{
				this.positionField = value;
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x0600398C RID: 14732 RVA: 0x0008B0BD File Offset: 0x000892BD
		// (set) Token: 0x0600398D RID: 14733 RVA: 0x0008B0C5 File Offset: 0x000892C5
		[XmlAttribute]
		public string polar
		{
			get
			{
				return this.polarField;
			}
			set
			{
				this.polarField = value;
			}
		}

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x0600398E RID: 14734 RVA: 0x0008B0CE File Offset: 0x000892CE
		// (set) Token: 0x0600398F RID: 14735 RVA: 0x0008B0D6 File Offset: 0x000892D6
		[XmlAttribute]
		public string map
		{
			get
			{
				return this.mapField;
			}
			set
			{
				this.mapField = value;
			}
		}

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06003990 RID: 14736 RVA: 0x0008B0DF File Offset: 0x000892DF
		// (set) Token: 0x06003991 RID: 14737 RVA: 0x0008B0E7 File Offset: 0x000892E7
		[XmlAttribute]
		public ST_TrueFalse invx
		{
			get
			{
				return this.invxField;
			}
			set
			{
				this.invxField = value;
			}
		}

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x0008B0F0 File Offset: 0x000892F0
		// (set) Token: 0x06003993 RID: 14739 RVA: 0x0008B0F8 File Offset: 0x000892F8
		[XmlIgnore]
		public bool invxSpecified
		{
			get
			{
				return this.invxFieldSpecified;
			}
			set
			{
				this.invxFieldSpecified = value;
			}
		}

		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x06003994 RID: 14740 RVA: 0x0008B101 File Offset: 0x00089301
		// (set) Token: 0x06003995 RID: 14741 RVA: 0x0008B109 File Offset: 0x00089309
		[XmlAttribute]
		public ST_TrueFalse invy
		{
			get
			{
				return this.invyField;
			}
			set
			{
				this.invyField = value;
			}
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x06003996 RID: 14742 RVA: 0x0008B112 File Offset: 0x00089312
		// (set) Token: 0x06003997 RID: 14743 RVA: 0x0008B11A File Offset: 0x0008931A
		[XmlIgnore]
		public bool invySpecified
		{
			get
			{
				return this.invyFieldSpecified;
			}
			set
			{
				this.invyFieldSpecified = value;
			}
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x06003998 RID: 14744 RVA: 0x0008B123 File Offset: 0x00089323
		// (set) Token: 0x06003999 RID: 14745 RVA: 0x0008B12B File Offset: 0x0008932B
		[XmlAttribute]
		public ST_TrueFalseBlank @switch
		{
			get
			{
				return this.switchField;
			}
			set
			{
				this.switchField = value;
			}
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x0008B134 File Offset: 0x00089334
		// (set) Token: 0x0600399B RID: 14747 RVA: 0x0008B13C File Offset: 0x0008933C
		[XmlIgnore]
		public bool switchSpecified
		{
			get
			{
				return this.switchFieldSpecified;
			}
			set
			{
				this.switchFieldSpecified = value;
			}
		}

		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x0600399C RID: 14748 RVA: 0x0008B145 File Offset: 0x00089345
		// (set) Token: 0x0600399D RID: 14749 RVA: 0x0008B14D File Offset: 0x0008934D
		[XmlAttribute]
		public string xrange
		{
			get
			{
				return this.xrangeField;
			}
			set
			{
				this.xrangeField = value;
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x0600399E RID: 14750 RVA: 0x0008B156 File Offset: 0x00089356
		// (set) Token: 0x0600399F RID: 14751 RVA: 0x0008B15E File Offset: 0x0008935E
		[XmlAttribute]
		public string yrange
		{
			get
			{
				return this.yrangeField;
			}
			set
			{
				this.yrangeField = value;
			}
		}

		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x060039A0 RID: 14752 RVA: 0x0008B167 File Offset: 0x00089367
		// (set) Token: 0x060039A1 RID: 14753 RVA: 0x0008B16F File Offset: 0x0008936F
		[XmlAttribute]
		public string radiusrange
		{
			get
			{
				return this.radiusrangeField;
			}
			set
			{
				this.radiusrangeField = value;
			}
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x0008B178 File Offset: 0x00089378
		public static CT_H Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_H ct_H = new CT_H();
			ct_H.position = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["position"]);
			ct_H.polar = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["polar"]);
			ct_H.map = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["map"]);
			if (node.Attributes["invx"] != null)
			{
				ct_H.invx = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["invx"]);
			}
			if (node.Attributes["invy"] != null)
			{
				ct_H.invy = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["invy"]);
			}
			if (node.Attributes["switch"] != null)
			{
				ct_H.@switch = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(node.Attributes["switch"]);
			}
			ct_H.xrange = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["xrange"]);
			ct_H.yrange = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["yrange"]);
			ct_H.radiusrange = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["radiusrange"]);
			return ct_H;
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x0008B2BC File Offset: 0x000894BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "position", this.position);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "polar", this.polar);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "map", this.map);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "invx", this.invx);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "invy", this.invy);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "switch", this.@switch);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "xrange", this.xrange);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "yrange", this.yrange);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "radiusrange", this.radiusrange);
			sw.Write(">");
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x04002431 RID: 9265
		private string positionField;

		// Token: 0x04002432 RID: 9266
		private string polarField;

		// Token: 0x04002433 RID: 9267
		private string mapField;

		// Token: 0x04002434 RID: 9268
		private ST_TrueFalse invxField;

		// Token: 0x04002435 RID: 9269
		private bool invxFieldSpecified;

		// Token: 0x04002436 RID: 9270
		private ST_TrueFalse invyField;

		// Token: 0x04002437 RID: 9271
		private bool invyFieldSpecified;

		// Token: 0x04002438 RID: 9272
		private ST_TrueFalseBlank switchField;

		// Token: 0x04002439 RID: 9273
		private bool switchFieldSpecified;

		// Token: 0x0400243A RID: 9274
		private string xrangeField;

		// Token: 0x0400243B RID: 9275
		private string yrangeField;

		// Token: 0x0400243C RID: 9276
		private string radiusrangeField;
	}
}

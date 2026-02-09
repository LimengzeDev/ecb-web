using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200064A RID: 1610
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Caption
	{
		// Token: 0x060043F3 RID: 17395 RVA: 0x000A1F0C File Offset: 0x000A010C
		public static CT_Caption Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Caption ct_Caption = new CT_Caption();
			ct_Caption.name = XmlHelper.ReadString(node.Attributes["w:name"]);
			if (node.Attributes["w:pos"] != null)
			{
				ct_Caption.pos = (ST_CaptionPos)Enum.Parse(typeof(ST_CaptionPos), node.Attributes["w:pos"].Value);
			}
			if (node.Attributes["w:chapNum"] != null)
			{
				ct_Caption.chapNum = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:chapNum"].Value);
			}
			ct_Caption.heading = XmlHelper.ReadString(node.Attributes["w:heading"]);
			if (node.Attributes["w:noLabel"] != null)
			{
				ct_Caption.noLabel = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:noLabel"].Value);
			}
			if (node.Attributes["w:numFmt"] != null)
			{
				ct_Caption.numFmt = (ST_NumberFormat)Enum.Parse(typeof(ST_NumberFormat), node.Attributes["w:numFmt"].Value);
			}
			if (node.Attributes["w:sep"] != null)
			{
				ct_Caption.sep = (ST_ChapterSep)Enum.Parse(typeof(ST_ChapterSep), node.Attributes["w:sep"].Value);
			}
			return ct_Caption;
		}

		// Token: 0x060043F4 RID: 17396 RVA: 0x000A20A0 File Offset: 0x000A02A0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:pos", this.pos.ToString());
			XmlHelper.WriteAttribute(sw, "w:chapNum", this.chapNum.ToString());
			XmlHelper.WriteAttribute(sw, "w:heading", this.heading);
			XmlHelper.WriteAttribute(sw, "w:noLabel", this.noLabel.ToString());
			XmlHelper.WriteAttribute(sw, "w:numFmt", this.numFmt.ToString());
			XmlHelper.WriteAttribute(sw, "w:sep", this.sep.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019E4 RID: 6628
		// (get) Token: 0x060043F5 RID: 17397 RVA: 0x000A2183 File Offset: 0x000A0383
		// (set) Token: 0x060043F6 RID: 17398 RVA: 0x000A218B File Offset: 0x000A038B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170019E5 RID: 6629
		// (get) Token: 0x060043F7 RID: 17399 RVA: 0x000A2194 File Offset: 0x000A0394
		// (set) Token: 0x060043F8 RID: 17400 RVA: 0x000A219C File Offset: 0x000A039C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_CaptionPos pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x170019E6 RID: 6630
		// (get) Token: 0x060043F9 RID: 17401 RVA: 0x000A21A5 File Offset: 0x000A03A5
		// (set) Token: 0x060043FA RID: 17402 RVA: 0x000A21AD File Offset: 0x000A03AD
		[XmlIgnore]
		public bool posSpecified
		{
			get
			{
				return this.posFieldSpecified;
			}
			set
			{
				this.posFieldSpecified = value;
			}
		}

		// Token: 0x170019E7 RID: 6631
		// (get) Token: 0x060043FB RID: 17403 RVA: 0x000A21B6 File Offset: 0x000A03B6
		// (set) Token: 0x060043FC RID: 17404 RVA: 0x000A21BE File Offset: 0x000A03BE
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff chapNum
		{
			get
			{
				return this.chapNumField;
			}
			set
			{
				this.chapNumField = value;
			}
		}

		// Token: 0x170019E8 RID: 6632
		// (get) Token: 0x060043FD RID: 17405 RVA: 0x000A21C7 File Offset: 0x000A03C7
		// (set) Token: 0x060043FE RID: 17406 RVA: 0x000A21CF File Offset: 0x000A03CF
		[XmlIgnore]
		public bool chapNumSpecified
		{
			get
			{
				return this.chapNumFieldSpecified;
			}
			set
			{
				this.chapNumFieldSpecified = value;
			}
		}

		// Token: 0x170019E9 RID: 6633
		// (get) Token: 0x060043FF RID: 17407 RVA: 0x000A21D8 File Offset: 0x000A03D8
		// (set) Token: 0x06004400 RID: 17408 RVA: 0x000A21E0 File Offset: 0x000A03E0
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string heading
		{
			get
			{
				return this.headingField;
			}
			set
			{
				this.headingField = value;
			}
		}

		// Token: 0x170019EA RID: 6634
		// (get) Token: 0x06004401 RID: 17409 RVA: 0x000A21E9 File Offset: 0x000A03E9
		// (set) Token: 0x06004402 RID: 17410 RVA: 0x000A21F1 File Offset: 0x000A03F1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff noLabel
		{
			get
			{
				return this.noLabelField;
			}
			set
			{
				this.noLabelField = value;
			}
		}

		// Token: 0x170019EB RID: 6635
		// (get) Token: 0x06004403 RID: 17411 RVA: 0x000A21FA File Offset: 0x000A03FA
		// (set) Token: 0x06004404 RID: 17412 RVA: 0x000A2202 File Offset: 0x000A0402
		[XmlIgnore]
		public bool noLabelSpecified
		{
			get
			{
				return this.noLabelFieldSpecified;
			}
			set
			{
				this.noLabelFieldSpecified = value;
			}
		}

		// Token: 0x170019EC RID: 6636
		// (get) Token: 0x06004405 RID: 17413 RVA: 0x000A220B File Offset: 0x000A040B
		// (set) Token: 0x06004406 RID: 17414 RVA: 0x000A2213 File Offset: 0x000A0413
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_NumberFormat numFmt
		{
			get
			{
				return this.numFmtField;
			}
			set
			{
				this.numFmtField = value;
			}
		}

		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x06004407 RID: 17415 RVA: 0x000A221C File Offset: 0x000A041C
		// (set) Token: 0x06004408 RID: 17416 RVA: 0x000A2224 File Offset: 0x000A0424
		[XmlIgnore]
		public bool numFmtSpecified
		{
			get
			{
				return this.numFmtFieldSpecified;
			}
			set
			{
				this.numFmtFieldSpecified = value;
			}
		}

		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x06004409 RID: 17417 RVA: 0x000A222D File Offset: 0x000A042D
		// (set) Token: 0x0600440A RID: 17418 RVA: 0x000A2235 File Offset: 0x000A0435
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ChapterSep sep
		{
			get
			{
				return this.sepField;
			}
			set
			{
				this.sepField = value;
			}
		}

		// Token: 0x170019EF RID: 6639
		// (get) Token: 0x0600440B RID: 17419 RVA: 0x000A223E File Offset: 0x000A043E
		// (set) Token: 0x0600440C RID: 17420 RVA: 0x000A2246 File Offset: 0x000A0446
		[XmlIgnore]
		public bool sepSpecified
		{
			get
			{
				return this.sepFieldSpecified;
			}
			set
			{
				this.sepFieldSpecified = value;
			}
		}

		// Token: 0x04002B00 RID: 11008
		private string nameField;

		// Token: 0x04002B01 RID: 11009
		private ST_CaptionPos posField;

		// Token: 0x04002B02 RID: 11010
		private bool posFieldSpecified;

		// Token: 0x04002B03 RID: 11011
		private ST_OnOff chapNumField;

		// Token: 0x04002B04 RID: 11012
		private bool chapNumFieldSpecified;

		// Token: 0x04002B05 RID: 11013
		private string headingField;

		// Token: 0x04002B06 RID: 11014
		private ST_OnOff noLabelField;

		// Token: 0x04002B07 RID: 11015
		private bool noLabelFieldSpecified;

		// Token: 0x04002B08 RID: 11016
		private ST_NumberFormat numFmtField;

		// Token: 0x04002B09 RID: 11017
		private bool numFmtFieldSpecified;

		// Token: 0x04002B0A RID: 11018
		private ST_ChapterSep sepField;

		// Token: 0x04002B0B RID: 11019
		private bool sepFieldSpecified;
	}
}

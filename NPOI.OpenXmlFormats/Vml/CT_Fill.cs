using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005A4 RID: 1444
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Fill
	{
		// Token: 0x060038F6 RID: 14582 RVA: 0x00089C74 File Offset: 0x00087E74
		public static CT_Fill Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Fill ct_Fill = new CT_Fill();
			ct_Fill.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			if (node.Attributes["type"] != null)
			{
				ct_Fill.type = (ST_FillType)Enum.Parse(typeof(ST_FillType), node.Attributes["type"].Value);
			}
			if (node.Attributes["on"] != null)
			{
				ct_Fill.on = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["on"]);
			}
			ct_Fill.color = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["color"]);
			ct_Fill.opacity = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["opacity"]);
			ct_Fill.color2 = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["color2"]);
			ct_Fill.src = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["src"]);
			ct_Fill.size = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["size"]);
			ct_Fill.origin = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["origin"]);
			ct_Fill.position = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["position"]);
			if (node.Attributes["aspect"] != null)
			{
				ct_Fill.aspect = (ST_ImageAspect)Enum.Parse(typeof(ST_ImageAspect), node.Attributes["aspect"].Value);
			}
			ct_Fill.colors = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["colors"]);
			if (node.Attributes["angle"] != null)
			{
				ct_Fill.angle = NPOI.OpenXml4Net.Util.XmlHelper.ReadDecimal(node.Attributes["angle"]);
			}
			if (node.Attributes["alignshape"] != null)
			{
				ct_Fill.alignshape = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["alignshape"]);
			}
			ct_Fill.focus = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["focus"]);
			ct_Fill.focussize = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["focussize"]);
			ct_Fill.focusposition = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["focusposition"]);
			if (node.Attributes["method"] != null)
			{
				ct_Fill.method = (ST_FillMethod)Enum.Parse(typeof(ST_FillMethod), node.Attributes["method"].Value);
			}
			if (node.Attributes["recolor"] != null)
			{
				ct_Fill.recolor = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["recolor"]);
			}
			if (node.Attributes["rotate"] != null)
			{
				ct_Fill.rotate = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["rotate"]);
			}
			return ct_Fill;
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x00089F78 File Offset: 0x00088178
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "on", this.on);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "color", this.color);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "opacity", this.opacity);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "color2", this.color2);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "src", this.src);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "size", this.size);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "origin", this.origin);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "position", this.position);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "aspect", this.aspect.ToString());
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "colors", this.colors);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "angle", (double)this.angle);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "alignshape", this.alignshape);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "focus", this.focus);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "focussize", this.focussize);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "focusposition", this.focusposition);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "method", this.method.ToString());
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "recolor", this.recolor);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "rotate", this.rotate);
			sw.Write(">");
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x060038F8 RID: 14584 RVA: 0x0008A12A File Offset: 0x0008832A
		// (set) Token: 0x060038F9 RID: 14585 RVA: 0x0008A132 File Offset: 0x00088332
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

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x060038FA RID: 14586 RVA: 0x0008A13B File Offset: 0x0008833B
		// (set) Token: 0x060038FB RID: 14587 RVA: 0x0008A143 File Offset: 0x00088343
		[XmlAttribute]
		public ST_FillType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x0008A14C File Offset: 0x0008834C
		// (set) Token: 0x060038FD RID: 14589 RVA: 0x0008A154 File Offset: 0x00088354
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x060038FE RID: 14590 RVA: 0x0008A15D File Offset: 0x0008835D
		// (set) Token: 0x060038FF RID: 14591 RVA: 0x0008A165 File Offset: 0x00088365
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

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06003900 RID: 14592 RVA: 0x0008A16E File Offset: 0x0008836E
		// (set) Token: 0x06003901 RID: 14593 RVA: 0x0008A176 File Offset: 0x00088376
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

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x0008A17F File Offset: 0x0008837F
		// (set) Token: 0x06003903 RID: 14595 RVA: 0x0008A187 File Offset: 0x00088387
		[XmlAttribute]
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

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x0008A190 File Offset: 0x00088390
		// (set) Token: 0x06003905 RID: 14597 RVA: 0x0008A198 File Offset: 0x00088398
		[XmlAttribute]
		public string opacity
		{
			get
			{
				return this.opacityField;
			}
			set
			{
				this.opacityField = value;
			}
		}

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06003906 RID: 14598 RVA: 0x0008A1A1 File Offset: 0x000883A1
		// (set) Token: 0x06003907 RID: 14599 RVA: 0x0008A1A9 File Offset: 0x000883A9
		[XmlAttribute]
		public string color2
		{
			get
			{
				return this.color2Field;
			}
			set
			{
				this.color2Field = value;
			}
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x0008A1B2 File Offset: 0x000883B2
		// (set) Token: 0x06003909 RID: 14601 RVA: 0x0008A1BA File Offset: 0x000883BA
		[XmlAttribute]
		public string src
		{
			get
			{
				return this.srcField;
			}
			set
			{
				this.srcField = value;
			}
		}

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x0008A1C3 File Offset: 0x000883C3
		// (set) Token: 0x0600390B RID: 14603 RVA: 0x0008A1CB File Offset: 0x000883CB
		[XmlAttribute]
		public string size
		{
			get
			{
				return this.sizeField;
			}
			set
			{
				this.sizeField = value;
			}
		}

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x0600390C RID: 14604 RVA: 0x0008A1D4 File Offset: 0x000883D4
		// (set) Token: 0x0600390D RID: 14605 RVA: 0x0008A1DC File Offset: 0x000883DC
		[XmlAttribute]
		public string origin
		{
			get
			{
				return this.originField;
			}
			set
			{
				this.originField = value;
			}
		}

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x0600390E RID: 14606 RVA: 0x0008A1E5 File Offset: 0x000883E5
		// (set) Token: 0x0600390F RID: 14607 RVA: 0x0008A1ED File Offset: 0x000883ED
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

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x06003910 RID: 14608 RVA: 0x0008A1F6 File Offset: 0x000883F6
		// (set) Token: 0x06003911 RID: 14609 RVA: 0x0008A1FE File Offset: 0x000883FE
		[XmlAttribute]
		public ST_ImageAspect aspect
		{
			get
			{
				return this.aspectField;
			}
			set
			{
				this.aspectField = value;
			}
		}

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x0008A207 File Offset: 0x00088407
		// (set) Token: 0x06003913 RID: 14611 RVA: 0x0008A20F File Offset: 0x0008840F
		[XmlIgnore]
		public bool aspectSpecified
		{
			get
			{
				return this.aspectFieldSpecified;
			}
			set
			{
				this.aspectFieldSpecified = value;
			}
		}

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x06003914 RID: 14612 RVA: 0x0008A218 File Offset: 0x00088418
		// (set) Token: 0x06003915 RID: 14613 RVA: 0x0008A220 File Offset: 0x00088420
		[XmlAttribute]
		public string colors
		{
			get
			{
				return this.colorsField;
			}
			set
			{
				this.colorsField = value;
			}
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x06003916 RID: 14614 RVA: 0x0008A229 File Offset: 0x00088429
		// (set) Token: 0x06003917 RID: 14615 RVA: 0x0008A231 File Offset: 0x00088431
		[XmlAttribute]
		public decimal angle
		{
			get
			{
				return this.angleField;
			}
			set
			{
				this.angleField = value;
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x06003918 RID: 14616 RVA: 0x0008A23A File Offset: 0x0008843A
		// (set) Token: 0x06003919 RID: 14617 RVA: 0x0008A242 File Offset: 0x00088442
		[XmlIgnore]
		public bool angleSpecified
		{
			get
			{
				return this.angleFieldSpecified;
			}
			set
			{
				this.angleFieldSpecified = value;
			}
		}

		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x0600391A RID: 14618 RVA: 0x0008A24B File Offset: 0x0008844B
		// (set) Token: 0x0600391B RID: 14619 RVA: 0x0008A253 File Offset: 0x00088453
		[XmlAttribute]
		public ST_TrueFalse alignshape
		{
			get
			{
				return this.alignshapeField;
			}
			set
			{
				this.alignshapeField = value;
			}
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x0600391C RID: 14620 RVA: 0x0008A25C File Offset: 0x0008845C
		// (set) Token: 0x0600391D RID: 14621 RVA: 0x0008A264 File Offset: 0x00088464
		[XmlIgnore]
		public bool alignshapeSpecified
		{
			get
			{
				return this.alignshapeFieldSpecified;
			}
			set
			{
				this.alignshapeFieldSpecified = value;
			}
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x0600391E RID: 14622 RVA: 0x0008A26D File Offset: 0x0008846D
		// (set) Token: 0x0600391F RID: 14623 RVA: 0x0008A275 File Offset: 0x00088475
		[XmlAttribute]
		public string focus
		{
			get
			{
				return this.focusField;
			}
			set
			{
				this.focusField = value;
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x06003920 RID: 14624 RVA: 0x0008A27E File Offset: 0x0008847E
		// (set) Token: 0x06003921 RID: 14625 RVA: 0x0008A286 File Offset: 0x00088486
		[XmlAttribute]
		public string focussize
		{
			get
			{
				return this.focussizeField;
			}
			set
			{
				this.focussizeField = value;
			}
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x0008A28F File Offset: 0x0008848F
		// (set) Token: 0x06003923 RID: 14627 RVA: 0x0008A297 File Offset: 0x00088497
		[XmlAttribute]
		public string focusposition
		{
			get
			{
				return this.focuspositionField;
			}
			set
			{
				this.focuspositionField = value;
			}
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x06003924 RID: 14628 RVA: 0x0008A2A0 File Offset: 0x000884A0
		// (set) Token: 0x06003925 RID: 14629 RVA: 0x0008A2A8 File Offset: 0x000884A8
		[XmlAttribute]
		public ST_FillMethod method
		{
			get
			{
				return this.methodField;
			}
			set
			{
				this.methodField = value;
			}
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06003926 RID: 14630 RVA: 0x0008A2B1 File Offset: 0x000884B1
		// (set) Token: 0x06003927 RID: 14631 RVA: 0x0008A2B9 File Offset: 0x000884B9
		[XmlIgnore]
		public bool methodSpecified
		{
			get
			{
				return this.methodFieldSpecified;
			}
			set
			{
				this.methodFieldSpecified = value;
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06003928 RID: 14632 RVA: 0x0008A2C2 File Offset: 0x000884C2
		// (set) Token: 0x06003929 RID: 14633 RVA: 0x0008A2CA File Offset: 0x000884CA
		[XmlAttribute]
		public ST_TrueFalse recolor
		{
			get
			{
				return this.recolorField;
			}
			set
			{
				this.recolorField = value;
			}
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x0600392A RID: 14634 RVA: 0x0008A2D3 File Offset: 0x000884D3
		// (set) Token: 0x0600392B RID: 14635 RVA: 0x0008A2DB File Offset: 0x000884DB
		[XmlIgnore]
		public bool recolorSpecified
		{
			get
			{
				return this.recolorFieldSpecified;
			}
			set
			{
				this.recolorFieldSpecified = value;
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x0600392C RID: 14636 RVA: 0x0008A2E4 File Offset: 0x000884E4
		// (set) Token: 0x0600392D RID: 14637 RVA: 0x0008A2EC File Offset: 0x000884EC
		[XmlAttribute]
		public ST_TrueFalse rotate
		{
			get
			{
				return this.rotateField;
			}
			set
			{
				this.rotateField = value;
			}
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x0600392E RID: 14638 RVA: 0x0008A2F5 File Offset: 0x000884F5
		// (set) Token: 0x0600392F RID: 14639 RVA: 0x0008A2FD File Offset: 0x000884FD
		[XmlIgnore]
		public bool rotateSpecified
		{
			get
			{
				return this.rotateFieldSpecified;
			}
			set
			{
				this.rotateFieldSpecified = value;
			}
		}

		// Token: 0x040023DF RID: 9183
		private string idField;

		// Token: 0x040023E0 RID: 9184
		private ST_FillType typeField;

		// Token: 0x040023E1 RID: 9185
		private bool typeFieldSpecified;

		// Token: 0x040023E2 RID: 9186
		private ST_TrueFalse onField;

		// Token: 0x040023E3 RID: 9187
		private bool onFieldSpecified;

		// Token: 0x040023E4 RID: 9188
		private string colorField;

		// Token: 0x040023E5 RID: 9189
		private string opacityField;

		// Token: 0x040023E6 RID: 9190
		private string color2Field;

		// Token: 0x040023E7 RID: 9191
		private string srcField;

		// Token: 0x040023E8 RID: 9192
		private string sizeField;

		// Token: 0x040023E9 RID: 9193
		private string originField;

		// Token: 0x040023EA RID: 9194
		private string positionField;

		// Token: 0x040023EB RID: 9195
		private ST_ImageAspect aspectField;

		// Token: 0x040023EC RID: 9196
		private bool aspectFieldSpecified;

		// Token: 0x040023ED RID: 9197
		private string colorsField;

		// Token: 0x040023EE RID: 9198
		private decimal angleField;

		// Token: 0x040023EF RID: 9199
		private bool angleFieldSpecified;

		// Token: 0x040023F0 RID: 9200
		private ST_TrueFalse alignshapeField;

		// Token: 0x040023F1 RID: 9201
		private bool alignshapeFieldSpecified;

		// Token: 0x040023F2 RID: 9202
		private string focusField;

		// Token: 0x040023F3 RID: 9203
		private string focussizeField;

		// Token: 0x040023F4 RID: 9204
		private string focuspositionField;

		// Token: 0x040023F5 RID: 9205
		private ST_FillMethod methodField;

		// Token: 0x040023F6 RID: 9206
		private bool methodFieldSpecified;

		// Token: 0x040023F7 RID: 9207
		private ST_TrueFalse recolorField;

		// Token: 0x040023F8 RID: 9208
		private bool recolorFieldSpecified;

		// Token: 0x040023F9 RID: 9209
		private ST_TrueFalse rotateField;

		// Token: 0x040023FA RID: 9210
		private bool rotateFieldSpecified;
	}
}

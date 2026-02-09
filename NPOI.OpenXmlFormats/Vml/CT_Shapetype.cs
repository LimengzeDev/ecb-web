using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;
using NPOI.OpenXmlFormats.Vml.Office;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005BC RID: 1468
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot("shapetype", Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[Serializable]
	public class CT_Shapetype
	{
		// Token: 0x06003A9F RID: 15007 RVA: 0x0008D0C8 File Offset: 0x0008B2C8
		public static CT_Shapetype Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shapetype ct_Shapetype = new CT_Shapetype();
			if (node.Attributes["stroked"] != null)
			{
				ct_Shapetype.stroked = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["stroked"]);
			}
			if (node.Attributes["filled"] != null)
			{
				ct_Shapetype.filled = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["filled"]);
			}
			if (node.Attributes["o:preferrelative"] != null)
			{
				ct_Shapetype.preferrelative = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["o:preferrelative"]);
			}
			ct_Shapetype.coordsize = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["coordsize"]);
			if (node.Attributes["o:spt"] != null)
			{
				ct_Shapetype.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["o:spt"]);
			}
			ct_Shapetype.adj = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["adj"]);
			ct_Shapetype.path2 = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["path"]);
			ct_Shapetype.formulas = new List<CT_Formulas>();
			ct_Shapetype.handles = new List<CT_Handles>();
			ct_Shapetype.fill = new List<CT_Fill>();
			ct_Shapetype.shadow = new List<CT_Shadow>();
			ct_Shapetype.textbox = new List<CT_Textbox>();
			ct_Shapetype.textpath = new List<CT_TextPath>();
			ct_Shapetype.imagedata = new List<CT_ImageData>();
			ct_Shapetype.wrap = new List<CT_Wrap>();
			ct_Shapetype.anchorlock = new List<CT_AnchorLock>();
			ct_Shapetype.bordertop = new List<CT_Border>();
			ct_Shapetype.borderbottom = new List<CT_Border>();
			ct_Shapetype.borderleft = new List<CT_Border>();
			ct_Shapetype.borderright = new List<CT_Border>();
			ct_Shapetype.Clientdata = new List<CT_ClientData>();
			ct_Shapetype.textdata = new List<CT_Rel>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "stroke")
				{
					ct_Shapetype.stroke = CT_Stroke.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "path")
				{
					ct_Shapetype.path = CT_Path.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lock")
				{
					ct_Shapetype.@lock = CT_Lock.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formulas")
				{
					ct_Shapetype.formulas.Add(CT_Formulas.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "handles")
				{
					ct_Shapetype.handles.Add(CT_Handles.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "fill")
				{
					ct_Shapetype.fill.Add(CT_Fill.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_Shapetype.shadow.Add(CT_Shadow.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "textbox")
				{
					ct_Shapetype.textbox.Add(CT_Textbox.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "textpath")
				{
					ct_Shapetype.textpath.Add(CT_TextPath.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "imagedata")
				{
					ct_Shapetype.imagedata.Add(CT_ImageData.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "wrap")
				{
					ct_Shapetype.wrap.Add(CT_Wrap.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "anchorlock")
				{
					ct_Shapetype.anchorlock.Add(new CT_AnchorLock());
				}
				else if (xmlNode.LocalName == "bordertop")
				{
					ct_Shapetype.bordertop.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "borderbottom")
				{
					ct_Shapetype.borderbottom.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "borderleft")
				{
					ct_Shapetype.borderleft.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "borderright")
				{
					ct_Shapetype.borderright.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "ClientData")
				{
					ct_Shapetype.Clientdata.Add(CT_ClientData.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "textdata")
				{
					ct_Shapetype.textdata.Add(CT_Rel.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Shapetype;
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x0008D5A8 File Offset: 0x0008B7A8
		public void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "stroked", this.stroked, true);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "filled", this.filled, true);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "o:preferrelative", this.preferrelative);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "coordsize", this.coordsize);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:spt", (double)this.spt);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "adj", this.adj);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "path", this.path2);
			sw.Write(">");
			if (this.stroke != null)
			{
				this.stroke.Write(sw, "stroke");
			}
			if (this.formulas != null)
			{
				foreach (CT_Formulas ct_Formulas in this.formulas)
				{
					ct_Formulas.Write(sw, "formulas");
				}
			}
			if (this.handles != null)
			{
				foreach (CT_Handles ct_Handles in this.handles)
				{
					ct_Handles.Write(sw, "handles");
				}
			}
			if (this.fill != null)
			{
				foreach (CT_Fill ct_Fill in this.fill)
				{
					ct_Fill.Write(sw, "fill");
				}
			}
			if (this.shadow != null)
			{
				foreach (CT_Shadow ct_Shadow in this.shadow)
				{
					ct_Shadow.Write(sw, "shadow");
				}
			}
			if (this.path != null)
			{
				this.path.Write(sw, "path");
			}
			if (this.@lock != null)
			{
				this.@lock.Write(sw, "lock");
			}
			if (this.textbox != null)
			{
				foreach (CT_Textbox ct_Textbox in this.textbox)
				{
					ct_Textbox.Write(sw, "textbox");
				}
			}
			if (this.textpath != null)
			{
				foreach (CT_TextPath ct_TextPath in this.textpath)
				{
					ct_TextPath.Write(sw, "textpath");
				}
			}
			if (this.imagedata != null)
			{
				foreach (CT_ImageData ct_ImageData in this.imagedata)
				{
					ct_ImageData.Write(sw, "imagedata");
				}
			}
			if (this.wrap != null)
			{
				foreach (CT_Wrap ct_Wrap in this.wrap)
				{
					ct_Wrap.Write(sw, "wrap");
				}
			}
			if (this.anchorlock != null)
			{
				foreach (CT_AnchorLock ct_AnchorLock in this.anchorlock)
				{
					sw.Write("<anchorlock/>");
				}
			}
			if (this.bordertop != null)
			{
				foreach (CT_Border ct_Border in this.bordertop)
				{
					ct_Border.Write(sw, "bordertop");
				}
			}
			if (this.borderbottom != null)
			{
				foreach (CT_Border ct_Border2 in this.borderbottom)
				{
					ct_Border2.Write(sw, "borderbottom");
				}
			}
			if (this.borderleft != null)
			{
				foreach (CT_Border ct_Border3 in this.borderleft)
				{
					ct_Border3.Write(sw, "borderleft");
				}
			}
			if (this.borderright != null)
			{
				foreach (CT_Border ct_Border4 in this.borderright)
				{
					ct_Border4.Write(sw, "borderright");
				}
			}
			if (this.Clientdata != null)
			{
				foreach (CT_ClientData ct_ClientData in this.Clientdata)
				{
					ct_ClientData.Write(sw, "ClientData");
				}
			}
			if (this.textdata != null)
			{
				foreach (CT_Rel ct_Rel in this.textdata)
				{
					ct_Rel.Write(sw, "textdata");
				}
			}
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06003AA1 RID: 15009 RVA: 0x0008DB80 File Offset: 0x0008BD80
		// (set) Token: 0x06003AA2 RID: 15010 RVA: 0x0008DB88 File Offset: 0x0008BD88
		[XmlAttribute]
		public ST_TrueFalse stroked
		{
			get
			{
				return this.strokedField;
			}
			set
			{
				this.strokedField = value;
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06003AA3 RID: 15011 RVA: 0x0008DB91 File Offset: 0x0008BD91
		// (set) Token: 0x06003AA4 RID: 15012 RVA: 0x0008DB99 File Offset: 0x0008BD99
		[XmlAttribute]
		public ST_TrueFalse filled
		{
			get
			{
				return this.filledField;
			}
			set
			{
				this.filledField = value;
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06003AA5 RID: 15013 RVA: 0x0008DBA2 File Offset: 0x0008BDA2
		// (set) Token: 0x06003AA6 RID: 15014 RVA: 0x0008DBAA File Offset: 0x0008BDAA
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public ST_TrueFalse preferrelative
		{
			get
			{
				return this.preferrelativeField;
			}
			set
			{
				this.preferrelativeField = value;
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x0008DBB3 File Offset: 0x0008BDB3
		// (set) Token: 0x06003AA8 RID: 15016 RVA: 0x0008DBBB File Offset: 0x0008BDBB
		[XmlAttribute]
		public string coordsize
		{
			get
			{
				return this.coordsizeField;
			}
			set
			{
				this.coordsizeField = value;
			}
		}

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06003AA9 RID: 15017 RVA: 0x0008DBC4 File Offset: 0x0008BDC4
		// (set) Token: 0x06003AAA RID: 15018 RVA: 0x0008DBCC File Offset: 0x0008BDCC
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public float spt
		{
			get
			{
				return this.sptField;
			}
			set
			{
				this.sptField = value;
			}
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x0008DBD5 File Offset: 0x0008BDD5
		// (set) Token: 0x06003AAC RID: 15020 RVA: 0x0008DBDD File Offset: 0x0008BDDD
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

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06003AAD RID: 15021 RVA: 0x0008DBE6 File Offset: 0x0008BDE6
		// (set) Token: 0x06003AAE RID: 15022 RVA: 0x0008DBEE File Offset: 0x0008BDEE
		[XmlElement("stroke")]
		public CT_Stroke stroke
		{
			get
			{
				return this.strokeField;
			}
			set
			{
				this.strokeField = value;
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06003AAF RID: 15023 RVA: 0x0008DBF7 File Offset: 0x0008BDF7
		// (set) Token: 0x06003AB0 RID: 15024 RVA: 0x0008DBFF File Offset: 0x0008BDFF
		[XmlElement("formulas")]
		public List<CT_Formulas> formulas
		{
			get
			{
				return this.formulasField;
			}
			set
			{
				this.formulasField = value;
			}
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06003AB1 RID: 15025 RVA: 0x0008DC08 File Offset: 0x0008BE08
		// (set) Token: 0x06003AB2 RID: 15026 RVA: 0x0008DC10 File Offset: 0x0008BE10
		[XmlElement("handles")]
		public List<CT_Handles> handles
		{
			get
			{
				return this.handlesField;
			}
			set
			{
				this.handlesField = value;
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06003AB3 RID: 15027 RVA: 0x0008DC19 File Offset: 0x0008BE19
		// (set) Token: 0x06003AB4 RID: 15028 RVA: 0x0008DC21 File Offset: 0x0008BE21
		[XmlElement("fill")]
		public List<CT_Fill> fill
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

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06003AB5 RID: 15029 RVA: 0x0008DC2A File Offset: 0x0008BE2A
		// (set) Token: 0x06003AB6 RID: 15030 RVA: 0x0008DC32 File Offset: 0x0008BE32
		[XmlElement("shadow")]
		public List<CT_Shadow> shadow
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

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06003AB7 RID: 15031 RVA: 0x0008DC3B File Offset: 0x0008BE3B
		// (set) Token: 0x06003AB8 RID: 15032 RVA: 0x0008DC43 File Offset: 0x0008BE43
		[XmlElement("textbox")]
		public List<CT_Textbox> textbox
		{
			get
			{
				return this.textboxField;
			}
			set
			{
				this.textboxField = value;
			}
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06003AB9 RID: 15033 RVA: 0x0008DC4C File Offset: 0x0008BE4C
		// (set) Token: 0x06003ABA RID: 15034 RVA: 0x0008DC54 File Offset: 0x0008BE54
		[XmlElement("textpath")]
		public List<CT_TextPath> textpath
		{
			get
			{
				return this.textpathField;
			}
			set
			{
				this.textpathField = value;
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06003ABB RID: 15035 RVA: 0x0008DC5D File Offset: 0x0008BE5D
		// (set) Token: 0x06003ABC RID: 15036 RVA: 0x0008DC65 File Offset: 0x0008BE65
		[XmlElement("imagedata")]
		public List<CT_ImageData> imagedata
		{
			get
			{
				return this.imagedataField;
			}
			set
			{
				this.imagedataField = value;
			}
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06003ABD RID: 15037 RVA: 0x0008DC6E File Offset: 0x0008BE6E
		// (set) Token: 0x06003ABE RID: 15038 RVA: 0x0008DC76 File Offset: 0x0008BE76
		[XmlElement("wrap", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Wrap> wrap
		{
			get
			{
				return this.wrapField;
			}
			set
			{
				this.wrapField = value;
			}
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06003ABF RID: 15039 RVA: 0x0008DC7F File Offset: 0x0008BE7F
		// (set) Token: 0x06003AC0 RID: 15040 RVA: 0x0008DC87 File Offset: 0x0008BE87
		[XmlElement("anchorlock", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_AnchorLock> anchorlock
		{
			get
			{
				return this.anchorlockField;
			}
			set
			{
				this.anchorlockField = value;
			}
		}

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06003AC1 RID: 15041 RVA: 0x0008DC90 File Offset: 0x0008BE90
		// (set) Token: 0x06003AC2 RID: 15042 RVA: 0x0008DC98 File Offset: 0x0008BE98
		[XmlElement("path")]
		public CT_Path path
		{
			get
			{
				return this.pathField;
			}
			set
			{
				this.pathField = value;
			}
		}

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06003AC3 RID: 15043 RVA: 0x0008DCA1 File Offset: 0x0008BEA1
		// (set) Token: 0x06003AC4 RID: 15044 RVA: 0x0008DCA9 File Offset: 0x0008BEA9
		[XmlElement("lock", Namespace = "urn:schemas-microsoft-com:office:office")]
		public CT_Lock @lock
		{
			get
			{
				return this.lockField;
			}
			set
			{
				this.lockField = value;
			}
		}

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x06003AC5 RID: 15045 RVA: 0x0008DCB2 File Offset: 0x0008BEB2
		// (set) Token: 0x06003AC6 RID: 15046 RVA: 0x0008DCBA File Offset: 0x0008BEBA
		[XmlElement("bordertop", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> bordertop
		{
			get
			{
				return this.bordertopField;
			}
			set
			{
				this.bordertopField = value;
			}
		}

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x06003AC7 RID: 15047 RVA: 0x0008DCC3 File Offset: 0x0008BEC3
		// (set) Token: 0x06003AC8 RID: 15048 RVA: 0x0008DCCB File Offset: 0x0008BECB
		[XmlElement("borderbottom", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> borderbottom
		{
			get
			{
				return this.borderbottomField;
			}
			set
			{
				this.borderbottomField = value;
			}
		}

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06003AC9 RID: 15049 RVA: 0x0008DCD4 File Offset: 0x0008BED4
		// (set) Token: 0x06003ACA RID: 15050 RVA: 0x0008DCDC File Offset: 0x0008BEDC
		[XmlElement("borderleft", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> borderleft
		{
			get
			{
				return this.borderleftField;
			}
			set
			{
				this.borderleftField = value;
			}
		}

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06003ACB RID: 15051 RVA: 0x0008DCE5 File Offset: 0x0008BEE5
		// (set) Token: 0x06003ACC RID: 15052 RVA: 0x0008DCED File Offset: 0x0008BEED
		[XmlElement("borderright", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> borderright
		{
			get
			{
				return this.borderrightField;
			}
			set
			{
				this.borderrightField = value;
			}
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06003ACD RID: 15053 RVA: 0x0008DCF6 File Offset: 0x0008BEF6
		// (set) Token: 0x06003ACE RID: 15054 RVA: 0x0008DCFE File Offset: 0x0008BEFE
		[XmlElement("clientdata", Namespace = "urn:schemas-microsoft-com:office:excel")]
		public List<CT_ClientData> Clientdata
		{
			get
			{
				return this.clientDataField;
			}
			set
			{
				this.clientDataField = value;
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06003ACF RID: 15055 RVA: 0x0008DD07 File Offset: 0x0008BF07
		// (set) Token: 0x06003AD0 RID: 15056 RVA: 0x0008DD0F File Offset: 0x0008BF0F
		[XmlElement("textdata", Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		public List<CT_Rel> textdata
		{
			get
			{
				return this.textdataField;
			}
			set
			{
				this.textdataField = value;
			}
		}

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06003AD1 RID: 15057 RVA: 0x0008DD18 File Offset: 0x0008BF18
		// (set) Token: 0x06003AD2 RID: 15058 RVA: 0x0008DD20 File Offset: 0x0008BF20
		[XmlAttribute]
		public string adj
		{
			get
			{
				return this.adjField;
			}
			set
			{
				this.adjField = value;
			}
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06003AD3 RID: 15059 RVA: 0x0008DD29 File Offset: 0x0008BF29
		// (set) Token: 0x06003AD4 RID: 15060 RVA: 0x0008DD31 File Offset: 0x0008BF31
		[XmlAttribute("path")]
		public string path2
		{
			get
			{
				return this.path1Field;
			}
			set
			{
				this.path1Field = value;
			}
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x0008DD3A File Offset: 0x0008BF3A
		public CT_Stroke AddNewStroke()
		{
			this.strokeField = new CT_Stroke();
			return this.strokeField;
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x0008DD4D File Offset: 0x0008BF4D
		public CT_Path AddNewPath()
		{
			this.pathField = new CT_Path();
			return this.pathField;
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x0008DD60 File Offset: 0x0008BF60
		public CT_Formulas AddNewFormulas()
		{
			if (this.formulasField == null)
			{
				this.formulasField = new List<CT_Formulas>();
			}
			CT_Formulas ct_Formulas = new CT_Formulas();
			this.formulasField.Add(ct_Formulas);
			return ct_Formulas;
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x0008DD94 File Offset: 0x0008BF94
		public CT_TextPath AddNewTextpath()
		{
			if (this.textpathField == null)
			{
				this.textpathField = new List<CT_TextPath>();
			}
			CT_TextPath ct_TextPath = new CT_TextPath();
			this.textpathField.Add(ct_TextPath);
			return ct_TextPath;
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x0008DDC8 File Offset: 0x0008BFC8
		public CT_Handles AddNewHandles()
		{
			if (this.handlesField == null)
			{
				this.handlesField = new List<CT_Handles>();
			}
			CT_Handles ct_Handles = new CT_Handles();
			this.handlesField.Add(ct_Handles);
			return ct_Handles;
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x0008DDFC File Offset: 0x0008BFFC
		public CT_Lock AddNewLock()
		{
			return new CT_Lock();
		}

		// Token: 0x040024E6 RID: 9446
		private CT_Path pathField;

		// Token: 0x040024E7 RID: 9447
		private List<CT_Formulas> formulasField = new List<CT_Formulas>();

		// Token: 0x040024E8 RID: 9448
		private List<CT_Handles> handlesField = new List<CT_Handles>();

		// Token: 0x040024E9 RID: 9449
		private List<CT_Fill> fillField = new List<CT_Fill>();

		// Token: 0x040024EA RID: 9450
		private CT_Stroke strokeField;

		// Token: 0x040024EB RID: 9451
		private List<CT_Shadow> shadowField;

		// Token: 0x040024EC RID: 9452
		private List<CT_Textbox> textboxField;

		// Token: 0x040024ED RID: 9453
		private List<CT_TextPath> textpathField = new List<CT_TextPath>();

		// Token: 0x040024EE RID: 9454
		private List<CT_ImageData> imagedataField;

		// Token: 0x040024EF RID: 9455
		private List<CT_Wrap> wrapField;

		// Token: 0x040024F0 RID: 9456
		private List<CT_AnchorLock> anchorlockField;

		// Token: 0x040024F1 RID: 9457
		private CT_Lock lockField;

		// Token: 0x040024F2 RID: 9458
		private List<CT_Border> bordertopField;

		// Token: 0x040024F3 RID: 9459
		private List<CT_Border> borderbottomField;

		// Token: 0x040024F4 RID: 9460
		private List<CT_Border> borderleftField;

		// Token: 0x040024F5 RID: 9461
		private List<CT_Border> borderrightField;

		// Token: 0x040024F6 RID: 9462
		private List<CT_ClientData> clientDataField;

		// Token: 0x040024F7 RID: 9463
		private List<CT_Rel> textdataField;

		// Token: 0x040024F8 RID: 9464
		private string adjField;

		// Token: 0x040024F9 RID: 9465
		private string idField;

		// Token: 0x040024FA RID: 9466
		private ST_TrueFalse filledField;

		// Token: 0x040024FB RID: 9467
		private ST_TrueFalse strokedField;

		// Token: 0x040024FC RID: 9468
		private ST_TrueFalse preferrelativeField;

		// Token: 0x040024FD RID: 9469
		private float sptField;

		// Token: 0x040024FE RID: 9470
		private string coordsizeField;

		// Token: 0x040024FF RID: 9471
		private string path1Field;
	}
}

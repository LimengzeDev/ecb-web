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
	// Token: 0x020005A9 RID: 1449
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot("shape", Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[Serializable]
	public class CT_Shape
	{
		// Token: 0x06003931 RID: 14641 RVA: 0x0008A310 File Offset: 0x00088510
		public static CT_Shape Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shape ct_Shape = new CT_Shape();
			ct_Shape.wrapcoords = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["wrapcoords"]);
			if (node.Attributes["stroked"] != null)
			{
				ct_Shape.stroked = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["stroked"]);
			}
			ct_Shape.spid = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["o:spid"]);
			ct_Shape.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			ct_Shape.fillcolor = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["fillcolor"]);
			if (node.Attributes["o:insetmode"] != null)
			{
				ct_Shape.insetmode = (ST_InsetMode)Enum.Parse(typeof(ST_InsetMode), node.Attributes["o:insetmode"].Value);
			}
			ct_Shape.type = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["type"]);
			ct_Shape.adj = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["adj"]);
			ct_Shape.equationxml = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["equationxml"]);
			ct_Shape.style = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["style"]);
			ct_Shape.ClientData = new List<CT_ClientData>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "textdata")
				{
					ct_Shape.textdata = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "anchorlock")
				{
					ct_Shape.anchorlock = new CT_AnchorLock();
				}
				else if (xmlNode.LocalName == "borderright")
				{
					ct_Shape.borderright = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "borderleft")
				{
					ct_Shape.borderleft = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "borderbottom")
				{
					ct_Shape.borderbottom = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bordertop")
				{
					ct_Shape.bordertop = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "iscomment")
				{
					ct_Shape.iscomment = new CT_Empty();
				}
				else if (xmlNode.LocalName == "stroke")
				{
					ct_Shape.stroke = CT_Stroke.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wrap")
				{
					ct_Shape.wrap = CT_Wrap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textbox")
				{
					ct_Shape.textbox = CT_Textbox.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fill")
				{
					ct_Shape.fill = CT_Fill.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formulas")
				{
					ct_Shape.formulas = CT_Formulas.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "handles")
				{
					ct_Shape.handles = CT_Handles.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "imagedata")
				{
					ct_Shape.imagedata = CT_ImageData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lock")
				{
					ct_Shape.@lock = CT_Lock.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_Shape.shadow = CT_Shadow.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "path")
				{
					ct_Shape.path = CT_Path.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textpath")
				{
					ct_Shape.textpath = CT_TextPath.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ClientData")
				{
					ct_Shape.ClientData.Add(CT_ClientData.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Shape;
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x0008A770 File Offset: 0x00088970
		public void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "wrapcoords", this.wrapcoords);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "stroked", this.stroked);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:spid", this.spid);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "fillcolor", this.fillcolor);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:insetmode", this.insetmode.ToString());
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "type", this.type);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "adj", this.adj);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "equationxml", this.equationxml);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "style", this.style);
			sw.Write(">");
			if (this.iscomment != null)
			{
				sw.Write("<iscomment/>");
			}
			if (this.stroke != null)
			{
				this.stroke.Write(sw, "stroke");
			}
			if (this.wrap != null)
			{
				this.wrap.Write(sw, "wrap");
			}
			if (this.fill != null)
			{
				this.fill.Write(sw, "fill");
			}
			if (this.formulas != null)
			{
				this.formulas.Write(sw, "formulas");
			}
			if (this.handles != null)
			{
				this.handles.Write(sw, "handles");
			}
			if (this.imagedata != null)
			{
				this.imagedata.Write(sw, "imagedata");
			}
			if (this.@lock != null)
			{
				this.@lock.Write(sw, "lock");
			}
			if (this.shadow != null)
			{
				this.shadow.Write(sw, "shadow");
			}
			if (this.path != null)
			{
				this.path.Write(sw, "path");
			}
			if (this.textpath != null)
			{
				this.textpath.Write(sw, "textpath");
			}
			if (this.textbox != null)
			{
				this.textbox.Write(sw, "textbox");
			}
			if (this.textdata != null)
			{
				this.textdata.Write(sw, "textdata");
			}
			if (this.anchorlock != null)
			{
				sw.Write("<w:anchorlock/>");
			}
			if (this.borderright != null)
			{
				this.borderright.Write(sw, "borderright");
			}
			if (this.borderleft != null)
			{
				this.borderleft.Write(sw, "borderleft");
			}
			if (this.borderbottom != null)
			{
				this.borderbottom.Write(sw, "borderbottom");
			}
			if (this.bordertop != null)
			{
				this.bordertop.Write(sw, "bordertop");
			}
			if (this.ClientData != null)
			{
				foreach (CT_ClientData ct_ClientData in this.ClientData)
				{
					ct_ClientData.Write(sw, "ClientData");
				}
			}
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06003933 RID: 14643 RVA: 0x0008AA68 File Offset: 0x00088C68
		// (set) Token: 0x06003934 RID: 14644 RVA: 0x0008AA70 File Offset: 0x00088C70
		[XmlAttribute]
		public string wrapcoords
		{
			get
			{
				return this.wrapcoordsField;
			}
			set
			{
				this.wrapcoordsField = value;
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06003935 RID: 14645 RVA: 0x0008AA79 File Offset: 0x00088C79
		// (set) Token: 0x06003936 RID: 14646 RVA: 0x0008AA81 File Offset: 0x00088C81
		[XmlAttribute]
		[DefaultValue(ST_TrueFalse.t)]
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

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x06003937 RID: 14647 RVA: 0x0008AA8A File Offset: 0x00088C8A
		// (set) Token: 0x06003938 RID: 14648 RVA: 0x0008AA92 File Offset: 0x00088C92
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public string spid
		{
			get
			{
				return this.spidField;
			}
			set
			{
				this.spidField = value;
			}
		}

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x06003939 RID: 14649 RVA: 0x0008AA9B File Offset: 0x00088C9B
		// (set) Token: 0x0600393A RID: 14650 RVA: 0x0008AAA3 File Offset: 0x00088CA3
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

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x0600393B RID: 14651 RVA: 0x0008AAAC File Offset: 0x00088CAC
		// (set) Token: 0x0600393C RID: 14652 RVA: 0x0008AAB4 File Offset: 0x00088CB4
		[XmlAttribute]
		public string fillcolor
		{
			get
			{
				return this.fillcolorField;
			}
			set
			{
				this.fillcolorField = value;
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x0008AABD File Offset: 0x00088CBD
		// (set) Token: 0x0600393E RID: 14654 RVA: 0x0008AAC5 File Offset: 0x00088CC5
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		[DefaultValue(ST_InsetMode.auto)]
		public ST_InsetMode insetmode
		{
			get
			{
				return this.insetmodeField;
			}
			set
			{
				this.insetmodeField = value;
			}
		}

		// Token: 0x0600393F RID: 14655 RVA: 0x0008AACE File Offset: 0x00088CCE
		public CT_Textbox AddNewTextbox()
		{
			this.textboxField = new CT_Textbox();
			return this.textboxField;
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x06003940 RID: 14656 RVA: 0x0008AAE1 File Offset: 0x00088CE1
		// (set) Token: 0x06003941 RID: 14657 RVA: 0x0008AAE9 File Offset: 0x00088CE9
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		public CT_Rel textdata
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

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x06003942 RID: 14658 RVA: 0x0008AAF2 File Offset: 0x00088CF2
		// (set) Token: 0x06003943 RID: 14659 RVA: 0x0008AAFA File Offset: 0x00088CFA
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:word")]
		public CT_AnchorLock anchorlock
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

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06003944 RID: 14660 RVA: 0x0008AB03 File Offset: 0x00088D03
		// (set) Token: 0x06003945 RID: 14661 RVA: 0x0008AB0B File Offset: 0x00088D0B
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:word")]
		public CT_Border borderright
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

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x06003946 RID: 14662 RVA: 0x0008AB14 File Offset: 0x00088D14
		// (set) Token: 0x06003947 RID: 14663 RVA: 0x0008AB1C File Offset: 0x00088D1C
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:word")]
		public CT_Border borderleft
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

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x06003948 RID: 14664 RVA: 0x0008AB25 File Offset: 0x00088D25
		// (set) Token: 0x06003949 RID: 14665 RVA: 0x0008AB2D File Offset: 0x00088D2D
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:word")]
		public CT_Border borderbottom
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

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x0600394A RID: 14666 RVA: 0x0008AB36 File Offset: 0x00088D36
		// (set) Token: 0x0600394B RID: 14667 RVA: 0x0008AB3E File Offset: 0x00088D3E
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:word")]
		public CT_Border bordertop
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

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x0600394C RID: 14668 RVA: 0x0008AB47 File Offset: 0x00088D47
		// (set) Token: 0x0600394D RID: 14669 RVA: 0x0008AB4F File Offset: 0x00088D4F
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		public CT_Empty iscomment
		{
			get
			{
				return this.iscommentField;
			}
			set
			{
				this.iscommentField = value;
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x0600394E RID: 14670 RVA: 0x0008AB58 File Offset: 0x00088D58
		// (set) Token: 0x0600394F RID: 14671 RVA: 0x0008AB60 File Offset: 0x00088D60
		[XmlElement]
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

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x0008AB69 File Offset: 0x00088D69
		// (set) Token: 0x06003951 RID: 14673 RVA: 0x0008AB71 File Offset: 0x00088D71
		[XmlElement(Namespace = "urn:schemas-microsoft-com:office:word")]
		public CT_Wrap wrap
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

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x06003952 RID: 14674 RVA: 0x0008AB7A File Offset: 0x00088D7A
		// (set) Token: 0x06003953 RID: 14675 RVA: 0x0008AB82 File Offset: 0x00088D82
		[XmlElement]
		public CT_Textbox textbox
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

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x06003954 RID: 14676 RVA: 0x0008AB8B File Offset: 0x00088D8B
		// (set) Token: 0x06003955 RID: 14677 RVA: 0x0008AB93 File Offset: 0x00088D93
		[XmlElement]
		public CT_Fill fill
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

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06003956 RID: 14678 RVA: 0x0008AB9C File Offset: 0x00088D9C
		// (set) Token: 0x06003957 RID: 14679 RVA: 0x0008ABA4 File Offset: 0x00088DA4
		[XmlElement]
		public CT_Formulas formulas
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

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x06003958 RID: 14680 RVA: 0x0008ABAD File Offset: 0x00088DAD
		// (set) Token: 0x06003959 RID: 14681 RVA: 0x0008ABB5 File Offset: 0x00088DB5
		[XmlElement]
		public CT_Handles handles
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

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x0600395A RID: 14682 RVA: 0x0008ABBE File Offset: 0x00088DBE
		// (set) Token: 0x0600395B RID: 14683 RVA: 0x0008ABC6 File Offset: 0x00088DC6
		[XmlElement]
		public CT_ImageData imagedata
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

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x0600395C RID: 14684 RVA: 0x0008ABCF File Offset: 0x00088DCF
		// (set) Token: 0x0600395D RID: 14685 RVA: 0x0008ABD7 File Offset: 0x00088DD7
		[XmlElement(ElementName = "lock", Namespace = "urn:schemas-microsoft-com:office:office")]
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

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x0008ABE0 File Offset: 0x00088DE0
		// (set) Token: 0x0600395F RID: 14687 RVA: 0x0008ABE8 File Offset: 0x00088DE8
		[XmlElement]
		public CT_Shadow shadow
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

		// Token: 0x06003960 RID: 14688 RVA: 0x0008ABF1 File Offset: 0x00088DF1
		public CT_Fill AddNewFill()
		{
			this.fillField = new CT_Fill();
			return this.fillField;
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x0008AC04 File Offset: 0x00088E04
		public CT_Shadow AddNewShadow()
		{
			this.shadowField = new CT_Shadow();
			return this.shadowField;
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x0008AC17 File Offset: 0x00088E17
		public CT_Path AddNewPath()
		{
			this.pathField = new CT_Path();
			return this.pathField;
		}

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x0008AC2A File Offset: 0x00088E2A
		// (set) Token: 0x06003964 RID: 14692 RVA: 0x0008AC32 File Offset: 0x00088E32
		[XmlElement("ClientData", Namespace = "urn:schemas-microsoft-com:office:excel")]
		public List<CT_ClientData> ClientData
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

		// Token: 0x06003965 RID: 14693 RVA: 0x0008AC3B File Offset: 0x00088E3B
		public CT_ClientData GetClientDataArray(int index)
		{
			if (this.clientDataField == null)
			{
				return null;
			}
			return this.clientDataField[index];
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x0008AC53 File Offset: 0x00088E53
		public int sizeOfClientDataArray()
		{
			if (this.clientDataField == null)
			{
				return 0;
			}
			return this.clientDataField.Count;
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x0008AC6C File Offset: 0x00088E6C
		public CT_ClientData AddNewClientData()
		{
			CT_ClientData ct_ClientData = new CT_ClientData();
			if (this.clientDataField == null)
			{
				this.clientDataField = new List<CT_ClientData>();
			}
			this.clientDataField.Add(ct_ClientData);
			return ct_ClientData;
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06003968 RID: 14696 RVA: 0x0008AC9F File Offset: 0x00088E9F
		// (set) Token: 0x06003969 RID: 14697 RVA: 0x0008ACA7 File Offset: 0x00088EA7
		[XmlAttribute]
		public string type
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

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x0600396A RID: 14698 RVA: 0x0008ACB0 File Offset: 0x00088EB0
		// (set) Token: 0x0600396B RID: 14699 RVA: 0x0008ACB8 File Offset: 0x00088EB8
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

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x0600396C RID: 14700 RVA: 0x0008ACC1 File Offset: 0x00088EC1
		// (set) Token: 0x0600396D RID: 14701 RVA: 0x0008ACC9 File Offset: 0x00088EC9
		[XmlElement]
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

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x0600396E RID: 14702 RVA: 0x0008ACD2 File Offset: 0x00088ED2
		// (set) Token: 0x0600396F RID: 14703 RVA: 0x0008ACDA File Offset: 0x00088EDA
		[XmlAttribute]
		public string equationxml
		{
			get
			{
				return this.equationxmlField;
			}
			set
			{
				this.equationxmlField = value;
			}
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x06003970 RID: 14704 RVA: 0x0008ACE3 File Offset: 0x00088EE3
		// (set) Token: 0x06003971 RID: 14705 RVA: 0x0008ACEB File Offset: 0x00088EEB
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

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x06003972 RID: 14706 RVA: 0x0008ACF4 File Offset: 0x00088EF4
		// (set) Token: 0x06003973 RID: 14707 RVA: 0x0008ACFC File Offset: 0x00088EFC
		[XmlElement]
		public CT_TextPath textpath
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

		// Token: 0x06003974 RID: 14708 RVA: 0x0008AD05 File Offset: 0x00088F05
		public CT_TextPath AddNewTextpath()
		{
			this.textpathField = new CT_TextPath();
			return this.textpathField;
		}

		// Token: 0x04002411 RID: 9233
		private string typeField;

		// Token: 0x04002412 RID: 9234
		private string adjField;

		// Token: 0x04002413 RID: 9235
		private string styleField;

		// Token: 0x04002414 RID: 9236
		private CT_Path pathField;

		// Token: 0x04002415 RID: 9237
		private string equationxmlField;

		// Token: 0x04002416 RID: 9238
		private string idField;

		// Token: 0x04002417 RID: 9239
		private string fillcolorField;

		// Token: 0x04002418 RID: 9240
		private ST_InsetMode insetmodeField;

		// Token: 0x04002419 RID: 9241
		private ST_TrueFalse strokedField;

		// Token: 0x0400241A RID: 9242
		private string wrapcoordsField;

		// Token: 0x0400241B RID: 9243
		private string spidField;

		// Token: 0x0400241C RID: 9244
		private CT_Wrap wrapField;

		// Token: 0x0400241D RID: 9245
		private CT_Fill fillField;

		// Token: 0x0400241E RID: 9246
		private CT_Formulas formulasField;

		// Token: 0x0400241F RID: 9247
		private CT_Handles handlesField;

		// Token: 0x04002420 RID: 9248
		private CT_ImageData imagedataField;

		// Token: 0x04002421 RID: 9249
		private CT_Stroke strokeField;

		// Token: 0x04002422 RID: 9250
		private CT_Shadow shadowField;

		// Token: 0x04002423 RID: 9251
		private CT_Textbox textboxField;

		// Token: 0x04002424 RID: 9252
		private CT_TextPath textpathField;

		// Token: 0x04002425 RID: 9253
		private CT_Empty iscommentField;

		// Token: 0x04002426 RID: 9254
		private CT_Lock lockField;

		// Token: 0x04002427 RID: 9255
		private CT_Border bordertopField;

		// Token: 0x04002428 RID: 9256
		private CT_Border borderrightField;

		// Token: 0x04002429 RID: 9257
		private CT_Border borderleftField;

		// Token: 0x0400242A RID: 9258
		private CT_Border borderbottomField;

		// Token: 0x0400242B RID: 9259
		private CT_AnchorLock anchorlockField;

		// Token: 0x0400242C RID: 9260
		private CT_Rel textdataField;

		// Token: 0x0400242D RID: 9261
		private List<CT_ClientData> clientDataField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000314 RID: 788
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Lvl
	{
		// Token: 0x0600214C RID: 8524 RVA: 0x00053158 File Offset: 0x00051358
		public CT_Lvl()
		{
			this.rPrField = new CT_RPr();
			this.pPrField = new CT_PPr();
			this.lvlJcField = new CT_Jc();
			this.lvlTextField = new CT_LevelText();
			this.numFmtField = new CT_NumFmt();
			this.startField = new CT_DecimalNumber();
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x000531B0 File Offset: 0x000513B0
		public static CT_Lvl Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Lvl ct_Lvl = new CT_Lvl();
			ct_Lvl.ilvl = XmlHelper.ReadString(node.Attributes["w:ilvl"]);
			ct_Lvl.tplc = XmlHelper.ReadBytes(node.Attributes["w:tplc"]);
			if (node.Attributes["w:tentative"] != null)
			{
				ct_Lvl.tentative = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:tentative"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "start")
				{
					ct_Lvl.start = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_Lvl.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvlRestart")
				{
					ct_Lvl.lvlRestart = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pStyle")
				{
					ct_Lvl.pStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "isLgl")
				{
					ct_Lvl.isLgl = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suff")
				{
					ct_Lvl.suff = CT_LevelSuffix.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvlText")
				{
					ct_Lvl.lvlText = CT_LevelText.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvlPicBulletId")
				{
					ct_Lvl.lvlPicBulletId = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legacy")
				{
					ct_Lvl.legacy = CT_LvlLegacy.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvlJc")
				{
					ct_Lvl.lvlJc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pPr")
				{
					ct_Lvl.pPr = CT_PPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rPr")
				{
					ct_Lvl.rPr = CT_RPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Lvl;
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0005343C File Offset: 0x0005163C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:ilvl", this.ilvl);
			XmlHelper.WriteAttribute(sw, "w:tplc", this.tplc);
			if (this.tentative != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:tentative", this.tentative.ToString());
			}
			sw.Write(">");
			if (this.start != null)
			{
				this.start.Write(sw, "start");
			}
			if (this.numFmt != null)
			{
				this.numFmt.Write(sw, "numFmt");
			}
			if (this.lvlRestart != null)
			{
				this.lvlRestart.Write(sw, "lvlRestart");
			}
			if (this.pStyle != null)
			{
				this.pStyle.Write(sw, "pStyle");
			}
			if (this.isLgl != null)
			{
				this.isLgl.Write(sw, "isLgl");
			}
			if (this.suff != null)
			{
				this.suff.Write(sw, "suff");
			}
			if (this.lvlText != null)
			{
				this.lvlText.Write(sw, "lvlText");
			}
			if (this.lvlPicBulletId != null)
			{
				this.lvlPicBulletId.Write(sw, "lvlPicBulletId");
			}
			if (this.legacy != null)
			{
				this.legacy.Write(sw, "legacy");
			}
			if (this.lvlJc != null)
			{
				this.lvlJc.Write(sw, "lvlJc");
			}
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x000535E7 File Offset: 0x000517E7
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x000535EF File Offset: 0x000517EF
		[XmlElement(Order = 0)]
		public CT_DecimalNumber start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x000535F8 File Offset: 0x000517F8
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x00053600 File Offset: 0x00051800
		[XmlElement(Order = 1)]
		public CT_NumFmt numFmt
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

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x00053609 File Offset: 0x00051809
		// (set) Token: 0x06002154 RID: 8532 RVA: 0x00053611 File Offset: 0x00051811
		[XmlElement(Order = 2)]
		public CT_DecimalNumber lvlRestart
		{
			get
			{
				return this.lvlRestartField;
			}
			set
			{
				this.lvlRestartField = value;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x0005361A File Offset: 0x0005181A
		// (set) Token: 0x06002156 RID: 8534 RVA: 0x00053622 File Offset: 0x00051822
		[XmlElement(Order = 3)]
		public CT_String pStyle
		{
			get
			{
				return this.pStyleField;
			}
			set
			{
				this.pStyleField = value;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x0005362B File Offset: 0x0005182B
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x00053633 File Offset: 0x00051833
		[XmlElement(Order = 4)]
		public CT_OnOff isLgl
		{
			get
			{
				return this.isLglField;
			}
			set
			{
				this.isLglField = value;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x0005363C File Offset: 0x0005183C
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x00053644 File Offset: 0x00051844
		[XmlElement(Order = 5)]
		public CT_LevelSuffix suff
		{
			get
			{
				return this.suffField;
			}
			set
			{
				this.suffField = value;
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0005364D File Offset: 0x0005184D
		// (set) Token: 0x0600215C RID: 8540 RVA: 0x00053655 File Offset: 0x00051855
		[XmlElement(Order = 6)]
		public CT_LevelText lvlText
		{
			get
			{
				return this.lvlTextField;
			}
			set
			{
				this.lvlTextField = value;
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0005365E File Offset: 0x0005185E
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x00053666 File Offset: 0x00051866
		[XmlElement(Order = 7)]
		public CT_DecimalNumber lvlPicBulletId
		{
			get
			{
				return this.lvlPicBulletIdField;
			}
			set
			{
				this.lvlPicBulletIdField = value;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x0005366F File Offset: 0x0005186F
		// (set) Token: 0x06002160 RID: 8544 RVA: 0x00053677 File Offset: 0x00051877
		[XmlElement(Order = 8)]
		public CT_LvlLegacy legacy
		{
			get
			{
				return this.legacyField;
			}
			set
			{
				this.legacyField = value;
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x00053680 File Offset: 0x00051880
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x00053688 File Offset: 0x00051888
		[XmlElement(Order = 9)]
		public CT_Jc lvlJc
		{
			get
			{
				return this.lvlJcField;
			}
			set
			{
				this.lvlJcField = value;
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x00053691 File Offset: 0x00051891
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x00053699 File Offset: 0x00051899
		[XmlElement(Order = 10)]
		public CT_PPr pPr
		{
			get
			{
				return this.pPrField;
			}
			set
			{
				this.pPrField = value;
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000536A2 File Offset: 0x000518A2
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x000536AA File Offset: 0x000518AA
		[XmlElement(Order = 11)]
		public CT_RPr rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x000536B3 File Offset: 0x000518B3
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x000536BB File Offset: 0x000518BB
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string ilvl
		{
			get
			{
				return this.ilvlField;
			}
			set
			{
				this.ilvlField = value;
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000536C4 File Offset: 0x000518C4
		// (set) Token: 0x0600216A RID: 8554 RVA: 0x000536CC File Offset: 0x000518CC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] tplc
		{
			get
			{
				return this.tplcField;
			}
			set
			{
				this.tplcField = value;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x000536D5 File Offset: 0x000518D5
		// (set) Token: 0x0600216C RID: 8556 RVA: 0x000536DD File Offset: 0x000518DD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff tentative
		{
			get
			{
				return this.tentativeField;
			}
			set
			{
				this.tentativeField = value;
				this.tentativeFieldSpecified = true;
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000536ED File Offset: 0x000518ED
		// (set) Token: 0x0600216E RID: 8558 RVA: 0x000536F5 File Offset: 0x000518F5
		[XmlIgnore]
		public bool tentativeSpecified
		{
			get
			{
				return this.tentativeFieldSpecified;
			}
			set
			{
				this.tentativeFieldSpecified = value;
			}
		}

		// Token: 0x04001269 RID: 4713
		private CT_DecimalNumber startField;

		// Token: 0x0400126A RID: 4714
		private CT_NumFmt numFmtField;

		// Token: 0x0400126B RID: 4715
		private CT_DecimalNumber lvlRestartField;

		// Token: 0x0400126C RID: 4716
		private CT_String pStyleField;

		// Token: 0x0400126D RID: 4717
		private CT_OnOff isLglField;

		// Token: 0x0400126E RID: 4718
		private CT_LevelSuffix suffField;

		// Token: 0x0400126F RID: 4719
		private CT_LevelText lvlTextField;

		// Token: 0x04001270 RID: 4720
		private CT_DecimalNumber lvlPicBulletIdField;

		// Token: 0x04001271 RID: 4721
		private CT_LvlLegacy legacyField;

		// Token: 0x04001272 RID: 4722
		private CT_Jc lvlJcField;

		// Token: 0x04001273 RID: 4723
		private CT_PPr pPrField;

		// Token: 0x04001274 RID: 4724
		private CT_RPr rPrField;

		// Token: 0x04001275 RID: 4725
		private string ilvlField;

		// Token: 0x04001276 RID: 4726
		private byte[] tplcField;

		// Token: 0x04001277 RID: 4727
		private ST_OnOff tentativeField;

		// Token: 0x04001278 RID: 4728
		private bool tentativeFieldSpecified;
	}
}

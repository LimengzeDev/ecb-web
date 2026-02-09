using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200027E RID: 638
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Row
	{
		// Token: 0x06001BFA RID: 7162 RVA: 0x00042F58 File Offset: 0x00041158
		public static CT_Row Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Row ct_Row = new CT_Row();
			ct_Row.r = XmlHelper.ReadUInt(node.Attributes["r"]);
			ct_Row.spans = XmlHelper.ReadString(node.Attributes["spans"]);
			ct_Row.s = XmlHelper.ReadUInt(node.Attributes["s"]);
			ct_Row.customFormat = XmlHelper.ReadBool(node.Attributes["customFormat"]);
			if (node.Attributes["ht"] != null)
			{
				ct_Row.ht = XmlHelper.ReadDouble(node.Attributes["ht"]);
			}
			ct_Row.hidden = XmlHelper.ReadBool(node.Attributes["hidden"]);
			ct_Row.outlineLevel = XmlHelper.ReadByte(node.Attributes["outlineLevel"]);
			ct_Row.customHeight = XmlHelper.ReadBool(node.Attributes["customHeight"]);
			ct_Row.collapsed = XmlHelper.ReadBool(node.Attributes["collapsed"]);
			ct_Row.thickTop = XmlHelper.ReadBool(node.Attributes["thickTop"]);
			ct_Row.thickBot = XmlHelper.ReadBool(node.Attributes["thickBot"]);
			ct_Row.ph = XmlHelper.ReadBool(node.Attributes["ph"]);
			ct_Row.c = new List<CT_Cell>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_Row.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "c")
				{
					ct_Row.c.Add(CT_Cell.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Row;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0004315C File Offset: 0x0004135C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "spans", this.spans);
			XmlHelper.WriteAttribute(sw, "s", this.s);
			XmlHelper.WriteAttribute(sw, "customFormat", this.customFormat, false);
			if (this.ht >= 0.0)
			{
				XmlHelper.WriteAttribute(sw, "ht", this.ht);
			}
			XmlHelper.WriteAttribute(sw, "hidden", this.hidden, false);
			XmlHelper.WriteAttribute(sw, "customHeight", this.customHeight, false);
			XmlHelper.WriteAttribute(sw, "outlineLevel", (int)this.outlineLevel);
			XmlHelper.WriteAttribute(sw, "collapsed", this.collapsed, false);
			XmlHelper.WriteAttribute(sw, "thickTop", this.thickTop, false);
			XmlHelper.WriteAttribute(sw, "thickBot", this.thickBot, false);
			XmlHelper.WriteAttribute(sw, "ph", this.ph, false);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.c != null)
			{
				foreach (CT_Cell ct_Cell in this.c)
				{
					ct_Cell.Write(sw, "c");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000432E8 File Offset: 0x000414E8
		public void Set(CT_Row row)
		{
			this.cField = row.cField;
			this.extLstField = row.extLstField;
			this.rField = row.rField;
			this.spansField = row.spansField;
			this.sField = row.sField;
			this.customFormatField = row.customFormatField;
			this.htField = row.htField;
			this.hiddenField = row.hiddenField;
			this.customHeightField = row.customHeightField;
			this.outlineLevelField = row.outlineLevelField;
			this.collapsedField = row.collapsedField;
			this.thickTopField = row.thickTopField;
			this.thickBotField = row.thickBotField;
			this.phField = row.phField;
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000433A0 File Offset: 0x000415A0
		public CT_Cell AddNewC()
		{
			if (this.cField == null)
			{
				this.cField = new List<CT_Cell>();
			}
			CT_Cell ct_Cell = new CT_Cell();
			this.cField.Add(ct_Cell);
			return ct_Cell;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000433D3 File Offset: 0x000415D3
		public void UnsetCollapsed()
		{
			this.collapsedField = false;
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x000433DC File Offset: 0x000415DC
		public void UnsetS()
		{
			this.sField = 0U;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000433E5 File Offset: 0x000415E5
		public void UnsetCustomFormat()
		{
			this.customFormatField = false;
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x000433EE File Offset: 0x000415EE
		public bool IsSetHidden()
		{
			return this.hiddenField;
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x000433F6 File Offset: 0x000415F6
		public bool IsSetCollapsed()
		{
			return this.collapsedField;
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x000433FE File Offset: 0x000415FE
		public bool IsSetHt()
		{
			return this.htField >= 0.0;
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00043414 File Offset: 0x00041614
		public void unSetHt()
		{
			this.htField = -1.0;
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x00043425 File Offset: 0x00041625
		public bool IsSetCustomHeight()
		{
			return this.customHeightField;
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0004342D File Offset: 0x0004162D
		public void unSetCustomHeight()
		{
			this.customHeightField = false;
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x00043436 File Offset: 0x00041636
		public bool IsSetS()
		{
			return this.sField != 0U;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00043444 File Offset: 0x00041644
		public void unsetHidden()
		{
			this.hiddenField = false;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0004344D File Offset: 0x0004164D
		public int SizeOfCArray()
		{
			if (this.cField != null)
			{
				return this.cField.Count;
			}
			return 0;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00043464 File Offset: 0x00041664
		public CT_Cell GetCArray(int index)
		{
			if (this.cField != null)
			{
				return this.cField[index];
			}
			return null;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x0004347C File Offset: 0x0004167C
		public void SetCArray(CT_Cell[] array)
		{
			this.cField = new List<CT_Cell>(array);
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06001C0C RID: 7180 RVA: 0x0004348A File Offset: 0x0004168A
		// (set) Token: 0x06001C0D RID: 7181 RVA: 0x00043492 File Offset: 0x00041692
		[XmlElement("c")]
		public List<CT_Cell> c
		{
			get
			{
				return this.cField;
			}
			set
			{
				this.cField = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001C0E RID: 7182 RVA: 0x0004349B File Offset: 0x0004169B
		// (set) Token: 0x06001C0F RID: 7183 RVA: 0x000434A3 File Offset: 0x000416A3
		[XmlElement("extLst")]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x000434AC File Offset: 0x000416AC
		// (set) Token: 0x06001C11 RID: 7185 RVA: 0x000434B4 File Offset: 0x000416B4
		[XmlAttribute("r")]
		public uint r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x000434BD File Offset: 0x000416BD
		// (set) Token: 0x06001C13 RID: 7187 RVA: 0x000434C5 File Offset: 0x000416C5
		[XmlAttribute]
		public string spans
		{
			get
			{
				return this.spansField;
			}
			set
			{
				this.spansField = value;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x000434CE File Offset: 0x000416CE
		// (set) Token: 0x06001C15 RID: 7189 RVA: 0x000434D6 File Offset: 0x000416D6
		[XmlAttribute]
		public uint s
		{
			get
			{
				return this.sField;
			}
			set
			{
				this.sField = value;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000434DF File Offset: 0x000416DF
		// (set) Token: 0x06001C17 RID: 7191 RVA: 0x000434E7 File Offset: 0x000416E7
		[XmlAttribute]
		public bool customFormat
		{
			get
			{
				return this.customFormatField;
			}
			set
			{
				this.customFormatField = value;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000434F0 File Offset: 0x000416F0
		// (set) Token: 0x06001C19 RID: 7193 RVA: 0x000434F8 File Offset: 0x000416F8
		[XmlAttribute]
		public double ht
		{
			get
			{
				return this.htField;
			}
			set
			{
				this.htField = value;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x00043501 File Offset: 0x00041701
		// (set) Token: 0x06001C1B RID: 7195 RVA: 0x00043509 File Offset: 0x00041709
		[XmlAttribute]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x00043512 File Offset: 0x00041712
		// (set) Token: 0x06001C1D RID: 7197 RVA: 0x0004351A File Offset: 0x0004171A
		[XmlAttribute]
		public bool customHeight
		{
			get
			{
				return this.customHeightField;
			}
			set
			{
				this.customHeightField = value;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x00043523 File Offset: 0x00041723
		// (set) Token: 0x06001C1F RID: 7199 RVA: 0x0004352B File Offset: 0x0004172B
		[DefaultValue(typeof(byte), "0")]
		[XmlAttribute]
		public byte outlineLevel
		{
			get
			{
				return this.outlineLevelField;
			}
			set
			{
				this.outlineLevelField = value;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x00043534 File Offset: 0x00041734
		// (set) Token: 0x06001C21 RID: 7201 RVA: 0x0004353C File Offset: 0x0004173C
		[XmlAttribute]
		public bool collapsed
		{
			get
			{
				return this.collapsedField;
			}
			set
			{
				this.collapsedField = value;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00043545 File Offset: 0x00041745
		// (set) Token: 0x06001C23 RID: 7203 RVA: 0x0004354D File Offset: 0x0004174D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool thickTop
		{
			get
			{
				return this.thickTopField;
			}
			set
			{
				this.thickTopField = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x00043556 File Offset: 0x00041756
		// (set) Token: 0x06001C25 RID: 7205 RVA: 0x0004355E File Offset: 0x0004175E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool thickBot
		{
			get
			{
				return this.thickBotField;
			}
			set
			{
				this.thickBotField = value;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x00043567 File Offset: 0x00041767
		// (set) Token: 0x06001C27 RID: 7207 RVA: 0x0004356F File Offset: 0x0004176F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool ph
		{
			get
			{
				return this.phField;
			}
			set
			{
				this.phField = value;
			}
		}

		// Token: 0x04000E8F RID: 3727
		private List<CT_Cell> cField;

		// Token: 0x04000E90 RID: 3728
		private CT_ExtensionList extLstField;

		// Token: 0x04000E91 RID: 3729
		private uint rField;

		// Token: 0x04000E92 RID: 3730
		private string spansField;

		// Token: 0x04000E93 RID: 3731
		private uint sField;

		// Token: 0x04000E94 RID: 3732
		private bool customFormatField;

		// Token: 0x04000E95 RID: 3733
		private double htField = -1.0;

		// Token: 0x04000E96 RID: 3734
		private bool hiddenField;

		// Token: 0x04000E97 RID: 3735
		private bool customHeightField;

		// Token: 0x04000E98 RID: 3736
		private byte outlineLevelField;

		// Token: 0x04000E99 RID: 3737
		private bool collapsedField;

		// Token: 0x04000E9A RID: 3738
		private bool thickTopField;

		// Token: 0x04000E9B RID: 3739
		private bool thickBotField;

		// Token: 0x04000E9C RID: 3740
		private bool phField;
	}
}

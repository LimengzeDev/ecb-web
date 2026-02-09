using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003DC RID: 988
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Hyperlink
	{
		// Token: 0x060026D6 RID: 9942 RVA: 0x00069CAC File Offset: 0x00067EAC
		public static CT_Hyperlink Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Hyperlink ct_Hyperlink = new CT_Hyperlink();
			ct_Hyperlink.id = XmlHelper.ReadString(node.Attributes["id"]);
			ct_Hyperlink.invalidUrl = XmlHelper.ReadString(node.Attributes["invalidUrl"]);
			ct_Hyperlink.action = XmlHelper.ReadString(node.Attributes["action"]);
			ct_Hyperlink.tgtFrame = XmlHelper.ReadString(node.Attributes["tgtFrame"]);
			ct_Hyperlink.tooltip = XmlHelper.ReadString(node.Attributes["tooltip"]);
			ct_Hyperlink.history = XmlHelper.ReadBool(node.Attributes["history"]);
			ct_Hyperlink.highlightClick = XmlHelper.ReadBool(node.Attributes["highlightClick"]);
			ct_Hyperlink.endSnd = XmlHelper.ReadBool(node.Attributes["endSnd"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "snd")
				{
					ct_Hyperlink.snd = CT_EmbeddedWAVAudioFile.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Hyperlink.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Hyperlink;
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x00069E24 File Offset: 0x00068024
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "invalidUrl", this.invalidUrl);
			XmlHelper.WriteAttribute(sw, "action", this.action);
			XmlHelper.WriteAttribute(sw, "tgtFrame", this.tgtFrame);
			XmlHelper.WriteAttribute(sw, "tooltip", this.tooltip);
			XmlHelper.WriteAttribute(sw, "history", this.history);
			XmlHelper.WriteAttribute(sw, "highlightClick", this.highlightClick);
			XmlHelper.WriteAttribute(sw, "endSnd", this.endSnd);
			sw.Write(">");
			if (this.snd != null)
			{
				this.snd.Write(sw, "snd");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x00069F18 File Offset: 0x00068118
		public CT_Hyperlink()
		{
			this.invalidUrlField = "";
			this.actionField = "";
			this.tgtFrameField = "";
			this.tooltipField = "";
			this.historyField = true;
			this.highlightClickField = false;
			this.endSndField = false;
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060026D9 RID: 9945 RVA: 0x00069F6C File Offset: 0x0006816C
		// (set) Token: 0x060026DA RID: 9946 RVA: 0x00069F74 File Offset: 0x00068174
		[XmlElement(Order = 0)]
		public CT_EmbeddedWAVAudioFile snd
		{
			get
			{
				return this.sndField;
			}
			set
			{
				this.sndField = value;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x00069F7D File Offset: 0x0006817D
		// (set) Token: 0x060026DC RID: 9948 RVA: 0x00069F85 File Offset: 0x00068185
		[XmlElement(Order = 1)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x00069F8E File Offset: 0x0006818E
		// (set) Token: 0x060026DE RID: 9950 RVA: 0x00069F96 File Offset: 0x00068196
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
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

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x00069F9F File Offset: 0x0006819F
		// (set) Token: 0x060026E0 RID: 9952 RVA: 0x00069FA7 File Offset: 0x000681A7
		[DefaultValue("")]
		[XmlAttribute]
		public string invalidUrl
		{
			get
			{
				return this.invalidUrlField;
			}
			set
			{
				this.invalidUrlField = value;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x00069FB0 File Offset: 0x000681B0
		// (set) Token: 0x060026E2 RID: 9954 RVA: 0x00069FB8 File Offset: 0x000681B8
		[XmlAttribute]
		[DefaultValue("")]
		public string action
		{
			get
			{
				return this.actionField;
			}
			set
			{
				this.actionField = value;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x00069FC1 File Offset: 0x000681C1
		// (set) Token: 0x060026E4 RID: 9956 RVA: 0x00069FC9 File Offset: 0x000681C9
		[DefaultValue("")]
		[XmlAttribute]
		public string tgtFrame
		{
			get
			{
				return this.tgtFrameField;
			}
			set
			{
				this.tgtFrameField = value;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x060026E5 RID: 9957 RVA: 0x00069FD2 File Offset: 0x000681D2
		// (set) Token: 0x060026E6 RID: 9958 RVA: 0x00069FDA File Offset: 0x000681DA
		[XmlAttribute]
		[DefaultValue("")]
		public string tooltip
		{
			get
			{
				return this.tooltipField;
			}
			set
			{
				this.tooltipField = value;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x00069FE3 File Offset: 0x000681E3
		// (set) Token: 0x060026E8 RID: 9960 RVA: 0x00069FEB File Offset: 0x000681EB
		[DefaultValue(true)]
		[XmlAttribute]
		public bool history
		{
			get
			{
				return this.historyField;
			}
			set
			{
				this.historyField = value;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x00069FF4 File Offset: 0x000681F4
		// (set) Token: 0x060026EA RID: 9962 RVA: 0x00069FFC File Offset: 0x000681FC
		[XmlAttribute]
		[DefaultValue(false)]
		public bool highlightClick
		{
			get
			{
				return this.highlightClickField;
			}
			set
			{
				this.highlightClickField = value;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x0006A005 File Offset: 0x00068205
		// (set) Token: 0x060026EC RID: 9964 RVA: 0x0006A00D File Offset: 0x0006820D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool endSnd
		{
			get
			{
				return this.endSndField;
			}
			set
			{
				this.endSndField = value;
			}
		}

		// Token: 0x0400189D RID: 6301
		private CT_EmbeddedWAVAudioFile sndField;

		// Token: 0x0400189E RID: 6302
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400189F RID: 6303
		private string idField;

		// Token: 0x040018A0 RID: 6304
		private string invalidUrlField;

		// Token: 0x040018A1 RID: 6305
		private string actionField;

		// Token: 0x040018A2 RID: 6306
		private string tgtFrameField;

		// Token: 0x040018A3 RID: 6307
		private string tooltipField;

		// Token: 0x040018A4 RID: 6308
		private bool historyField;

		// Token: 0x040018A5 RID: 6309
		private bool highlightClickField;

		// Token: 0x040018A6 RID: 6310
		private bool endSndField;
	}
}

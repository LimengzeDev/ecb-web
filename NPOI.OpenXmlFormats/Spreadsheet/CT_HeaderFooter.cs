using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000501 RID: 1281
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_HeaderFooter
	{
		// Token: 0x060032CD RID: 13005 RVA: 0x0007FA52 File Offset: 0x0007DC52
		public CT_HeaderFooter()
		{
			this.differentOddEvenField = false;
			this.differentFirstField = false;
			this.scaleWithDocField = true;
			this.alignWithMarginsField = true;
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x060032CE RID: 13006 RVA: 0x0007FA76 File Offset: 0x0007DC76
		// (set) Token: 0x060032CF RID: 13007 RVA: 0x0007FA7E File Offset: 0x0007DC7E
		[XmlElement]
		public string oddHeader
		{
			get
			{
				return this.oddHeaderField;
			}
			set
			{
				this.oddHeaderField = value;
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x060032D0 RID: 13008 RVA: 0x0007FA87 File Offset: 0x0007DC87
		// (set) Token: 0x060032D1 RID: 13009 RVA: 0x0007FA8F File Offset: 0x0007DC8F
		[XmlElement]
		public string oddFooter
		{
			get
			{
				return this.oddFooterField;
			}
			set
			{
				this.oddFooterField = value;
			}
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x060032D2 RID: 13010 RVA: 0x0007FA98 File Offset: 0x0007DC98
		// (set) Token: 0x060032D3 RID: 13011 RVA: 0x0007FAA0 File Offset: 0x0007DCA0
		[XmlElement]
		public string evenHeader
		{
			get
			{
				return this.evenHeaderField;
			}
			set
			{
				this.evenHeaderField = value;
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x060032D4 RID: 13012 RVA: 0x0007FAA9 File Offset: 0x0007DCA9
		// (set) Token: 0x060032D5 RID: 13013 RVA: 0x0007FAB1 File Offset: 0x0007DCB1
		[XmlElement]
		public string evenFooter
		{
			get
			{
				return this.evenFooterField;
			}
			set
			{
				this.evenFooterField = value;
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x060032D6 RID: 13014 RVA: 0x0007FABA File Offset: 0x0007DCBA
		// (set) Token: 0x060032D7 RID: 13015 RVA: 0x0007FAC2 File Offset: 0x0007DCC2
		[XmlElement]
		public string firstHeader
		{
			get
			{
				return this.firstHeaderField;
			}
			set
			{
				this.firstHeaderField = value;
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x060032D8 RID: 13016 RVA: 0x0007FACB File Offset: 0x0007DCCB
		// (set) Token: 0x060032D9 RID: 13017 RVA: 0x0007FAD3 File Offset: 0x0007DCD3
		[XmlElement]
		public string firstFooter
		{
			get
			{
				return this.firstFooterField;
			}
			set
			{
				this.firstFooterField = value;
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x060032DA RID: 13018 RVA: 0x0007FADC File Offset: 0x0007DCDC
		// (set) Token: 0x060032DB RID: 13019 RVA: 0x0007FAE4 File Offset: 0x0007DCE4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool differentOddEven
		{
			get
			{
				return this.differentOddEvenField;
			}
			set
			{
				this.differentOddEvenField = value;
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x060032DC RID: 13020 RVA: 0x0007FAED File Offset: 0x0007DCED
		// (set) Token: 0x060032DD RID: 13021 RVA: 0x0007FAF5 File Offset: 0x0007DCF5
		[XmlAttribute]
		[DefaultValue(false)]
		public bool differentFirst
		{
			get
			{
				return this.differentFirstField;
			}
			set
			{
				this.differentFirstField = value;
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x060032DE RID: 13022 RVA: 0x0007FAFE File Offset: 0x0007DCFE
		// (set) Token: 0x060032DF RID: 13023 RVA: 0x0007FB06 File Offset: 0x0007DD06
		[DefaultValue(true)]
		[XmlAttribute]
		public bool scaleWithDoc
		{
			get
			{
				return this.scaleWithDocField;
			}
			set
			{
				this.scaleWithDocField = value;
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x060032E0 RID: 13024 RVA: 0x0007FB0F File Offset: 0x0007DD0F
		// (set) Token: 0x060032E1 RID: 13025 RVA: 0x0007FB17 File Offset: 0x0007DD17
		[DefaultValue(true)]
		[XmlAttribute]
		public bool alignWithMargins
		{
			get
			{
				return this.alignWithMarginsField;
			}
			set
			{
				this.alignWithMarginsField = value;
			}
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0007FB20 File Offset: 0x0007DD20
		public static CT_HeaderFooter Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HeaderFooter ct_HeaderFooter = new CT_HeaderFooter();
			ct_HeaderFooter.differentOddEven = XmlHelper.ReadBool(node.Attributes["differentOddEven"]);
			ct_HeaderFooter.differentFirst = XmlHelper.ReadBool(node.Attributes["differentFirst"]);
			if (node.Attributes["scaleWithDoc"] != null)
			{
				ct_HeaderFooter.scaleWithDoc = XmlHelper.ReadBool(node.Attributes["scaleWithDoc"]);
			}
			if (node.Attributes["alignWithMargins"] != null)
			{
				ct_HeaderFooter.alignWithMargins = XmlHelper.ReadBool(node.Attributes["alignWithMargins"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "oddHeader")
				{
					ct_HeaderFooter.oddHeader = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "oddFooter")
				{
					ct_HeaderFooter.oddFooter = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "evenHeader")
				{
					ct_HeaderFooter.evenHeader = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "evenFooter")
				{
					ct_HeaderFooter.evenFooter = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "firstHeader")
				{
					ct_HeaderFooter.firstHeader = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "firstFooter")
				{
					ct_HeaderFooter.firstFooter = xmlNode.InnerText;
				}
			}
			return ct_HeaderFooter;
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x0007FCD8 File Offset: 0x0007DED8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.differentOddEven)
			{
				XmlHelper.WriteAttribute(sw, "differentOddEven", this.differentOddEven);
			}
			if (this.differentFirst)
			{
				XmlHelper.WriteAttribute(sw, "differentFirst", this.differentFirst);
			}
			if (!this.scaleWithDoc)
			{
				XmlHelper.WriteAttribute(sw, "scaleWithDoc", this.scaleWithDoc);
			}
			if (!this.alignWithMargins)
			{
				XmlHelper.WriteAttribute(sw, "alignWithMargins", this.alignWithMargins);
			}
			sw.Write(">");
			if (this.oddHeader != null)
			{
				sw.Write(string.Format("<oddHeader><![CDATA[{0}]]></oddHeader>", this.oddHeader));
			}
			if (this.oddFooter != null)
			{
				sw.Write(string.Format("<oddFooter><![CDATA[{0}]]></oddFooter>", this.oddFooter));
			}
			if (this.evenHeader != null)
			{
				sw.Write(string.Format("<evenHeader><![CDATA[{0}]]></evenHeader>", this.evenHeader));
			}
			if (this.evenFooter != null)
			{
				sw.Write(string.Format("<evenFooter><![CDATA[{0}]]></evenFooter>", this.evenFooter));
			}
			if (this.firstHeader != null)
			{
				sw.Write(string.Format("<firstHeader><![CDATA[{0}]]></firstHeader>", this.firstHeader));
			}
			if (this.firstFooter != null)
			{
				sw.Write(string.Format("<firstFooter><![CDATA[{0}]]></firstFooter>", this.firstFooter));
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002061 RID: 8289
		private string oddHeaderField;

		// Token: 0x04002062 RID: 8290
		private string oddFooterField;

		// Token: 0x04002063 RID: 8291
		private string evenHeaderField;

		// Token: 0x04002064 RID: 8292
		private string evenFooterField;

		// Token: 0x04002065 RID: 8293
		private string firstHeaderField;

		// Token: 0x04002066 RID: 8294
		private string firstFooterField;

		// Token: 0x04002067 RID: 8295
		private bool differentOddEvenField;

		// Token: 0x04002068 RID: 8296
		private bool differentFirstField;

		// Token: 0x04002069 RID: 8297
		private bool scaleWithDocField;

		// Token: 0x0400206A RID: 8298
		private bool alignWithMarginsField;
	}
}

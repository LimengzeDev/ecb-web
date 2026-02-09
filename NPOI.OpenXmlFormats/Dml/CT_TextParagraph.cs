using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200013C RID: 316
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextParagraph
	{
		// Token: 0x06000C10 RID: 3088 RVA: 0x0001AC18 File Offset: 0x00018E18
		public static CT_TextParagraph Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextParagraph ct_TextParagraph = new CT_TextParagraph();
			ct_TextParagraph.r = new List<CT_RegularTextRun>();
			ct_TextParagraph.br = new List<CT_TextLineBreak>();
			ct_TextParagraph.fld = new List<CT_TextField>();
			ct_TextParagraph.items = new List<object>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pPr")
				{
					ct_TextParagraph.pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
					ct_TextParagraph.items.Add(ct_TextParagraph.pPr);
				}
				else if (xmlNode.LocalName == "endParaRPr")
				{
					ct_TextParagraph.endParaRPr = CT_TextCharacterProperties.Parse(xmlNode, namespaceManager);
					ct_TextParagraph.items.Add(ct_TextParagraph.endParaRPr);
				}
				else if (xmlNode.LocalName == "r")
				{
					CT_RegularTextRun item = CT_RegularTextRun.Parse(xmlNode, namespaceManager);
					ct_TextParagraph.r.Add(item);
					ct_TextParagraph.items.Add(item);
				}
				else if (xmlNode.LocalName == "br")
				{
					CT_TextLineBreak item2 = CT_TextLineBreak.Parse(xmlNode, namespaceManager);
					ct_TextParagraph.br.Add(item2);
					ct_TextParagraph.items.Add(item2);
				}
				else if (xmlNode.LocalName == "fld")
				{
					CT_TextField item3 = CT_TextField.Parse(xmlNode, namespaceManager);
					ct_TextParagraph.fld.Add(item3);
					ct_TextParagraph.items.Add(item3);
				}
			}
			return ct_TextParagraph;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0001ADC4 File Offset: 0x00018FC4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			foreach (object obj in this.items)
			{
				if (obj is CT_RegularTextRun)
				{
					(obj as CT_RegularTextRun).Write(sw, "r");
				}
				else if (obj is CT_TextLineBreak)
				{
					(obj as CT_TextLineBreak).Write(sw, "br");
				}
				else if (obj is CT_TextField)
				{
					(obj as CT_TextField).Write(sw, "fld");
				}
			}
			if (this.endParaRPr != null)
			{
				this.endParaRPr.Write(sw, "endParaRPr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0001AEC0 File Offset: 0x000190C0
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x0001AEC8 File Offset: 0x000190C8
		[XmlIgnore]
		public List<object> items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0001AED4 File Offset: 0x000190D4
		public CT_RegularTextRun AddNewR()
		{
			if (this.rField == null)
			{
				this.rField = new List<CT_RegularTextRun>();
			}
			CT_RegularTextRun ct_RegularTextRun = new CT_RegularTextRun();
			this.rField.Add(ct_RegularTextRun);
			this.itemsField.Add(ct_RegularTextRun);
			return ct_RegularTextRun;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0001AF13 File Offset: 0x00019113
		public CT_TextParagraphProperties AddNewPPr()
		{
			this.pPrField = new CT_TextParagraphProperties();
			return this.pPrField;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0001AF26 File Offset: 0x00019126
		public CT_TextCharacterProperties AddNewEndParaRPr()
		{
			this.endParaRPrField = new CT_TextCharacterProperties();
			return this.endParaRPrField;
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0001AF39 File Offset: 0x00019139
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x0001AF41 File Offset: 0x00019141
		public CT_TextParagraphProperties pPr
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

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0001AF4A File Offset: 0x0001914A
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x0001AF52 File Offset: 0x00019152
		[XmlElement("r")]
		public List<CT_RegularTextRun> r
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

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0001AF5B File Offset: 0x0001915B
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x0001AF63 File Offset: 0x00019163
		[XmlElement("br")]
		public List<CT_TextLineBreak> br
		{
			get
			{
				return this.brField;
			}
			set
			{
				this.brField = value;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0001AF6C File Offset: 0x0001916C
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x0001AF74 File Offset: 0x00019174
		[XmlElement("fld")]
		public List<CT_TextField> fld
		{
			get
			{
				return this.fldField;
			}
			set
			{
				this.fldField = value;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0001AF7D File Offset: 0x0001917D
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0001AF85 File Offset: 0x00019185
		public CT_TextCharacterProperties endParaRPr
		{
			get
			{
				return this.endParaRPrField;
			}
			set
			{
				this.endParaRPrField = value;
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001AF8E File Offset: 0x0001918E
		public int SizeOfRArray()
		{
			return this.rField.Count;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0001AF9B File Offset: 0x0001919B
		public bool IsSetPPr()
		{
			return this.pPrField != null;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0001AFAC File Offset: 0x000191AC
		public CT_TextLineBreak AddNewBr()
		{
			CT_TextLineBreak ct_TextLineBreak = new CT_TextLineBreak();
			this.brField.Add(ct_TextLineBreak);
			this.itemsField.Add(ct_TextLineBreak);
			return ct_TextLineBreak;
		}

		// Token: 0x04000622 RID: 1570
		private CT_TextParagraphProperties pPrField;

		// Token: 0x04000623 RID: 1571
		private List<CT_RegularTextRun> rField = new List<CT_RegularTextRun>();

		// Token: 0x04000624 RID: 1572
		private List<CT_TextLineBreak> brField = new List<CT_TextLineBreak>();

		// Token: 0x04000625 RID: 1573
		private List<CT_TextField> fldField = new List<CT_TextField>();

		// Token: 0x04000626 RID: 1574
		private List<object> itemsField = new List<object>();

		// Token: 0x04000627 RID: 1575
		private CT_TextCharacterProperties endParaRPrField;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200011C RID: 284
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	public class CT_TextBody
	{
		// Token: 0x06000A99 RID: 2713 RVA: 0x00018CEC File Offset: 0x00016EEC
		public static CT_TextBody Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextBody ct_TextBody = new CT_TextBody();
			ct_TextBody.p = new List<CT_TextParagraph>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "bodyPr")
				{
					ct_TextBody.bodyPr = CT_TextBodyProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lstStyle")
				{
					ct_TextBody.lstStyle = CT_TextListStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_TextBody.p.Add(CT_TextParagraph.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TextBody;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00018DBC File Offset: 0x00016FBC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.bodyPr != null)
			{
				this.bodyPr.Write(sw, "bodyPr");
			}
			if (this.lstStyle != null)
			{
				this.lstStyle.Write(sw, "lstStyle");
			}
			foreach (CT_TextParagraph ct_TextParagraph in this.p)
			{
				ct_TextParagraph.Write(sw, "p");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00018E74 File Offset: 0x00017074
		public void SetPArray(CT_TextParagraph[] array)
		{
			if (array == null)
			{
				this.pField.Clear();
				return;
			}
			this.pField = new List<CT_TextParagraph>(array);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00018E94 File Offset: 0x00017094
		public CT_TextParagraph AddNewP()
		{
			if (this.pField == null)
			{
				this.pField = new List<CT_TextParagraph>();
			}
			CT_TextParagraph ct_TextParagraph = new CT_TextParagraph();
			this.pField.Add(ct_TextParagraph);
			return ct_TextParagraph;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00018EC7 File Offset: 0x000170C7
		public CT_TextBodyProperties AddNewBodyPr()
		{
			this.bodyPrField = new CT_TextBodyProperties();
			return this.bodyPrField;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00018EDA File Offset: 0x000170DA
		public CT_TextListStyle AddNewLstStyle()
		{
			this.lstStyleField = new CT_TextListStyle();
			return this.lstStyleField;
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00018EED File Offset: 0x000170ED
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00018EF5 File Offset: 0x000170F5
		public CT_TextBodyProperties bodyPr
		{
			get
			{
				return this.bodyPrField;
			}
			set
			{
				this.bodyPrField = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00018EFE File Offset: 0x000170FE
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x00018F06 File Offset: 0x00017106
		public CT_TextListStyle lstStyle
		{
			get
			{
				return this.lstStyleField;
			}
			set
			{
				this.lstStyleField = value;
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00018F10 File Offset: 0x00017110
		public override string ToString()
		{
			if (this.p == null || this.p.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (CT_TextParagraph ct_TextParagraph in this.p)
			{
				foreach (CT_RegularTextRun ct_RegularTextRun in ct_TextParagraph.r)
				{
					stringBuilder.Append(ct_RegularTextRun.t);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00018FCC File Offset: 0x000171CC
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x00018FD4 File Offset: 0x000171D4
		[XmlElement("p")]
		public List<CT_TextParagraph> p
		{
			get
			{
				return this.pField;
			}
			set
			{
				this.pField = value;
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00018FDD File Offset: 0x000171DD
		public CT_TextParagraph GetPArray(int pos)
		{
			if (this.p == null)
			{
				return null;
			}
			return this.p[pos];
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00018FF5 File Offset: 0x000171F5
		public int SizeOfPArray()
		{
			return this.p.Count;
		}

		// Token: 0x04000586 RID: 1414
		private CT_TextBodyProperties bodyPrField;

		// Token: 0x04000587 RID: 1415
		private CT_TextListStyle lstStyleField;

		// Token: 0x04000588 RID: 1416
		private List<CT_TextParagraph> pField;
	}
}

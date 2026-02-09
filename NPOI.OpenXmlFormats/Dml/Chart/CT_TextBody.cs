using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000104 RID: 260
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_TextBody
	{
		// Token: 0x060009AE RID: 2478 RVA: 0x000179AC File Offset: 0x00015BAC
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

		// Token: 0x060009AF RID: 2479 RVA: 0x00017A7C File Offset: 0x00015C7C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}>", nodeName));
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
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00017B28 File Offset: 0x00015D28
		public void SetPArray(CT_TextParagraph[] array)
		{
			this.pField = new List<CT_TextParagraph>(array);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00017B38 File Offset: 0x00015D38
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

		// Token: 0x060009B2 RID: 2482 RVA: 0x00017B6B File Offset: 0x00015D6B
		public CT_TextBodyProperties AddNewBodyPr()
		{
			this.bodyPrField = new CT_TextBodyProperties();
			return this.bodyPrField;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00017B7E File Offset: 0x00015D7E
		public CT_TextListStyle AddNewLstStyle()
		{
			this.lstStyleField = new CT_TextListStyle();
			return this.lstStyleField;
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00017B91 File Offset: 0x00015D91
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00017B99 File Offset: 0x00015D99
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

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x00017BA2 File Offset: 0x00015DA2
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00017BAA File Offset: 0x00015DAA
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

		// Token: 0x060009B8 RID: 2488 RVA: 0x00017BB4 File Offset: 0x00015DB4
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

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00017C70 File Offset: 0x00015E70
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x00017C78 File Offset: 0x00015E78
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

		// Token: 0x0400052D RID: 1325
		private CT_TextBodyProperties bodyPrField;

		// Token: 0x0400052E RID: 1326
		private CT_TextListStyle lstStyleField;

		// Token: 0x0400052F RID: 1327
		private List<CT_TextParagraph> pField;
	}
}

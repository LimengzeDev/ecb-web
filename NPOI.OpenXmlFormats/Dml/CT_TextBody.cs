using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000438 RID: 1080
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextBody
	{
		// Token: 0x06002AC7 RID: 10951 RVA: 0x000721D8 File Offset: 0x000703D8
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

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000722A8 File Offset: 0x000704A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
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
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x00072360 File Offset: 0x00070560
		public void SetPArray(CT_TextParagraph[] array)
		{
			this.pField = new List<CT_TextParagraph>(array);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x00072370 File Offset: 0x00070570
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

		// Token: 0x06002ACB RID: 10955 RVA: 0x000723A3 File Offset: 0x000705A3
		public CT_TextBodyProperties AddNewBodyPr()
		{
			this.bodyPrField = new CT_TextBodyProperties();
			return this.bodyPrField;
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000723B6 File Offset: 0x000705B6
		public CT_TextListStyle AddNewLstStyle()
		{
			this.lstStyleField = new CT_TextListStyle();
			return this.lstStyleField;
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06002ACD RID: 10957 RVA: 0x000723C9 File Offset: 0x000705C9
		// (set) Token: 0x06002ACE RID: 10958 RVA: 0x000723D1 File Offset: 0x000705D1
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

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06002ACF RID: 10959 RVA: 0x000723DA File Offset: 0x000705DA
		// (set) Token: 0x06002AD0 RID: 10960 RVA: 0x000723E2 File Offset: 0x000705E2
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

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000723EC File Offset: 0x000705EC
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

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06002AD2 RID: 10962 RVA: 0x000724A8 File Offset: 0x000706A8
		// (set) Token: 0x06002AD3 RID: 10963 RVA: 0x000724B0 File Offset: 0x000706B0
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

		// Token: 0x04001B74 RID: 7028
		private CT_TextBodyProperties bodyPrField;

		// Token: 0x04001B75 RID: 7029
		private CT_TextListStyle lstStyleField;

		// Token: 0x04001B76 RID: 7030
		private List<CT_TextParagraph> pField;
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002CD RID: 717
	[XmlRoot("document", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Document : CT_DocumentBase
	{
		// Token: 0x06001F74 RID: 8052 RVA: 0x0004E6A0 File Offset: 0x0004C8A0
		public static CT_Document Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Document ct_Document = new CT_Document();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "body")
				{
					ct_Document.body = CT_Body.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "background")
				{
					ct_Document.background = CT_Background.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Document;
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x0004E740 File Offset: 0x0004C940
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<w:document xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" ");
			sw.Write("xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" ");
			sw.Write("xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\">");
			if (this.body != null)
			{
				this.body.Write(sw, "body");
			}
			if (base.background != null)
			{
				base.background.Write(sw, "background");
			}
			sw.Write("</w:document>");
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x0004E7D4 File Offset: 0x0004C9D4
		// (set) Token: 0x06001F78 RID: 8056 RVA: 0x0004E7DC File Offset: 0x0004C9DC
		[XmlElement(Order = 0)]
		public CT_Body body
		{
			get
			{
				return this.bodyField;
			}
			set
			{
				this.bodyField = value;
			}
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x0004E7E5 File Offset: 0x0004C9E5
		public void AddNewBody()
		{
			this.bodyField = new CT_Body();
		}

		// Token: 0x040010C4 RID: 4292
		private CT_Body bodyField;
	}
}

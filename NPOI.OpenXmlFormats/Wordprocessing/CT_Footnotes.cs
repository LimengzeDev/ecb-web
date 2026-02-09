using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200037B RID: 891
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot("footnotes", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_Footnotes
	{
		// Token: 0x06002401 RID: 9217 RVA: 0x0005E5CC File Offset: 0x0005C7CC
		public static CT_Footnotes Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Footnotes ct_Footnotes = new CT_Footnotes();
			ct_Footnotes.footnote = new List<CT_FtnEdn>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "footnote")
				{
					ct_Footnotes.footnote.Add(CT_FtnEdn.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Footnotes;
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x0005E65C File Offset: 0x0005C85C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<w:footnotes xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" ");
			sw.Write("xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" ");
			sw.Write("xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\">");
			if (this.footnote != null)
			{
				foreach (CT_FtnEdn ct_FtnEdn in this.footnote)
				{
					ct_FtnEdn.Write(sw, "footnote");
				}
			}
			sw.Write("</w:footnotes>");
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x0005E70C File Offset: 0x0005C90C
		// (set) Token: 0x06002404 RID: 9220 RVA: 0x0005E714 File Offset: 0x0005C914
		[XmlElement("footnote", Order = 0)]
		public List<CT_FtnEdn> footnote
		{
			get
			{
				return this.footnoteField;
			}
			set
			{
				this.footnoteField = value;
			}
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0005E720 File Offset: 0x0005C920
		public CT_FtnEdn AddNewFootnote()
		{
			CT_FtnEdn ct_FtnEdn = new CT_FtnEdn();
			if (this.footnoteField == null)
			{
				this.footnoteField = new List<CT_FtnEdn>();
			}
			this.footnoteField.Add(ct_FtnEdn);
			return ct_FtnEdn;
		}

		// Token: 0x040014E8 RID: 5352
		private List<CT_FtnEdn> footnoteField;
	}
}

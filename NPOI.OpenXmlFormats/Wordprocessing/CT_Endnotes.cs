using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200037F RID: 895
	[XmlRoot("endnotes", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Endnotes
	{
		// Token: 0x0600241F RID: 9247 RVA: 0x0005F708 File Offset: 0x0005D908
		public static CT_Endnotes Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Endnotes ct_Endnotes = new CT_Endnotes();
			ct_Endnotes.endnote = new List<CT_FtnEdn>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "endnote")
				{
					ct_Endnotes.endnote.Add(CT_FtnEdn.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Endnotes;
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x0005F798 File Offset: 0x0005D998
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<w:endnotes xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" ");
			sw.Write("xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" ");
			sw.Write("xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\">");
			if (this.endnote != null)
			{
				foreach (CT_FtnEdn ct_FtnEdn in this.endnote)
				{
					ct_FtnEdn.Write(sw, "endnote");
				}
			}
			sw.Write("</w:endnotes>");
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x0005F848 File Offset: 0x0005DA48
		// (set) Token: 0x06002422 RID: 9250 RVA: 0x0005F850 File Offset: 0x0005DA50
		[XmlElement("endnote", Order = 0)]
		public List<CT_FtnEdn> endnote
		{
			get
			{
				return this.endnoteField;
			}
			set
			{
				this.endnoteField = value;
			}
		}

		// Token: 0x04001512 RID: 5394
		private List<CT_FtnEdn> endnoteField = new List<CT_FtnEdn>();
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000427 RID: 1063
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[XmlRoot("wsDr", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", IsNullable = true)]
	[Serializable]
	public class CT_Drawing
	{
		// Token: 0x060029BC RID: 10684 RVA: 0x00070168 File Offset: 0x0006E368
		public CT_TwoCellAnchor AddNewTwoCellAnchor()
		{
			CT_TwoCellAnchor ct_TwoCellAnchor = new CT_TwoCellAnchor();
			this.cellAnchors.Add(ct_TwoCellAnchor);
			return ct_TwoCellAnchor;
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x00070188 File Offset: 0x0006E388
		public int SizeOfTwoCellAnchorArray()
		{
			int num = 0;
			foreach (IEG_Anchor ieg_Anchor in this.cellAnchors)
			{
				if (ieg_Anchor is CT_TwoCellAnchor)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x000701E4 File Offset: 0x0006E3E4
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				streamWriter.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
				streamWriter.Write("<xdr:wsDr xmlns:xdr=\"http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\">");
				foreach (IEG_Anchor ieg_Anchor in this.cellAnchors)
				{
					ieg_Anchor.Write(streamWriter);
				}
				streamWriter.Write("</xdr:wsDr>");
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060029BF RID: 10687 RVA: 0x00070278 File Offset: 0x0006E478
		// (set) Token: 0x060029C0 RID: 10688 RVA: 0x00070280 File Offset: 0x0006E480
		[XmlIgnore]
		public List<IEG_Anchor> CellAnchors
		{
			get
			{
				return this.cellAnchors;
			}
			set
			{
				this.cellAnchors = value;
			}
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x0007028C File Offset: 0x0006E48C
		public void Set(CT_Drawing ctDrawing)
		{
			this.cellAnchors.Clear();
			foreach (IEG_Anchor item in ctDrawing.cellAnchors)
			{
				this.cellAnchors.Add(item);
			}
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000702F0 File Offset: 0x0006E4F0
		public int SizeOfAbsoluteAnchorArray()
		{
			return 0;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x000702F4 File Offset: 0x0006E4F4
		public int SizeOfOneCellAnchorArray()
		{
			int num = 0;
			foreach (IEG_Anchor ieg_Anchor in this.cellAnchors)
			{
				if (ieg_Anchor is CT_OneCellAnchor)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x00070350 File Offset: 0x0006E550
		public static CT_Drawing Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceManager)
		{
			XmlNodeList xmlNodeList = xmldoc.SelectNodes("/xdr:wsDr/*", namespaceManager);
			CT_Drawing ct_Drawing = new CT_Drawing();
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "twoCellAnchor")
				{
					CT_TwoCellAnchor item = CT_TwoCellAnchor.Parse(xmlNode, namespaceManager);
					ct_Drawing.cellAnchors.Add(item);
				}
				else if (xmlNode.LocalName == "oneCellAnchor")
				{
					CT_OneCellAnchor item2 = CT_OneCellAnchor.Parse(xmlNode, namespaceManager);
					ct_Drawing.cellAnchors.Add(item2);
				}
				else if (xmlNode.LocalName == "absCellAnchor")
				{
					CT_AbsoluteCellAnchor item3 = CT_AbsoluteCellAnchor.Parse(xmlNode, namespaceManager);
					ct_Drawing.cellAnchors.Add(item3);
				}
			}
			return ct_Drawing;
		}

		// Token: 0x04001B01 RID: 6913
		private List<IEG_Anchor> cellAnchors = new List<IEG_Anchor>();
	}
}

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000426 RID: 1062
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_AnchorClientData
	{
		// Token: 0x060029B5 RID: 10677 RVA: 0x00070090 File Offset: 0x0006E290
		public static CT_AnchorClientData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_AnchorClientData
			{
				fLocksWithSheet = XmlHelper.ReadBool(node.Attributes["fLocksWithSheet"]),
				fPrintsWithSheet = XmlHelper.ReadBool(node.Attributes["fPrintsWithSheet"])
			};
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000700E0 File Offset: 0x0006E2E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fLocksWithSheet", this.fLocksWithSheet, false);
			XmlHelper.WriteAttribute(sw, "fPrintsWithSheet", this.fPrintsWithSheet, false);
			sw.Write(">");
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060029B7 RID: 10679 RVA: 0x0007013E File Offset: 0x0006E33E
		// (set) Token: 0x060029B8 RID: 10680 RVA: 0x00070146 File Offset: 0x0006E346
		[XmlAttribute]
		public bool fLocksWithSheet
		{
			get
			{
				return this._fLocksWithSheet;
			}
			set
			{
				this._fLocksWithSheet = value;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060029B9 RID: 10681 RVA: 0x0007014F File Offset: 0x0006E34F
		// (set) Token: 0x060029BA RID: 10682 RVA: 0x00070157 File Offset: 0x0006E357
		[XmlAttribute]
		public bool fPrintsWithSheet
		{
			get
			{
				return this._fPrintsWithSheet;
			}
			set
			{
				this._fPrintsWithSheet = value;
			}
		}

		// Token: 0x04001AFF RID: 6911
		private bool _fLocksWithSheet;

		// Token: 0x04001B00 RID: 6912
		private bool _fPrintsWithSheet;
	}
}

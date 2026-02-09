using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000424 RID: 1060
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_Marker
	{
		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060029A9 RID: 10665 RVA: 0x0006FD90 File Offset: 0x0006DF90
		// (set) Token: 0x060029AA RID: 10666 RVA: 0x0006FD98 File Offset: 0x0006DF98
		public int col
		{
			get
			{
				return this._col;
			}
			set
			{
				this._col = value;
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x0006FDA1 File Offset: 0x0006DFA1
		// (set) Token: 0x060029AC RID: 10668 RVA: 0x0006FDA9 File Offset: 0x0006DFA9
		public long colOff
		{
			get
			{
				return this._colOff;
			}
			set
			{
				this._colOff = value;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x0006FDB2 File Offset: 0x0006DFB2
		// (set) Token: 0x060029AE RID: 10670 RVA: 0x0006FDBA File Offset: 0x0006DFBA
		public int row
		{
			get
			{
				return this._row;
			}
			set
			{
				this._row = value;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x0006FDC3 File Offset: 0x0006DFC3
		// (set) Token: 0x060029B0 RID: 10672 RVA: 0x0006FDCB File Offset: 0x0006DFCB
		public long rowOff
		{
			get
			{
				return this._rowOff;
			}
			set
			{
				this._rowOff = value;
			}
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x0006FDD4 File Offset: 0x0006DFD4
		public static CT_Marker Parse(XmlNode node, XmlNamespaceManager nameSpaceManager)
		{
			CT_Marker ct_Marker = new CT_Marker();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "col")
				{
					ct_Marker.col = int.Parse(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "colOff")
				{
					ct_Marker.colOff = long.Parse(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "row")
				{
					ct_Marker.row = int.Parse(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "rowOff")
				{
					ct_Marker.rowOff = long.Parse(xmlNode.InnerText);
				}
			}
			return ct_Marker;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x0006FEC8 File Offset: 0x0006E0C8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter stringWriter = new StringWriter(stringBuilder))
			{
				stringWriter.Write("<xdr:col>");
				stringWriter.Write(this.col.ToString());
				stringWriter.Write("</xdr:col>");
				stringWriter.Write("<xdr:colOff>");
				stringWriter.Write(this.colOff.ToString());
				stringWriter.Write("</xdr:colOff>");
				stringWriter.Write("<xdr:row>");
				stringWriter.Write(this.row.ToString());
				stringWriter.Write("</xdr:row>");
				stringWriter.Write("<xdr:rowOff>");
				stringWriter.Write(this.rowOff.ToString());
				stringWriter.Write("</xdr:rowOff>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x0006FFB0 File Offset: 0x0006E1B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}>", nodeName));
			sw.Write("<xdr:col>");
			sw.Write(this.col.ToString());
			sw.Write("</xdr:col>");
			sw.Write("<xdr:colOff>");
			sw.Write(this.colOff.ToString());
			sw.Write("</xdr:colOff>");
			sw.Write("<xdr:row>");
			sw.Write(this.row.ToString());
			sw.Write("</xdr:row>");
			sw.Write("<xdr:rowOff>");
			sw.Write(this.rowOff.ToString());
			sw.Write("</xdr:rowOff>");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001AF6 RID: 6902
		private int _col;

		// Token: 0x04001AF7 RID: 6903
		private long _colOff;

		// Token: 0x04001AF8 RID: 6904
		private int _row;

		// Token: 0x04001AF9 RID: 6905
		private long _rowOff;
	}
}

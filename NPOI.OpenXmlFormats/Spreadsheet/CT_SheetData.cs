using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000280 RID: 640
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetData
	{
		// Token: 0x06001C36 RID: 7222 RVA: 0x0004379C File Offset: 0x0004199C
		public static CT_SheetData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SheetData ct_SheetData = new CT_SheetData();
			ct_SheetData.row = new List<CT_Row>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "row")
				{
					ct_SheetData.row.Add(CT_Row.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SheetData;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0004382C File Offset: 0x00041A2C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.row != null)
			{
				foreach (CT_Row ct_Row in this.row)
				{
					ct_Row.Write(sw, "row");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000438BC File Offset: 0x00041ABC
		public CT_Row AddNewRow()
		{
			if (this.rowField == null)
			{
				this.rowField = new List<CT_Row>();
			}
			CT_Row ct_Row = new CT_Row();
			this.rowField.Add(ct_Row);
			return ct_Row;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000438F0 File Offset: 0x00041AF0
		public CT_Row InsertNewRow(int index)
		{
			if (this.rowField == null)
			{
				this.rowField = new List<CT_Row>();
			}
			CT_Row ct_Row = new CT_Row();
			this.rowField.Insert(index, ct_Row);
			return ct_Row;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x00043924 File Offset: 0x00041B24
		public void RemoveRows(IList<CT_Row> toRemove)
		{
			if (this.rowField == null)
			{
				return;
			}
			foreach (CT_Row item in toRemove)
			{
				this.rowField.Remove(item);
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x0004397C File Offset: 0x00041B7C
		public void RemoveRow(int rowNum)
		{
			if (this.rowField != null)
			{
				CT_Row item = null;
				foreach (CT_Row ct_Row in this.rowField)
				{
					if ((ulong)ct_Row.r == (ulong)((long)rowNum))
					{
						item = ct_Row;
						break;
					}
				}
				this.rowField.Remove(item);
			}
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000439F0 File Offset: 0x00041BF0
		public int SizeOfRowArray()
		{
			if (this.rowField != null)
			{
				return this.rowField.Count;
			}
			return 0;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00043A07 File Offset: 0x00041C07
		public CT_Row GetRowArray(int index)
		{
			if (this.rowField != null)
			{
				return this.rowField[index];
			}
			return null;
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x00043A1F File Offset: 0x00041C1F
		// (set) Token: 0x06001C3F RID: 7231 RVA: 0x00043A27 File Offset: 0x00041C27
		[XmlElement("row")]
		public List<CT_Row> row
		{
			get
			{
				return this.rowField;
			}
			set
			{
				this.rowField = value;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x00043A30 File Offset: 0x00041C30
		[XmlIgnore]
		public bool rowSpecified
		{
			get
			{
				return null != this.rowField;
			}
		}

		// Token: 0x04000EA1 RID: 3745
		private List<CT_Row> rowField;
	}
}

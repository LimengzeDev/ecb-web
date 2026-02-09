using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000279 RID: 633
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Cols
	{
		// Token: 0x06001BC5 RID: 7109 RVA: 0x000427FF File Offset: 0x000409FF
		public void SetColArray(List<CT_Col> array)
		{
			this.colField = array;
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x00042808 File Offset: 0x00040A08
		public CT_Col AddNewCol()
		{
			CT_Col ct_Col = new CT_Col();
			this.colField.Add(ct_Col);
			return ct_Col;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00042828 File Offset: 0x00040A28
		public CT_Col InsertNewCol(int index)
		{
			CT_Col ct_Col = new CT_Col();
			this.colField.Insert(index, ct_Col);
			return ct_Col;
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00042849 File Offset: 0x00040A49
		public void RemoveCol(int index)
		{
			this.colField.RemoveAt(index);
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x00042857 File Offset: 0x00040A57
		public int sizeOfColArray()
		{
			return this.col.Count;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00042864 File Offset: 0x00040A64
		public CT_Col GetColArray(int index)
		{
			return this.colField[index];
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00042872 File Offset: 0x00040A72
		public List<CT_Col> GetColList()
		{
			return this.colField;
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06001BCC RID: 7116 RVA: 0x0004287A File Offset: 0x00040A7A
		// (set) Token: 0x06001BCD RID: 7117 RVA: 0x00042882 File Offset: 0x00040A82
		[XmlElement]
		public List<CT_Col> col
		{
			get
			{
				return this.colField;
			}
			set
			{
				this.colField = value;
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x0004288C File Offset: 0x00040A8C
		public static CT_Cols Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Cols ct_Cols = new CT_Cols();
			ct_Cols.col = new List<CT_Col>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "col")
				{
					ct_Cols.col.Add(CT_Col.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Cols;
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x0004291C File Offset: 0x00040B1C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.col != null)
			{
				foreach (CT_Col ct_Col in this.col)
				{
					ct_Col.Write(sw, "col");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000429AC File Offset: 0x00040BAC
		public void SetColArray(CT_Col[] colArray)
		{
			this.colField = new List<CT_Col>(colArray);
		}

		// Token: 0x04000E81 RID: 3713
		private List<CT_Col> colField = new List<CT_Col>();
	}
}

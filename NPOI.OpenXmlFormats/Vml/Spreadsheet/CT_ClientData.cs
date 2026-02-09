using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml.Spreadsheet
{
	// Token: 0x020005FC RID: 1532
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:excel")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:excel", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ClientData
	{
		// Token: 0x06003E01 RID: 15873 RVA: 0x00090B00 File Offset: 0x0008ED00
		public CT_ClientData()
		{
			this.rowField = new List<int>();
			this.columnField = new List<int>();
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x00090B20 File Offset: 0x0008ED20
		public static CT_ClientData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ClientData ct_ClientData = new CT_ClientData();
			if (node.Attributes["ObjectType"] != null)
			{
				ct_ClientData.ObjectType = (ST_ObjectType)Enum.Parse(typeof(ST_ObjectType), node.Attributes["ObjectType"].Value);
			}
			ct_ClientData.column = new List<int>();
			ct_ClientData.row = new List<int>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "Anchor")
				{
					ct_ClientData.anchor = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "AutoFill")
				{
					ct_ClientData.autoFill = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "Visible")
				{
					ct_ClientData.visible = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "MoveWithCells")
				{
					ct_ClientData.moveWithCells = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "SizeWithCells")
				{
					ct_ClientData.sizeWithCells = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(xmlNode.InnerText);
				}
				else if (xmlNode.LocalName == "Column")
				{
					ct_ClientData.column.Add(int.Parse(xmlNode.InnerText));
				}
				else if (xmlNode.LocalName == "Row")
				{
					ct_ClientData.row.Add(int.Parse(xmlNode.InnerText));
				}
			}
			return ct_ClientData;
		}

		// Token: 0x06003E03 RID: 15875 RVA: 0x00090CF8 File Offset: 0x0008EEF8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<x:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "ObjectType", this.ObjectType.ToString());
			sw.Write(">");
			if (this.moveWithCells == ST_TrueFalseBlank.t || this.moveWithCells == ST_TrueFalseBlank.@true)
			{
				sw.Write(string.Format("<x:MoveWithCells/>", this.moveWithCells));
			}
			if (this.sizeWithCells == ST_TrueFalseBlank.t || this.sizeWithCells == ST_TrueFalseBlank.@true)
			{
				sw.Write(string.Format("<x:SizeWithCells/>", this.sizeWithCells));
			}
			if (this.anchor != null)
			{
				sw.Write(string.Format("<x:Anchor>{0}</x:Anchor>", this.anchor));
			}
			if (this.autoFill != ST_TrueFalseBlank.NONE)
			{
				sw.Write(string.Format("<x:AutoFill>{0}</x:AutoFill>", this.autoFill));
			}
			if (this.visible != ST_TrueFalseBlank.NONE)
			{
				sw.Write(string.Format("<x:Visible>{0}</x:Visible>", this.visible));
			}
			if (this.row != null)
			{
				foreach (int num in this.row)
				{
					sw.Write(string.Format("<x:Row>{0}</x:Row>", num));
				}
			}
			if (this.column != null)
			{
				foreach (int num2 in this.column)
				{
					sw.Write(string.Format("<x:Column>{0}</x:Column>", num2));
				}
			}
			sw.Write(string.Format("</x:{0}>", nodeName));
		}

		// Token: 0x06003E04 RID: 15876 RVA: 0x00090EC4 File Offset: 0x0008F0C4
		public void AddNewRow(int rowNum)
		{
			if (this.rowField != null)
			{
				this.rowField.Add(rowNum);
			}
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x00090EDA File Offset: 0x0008F0DA
		public void AddNewColumn(int columnNum)
		{
			if (this.columnField != null)
			{
				this.columnField.Add(columnNum);
			}
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x00090EF0 File Offset: 0x0008F0F0
		public void AddNewMoveWithCells()
		{
			this.moveWithCellsField = ST_TrueFalseBlank.t;
			this.moveWithCellsFieldSpecified = true;
		}

		// Token: 0x06003E07 RID: 15879 RVA: 0x00090F00 File Offset: 0x0008F100
		public void AddNewSizeWithCells()
		{
			this.sizeWithCellsField = ST_TrueFalseBlank.t;
			this.sizeWithCellsFieldSpecified = true;
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x00090F10 File Offset: 0x0008F110
		// (set) Token: 0x06003E09 RID: 15881 RVA: 0x00090F18 File Offset: 0x0008F118
		[XmlElement(ElementName = "Anchor")]
		public string anchor
		{
			get
			{
				return this.anchorField;
			}
			set
			{
				this.anchorField = value;
			}
		}

		// Token: 0x06003E0A RID: 15882 RVA: 0x00090F21 File Offset: 0x0008F121
		public void AddNewAnchor(string name)
		{
			this.anchorField = name;
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x00090F2A File Offset: 0x0008F12A
		public void AddNewAutoFill(ST_TrueFalseBlank value)
		{
			this.autoFillField = value;
			this.autoFillFieldSpecified = true;
		}

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x06003E0C RID: 15884 RVA: 0x00090F3A File Offset: 0x0008F13A
		// (set) Token: 0x06003E0D RID: 15885 RVA: 0x00090F42 File Offset: 0x0008F142
		[XmlElement(ElementName = "AutoFill")]
		[DefaultValue(ST_TrueFalseBlank.NONE)]
		public ST_TrueFalseBlank autoFill
		{
			get
			{
				return this.autoFillField;
			}
			set
			{
				this.autoFillField = value;
			}
		}

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x06003E0E RID: 15886 RVA: 0x00090F4B File Offset: 0x0008F14B
		// (set) Token: 0x06003E0F RID: 15887 RVA: 0x00090F53 File Offset: 0x0008F153
		[XmlIgnore]
		public bool autoFillSpecified
		{
			get
			{
				return this.autoFillFieldSpecified;
			}
			set
			{
				this.autoFillFieldSpecified = value;
			}
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x06003E10 RID: 15888 RVA: 0x00090F5C File Offset: 0x0008F15C
		// (set) Token: 0x06003E11 RID: 15889 RVA: 0x00090F64 File Offset: 0x0008F164
		[XmlElement(ElementName = "Visible")]
		[DefaultValue(ST_TrueFalseBlank.NONE)]
		public ST_TrueFalseBlank visible
		{
			get
			{
				return this.visibleField;
			}
			set
			{
				this.visibleField = value;
			}
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x06003E12 RID: 15890 RVA: 0x00090F6D File Offset: 0x0008F16D
		// (set) Token: 0x06003E13 RID: 15891 RVA: 0x00090F75 File Offset: 0x0008F175
		[XmlIgnore]
		public bool visibleSpecified
		{
			get
			{
				return this.visibleFieldSpecified;
			}
			set
			{
				this.visibleFieldSpecified = value;
			}
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x06003E14 RID: 15892 RVA: 0x00090F7E File Offset: 0x0008F17E
		// (set) Token: 0x06003E15 RID: 15893 RVA: 0x00090F86 File Offset: 0x0008F186
		[XmlElement(ElementName = "MoveWithCells")]
		[DefaultValue(ST_TrueFalseBlank.NONE)]
		public ST_TrueFalseBlank moveWithCells
		{
			get
			{
				return this.moveWithCellsField;
			}
			set
			{
				this.moveWithCellsField = value;
			}
		}

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x00090F8F File Offset: 0x0008F18F
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x00090F97 File Offset: 0x0008F197
		[XmlIgnore]
		public bool moveWithCellsSpecified
		{
			get
			{
				return this.moveWithCellsFieldSpecified;
			}
			set
			{
				this.moveWithCellsFieldSpecified = value;
			}
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x00090FA0 File Offset: 0x0008F1A0
		public int SizeOfMoveWithCellsArray()
		{
			if (!this.moveWithCellsSpecified)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x00090FAD File Offset: 0x0008F1AD
		public int SizeOfSizeWithCellsArray()
		{
			if (!this.sizeWithCellsFieldSpecified)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x00090FBA File Offset: 0x0008F1BA
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x00090FC2 File Offset: 0x0008F1C2
		[XmlElement(ElementName = "SizeWithCells")]
		[DefaultValue(ST_TrueFalseBlank.NONE)]
		public ST_TrueFalseBlank sizeWithCells
		{
			get
			{
				return this.sizeWithCellsField;
			}
			set
			{
				this.sizeWithCellsField = value;
			}
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x00090FCB File Offset: 0x0008F1CB
		// (set) Token: 0x06003E1D RID: 15901 RVA: 0x00090FD3 File Offset: 0x0008F1D3
		[XmlIgnore]
		public bool sizeWithCellsSpecified
		{
			get
			{
				return this.sizeWithCellsFieldSpecified;
			}
			set
			{
				this.sizeWithCellsFieldSpecified = value;
			}
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x00090FDC File Offset: 0x0008F1DC
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x00090FE4 File Offset: 0x0008F1E4
		[XmlElement(ElementName = "Column")]
		public List<int> column
		{
			get
			{
				return this.columnField;
			}
			set
			{
				this.columnField = value;
			}
		}

		// Token: 0x06003E20 RID: 15904 RVA: 0x00090FED File Offset: 0x0008F1ED
		public int GetColumnArray(int index)
		{
			return this.columnField[index];
		}

		// Token: 0x06003E21 RID: 15905 RVA: 0x00090FFB File Offset: 0x0008F1FB
		public void SetColumnArray(int index, int value)
		{
			this.columnField[index] = value;
		}

		// Token: 0x06003E22 RID: 15906 RVA: 0x0009100A File Offset: 0x0008F20A
		public void SetRowArray(int index, int value)
		{
			this.rowField[index] = value;
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x00091019 File Offset: 0x0008F219
		public void SetAnchorArray(int index, string value)
		{
			this.AddNewAnchor(value);
		}

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x00091022 File Offset: 0x0008F222
		// (set) Token: 0x06003E25 RID: 15909 RVA: 0x0009102A File Offset: 0x0008F22A
		[XmlElement(ElementName = "Row")]
		public List<int> row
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

		// Token: 0x06003E26 RID: 15910 RVA: 0x00091033 File Offset: 0x0008F233
		public int GetRowArray(int index)
		{
			return this.rowField[index];
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x06003E27 RID: 15911 RVA: 0x00091041 File Offset: 0x0008F241
		// (set) Token: 0x06003E28 RID: 15912 RVA: 0x00091049 File Offset: 0x0008F249
		[XmlAttribute]
		public ST_ObjectType ObjectType
		{
			get
			{
				return this.objectTypeField;
			}
			set
			{
				this.objectTypeField = value;
			}
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x00091052 File Offset: 0x0008F252
		public string GetAnchorArray(int p)
		{
			return this.anchor;
		}

		// Token: 0x0400273F RID: 10047
		private ST_ObjectType objectTypeField;

		// Token: 0x04002740 RID: 10048
		private string anchorField;

		// Token: 0x04002741 RID: 10049
		private ST_TrueFalseBlank autoFillField;

		// Token: 0x04002742 RID: 10050
		private bool autoFillFieldSpecified;

		// Token: 0x04002743 RID: 10051
		private ST_TrueFalseBlank visibleField;

		// Token: 0x04002744 RID: 10052
		private bool visibleFieldSpecified;

		// Token: 0x04002745 RID: 10053
		private ST_TrueFalseBlank moveWithCellsField;

		// Token: 0x04002746 RID: 10054
		private bool moveWithCellsFieldSpecified;

		// Token: 0x04002747 RID: 10055
		private ST_TrueFalseBlank sizeWithCellsField;

		// Token: 0x04002748 RID: 10056
		private bool sizeWithCellsFieldSpecified;

		// Token: 0x04002749 RID: 10057
		private List<int> columnField;

		// Token: 0x0400274A RID: 10058
		private List<int> rowField;
	}
}

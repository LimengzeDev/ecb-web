using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200056F RID: 1391
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot("MapInfo", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MapInfo
	{
		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06003745 RID: 14149 RVA: 0x00086B1C File Offset: 0x00084D1C
		// (set) Token: 0x06003746 RID: 14150 RVA: 0x00086B24 File Offset: 0x00084D24
		[XmlElement("Schema")]
		public List<CT_Schema> Schema
		{
			get
			{
				return this.schemaField;
			}
			set
			{
				this.schemaField = value;
			}
		}

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x00086B2D File Offset: 0x00084D2D
		// (set) Token: 0x06003748 RID: 14152 RVA: 0x00086B35 File Offset: 0x00084D35
		[XmlElement("Map")]
		public List<CT_Map> Map
		{
			get
			{
				return this.mapField;
			}
			set
			{
				this.mapField = value;
			}
		}

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x00086B3E File Offset: 0x00084D3E
		// (set) Token: 0x0600374A RID: 14154 RVA: 0x00086B46 File Offset: 0x00084D46
		[XmlAttribute]
		public string SelectionNamespaces
		{
			get
			{
				return this.selectionNamespacesField;
			}
			set
			{
				this.selectionNamespacesField = value;
			}
		}

		// Token: 0x0400231D RID: 8989
		private List<CT_Schema> schemaField = new List<CT_Schema>();

		// Token: 0x0400231E RID: 8990
		private List<CT_Map> mapField = new List<CT_Map>();

		// Token: 0x0400231F RID: 8991
		private string selectionNamespacesField = string.Empty;
	}
}

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000571 RID: 1393
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Map
	{
		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x06003757 RID: 14167 RVA: 0x00086BEB File Offset: 0x00084DEB
		// (set) Token: 0x06003758 RID: 14168 RVA: 0x00086BF3 File Offset: 0x00084DF3
		[XmlElement]
		public CT_DataBinding DataBinding
		{
			get
			{
				return this.dataBindingField;
			}
			set
			{
				this.dataBindingField = value;
			}
		}

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x06003759 RID: 14169 RVA: 0x00086BFC File Offset: 0x00084DFC
		[XmlIgnore]
		public bool DataBindingSpecified
		{
			get
			{
				return null != this.dataBindingField;
			}
		}

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x0600375A RID: 14170 RVA: 0x00086C0A File Offset: 0x00084E0A
		// (set) Token: 0x0600375B RID: 14171 RVA: 0x00086C12 File Offset: 0x00084E12
		[XmlAttribute]
		public uint ID
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x00086C1B File Offset: 0x00084E1B
		// (set) Token: 0x0600375D RID: 14173 RVA: 0x00086C23 File Offset: 0x00084E23
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x0600375E RID: 14174 RVA: 0x00086C2C File Offset: 0x00084E2C
		// (set) Token: 0x0600375F RID: 14175 RVA: 0x00086C34 File Offset: 0x00084E34
		[XmlAttribute]
		public string RootElement
		{
			get
			{
				return this.rootElementField;
			}
			set
			{
				this.rootElementField = value;
			}
		}

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06003760 RID: 14176 RVA: 0x00086C3D File Offset: 0x00084E3D
		// (set) Token: 0x06003761 RID: 14177 RVA: 0x00086C45 File Offset: 0x00084E45
		[XmlAttribute]
		public string SchemaID
		{
			get
			{
				return this.schemaIDField;
			}
			set
			{
				this.schemaIDField = value;
			}
		}

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x06003762 RID: 14178 RVA: 0x00086C4E File Offset: 0x00084E4E
		// (set) Token: 0x06003763 RID: 14179 RVA: 0x00086C56 File Offset: 0x00084E56
		[XmlAttribute]
		public bool ShowImportExportValidationErrors
		{
			get
			{
				return this.showImportExportValidationErrorsField;
			}
			set
			{
				this.showImportExportValidationErrorsField = value;
			}
		}

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x06003764 RID: 14180 RVA: 0x00086C5F File Offset: 0x00084E5F
		// (set) Token: 0x06003765 RID: 14181 RVA: 0x00086C67 File Offset: 0x00084E67
		[XmlAttribute]
		public bool AutoFit
		{
			get
			{
				return this.autoFitField;
			}
			set
			{
				this.autoFitField = value;
			}
		}

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x06003766 RID: 14182 RVA: 0x00086C70 File Offset: 0x00084E70
		// (set) Token: 0x06003767 RID: 14183 RVA: 0x00086C78 File Offset: 0x00084E78
		[XmlAttribute]
		public bool Append
		{
			get
			{
				return this.appendField;
			}
			set
			{
				this.appendField = value;
			}
		}

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x06003768 RID: 14184 RVA: 0x00086C81 File Offset: 0x00084E81
		// (set) Token: 0x06003769 RID: 14185 RVA: 0x00086C89 File Offset: 0x00084E89
		[XmlAttribute]
		public bool PreserveSortAFLayout
		{
			get
			{
				return this.preserveSortAFLayoutField;
			}
			set
			{
				this.preserveSortAFLayoutField = value;
			}
		}

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x00086C92 File Offset: 0x00084E92
		// (set) Token: 0x0600376B RID: 14187 RVA: 0x00086C9A File Offset: 0x00084E9A
		[XmlAttribute]
		public bool PreserveFormat
		{
			get
			{
				return this.preserveFormatField;
			}
			set
			{
				this.preserveFormatField = value;
			}
		}

		// Token: 0x04002325 RID: 8997
		private CT_DataBinding dataBindingField;

		// Token: 0x04002326 RID: 8998
		private uint idField;

		// Token: 0x04002327 RID: 8999
		private string nameField;

		// Token: 0x04002328 RID: 9000
		private string rootElementField;

		// Token: 0x04002329 RID: 9001
		private string schemaIDField;

		// Token: 0x0400232A RID: 9002
		private bool showImportExportValidationErrorsField;

		// Token: 0x0400232B RID: 9003
		private bool autoFitField;

		// Token: 0x0400232C RID: 9004
		private bool appendField;

		// Token: 0x0400232D RID: 9005
		private bool preserveSortAFLayoutField;

		// Token: 0x0400232E RID: 9006
		private bool preserveFormatField;
	}
}

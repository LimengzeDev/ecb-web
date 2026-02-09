using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000572 RID: 1394
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DataBinding
	{
		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x0600376D RID: 14189 RVA: 0x00086CAB File Offset: 0x00084EAB
		// (set) Token: 0x0600376E RID: 14190 RVA: 0x00086CB3 File Offset: 0x00084EB3
		[XmlAnyElement]
		public XmlElement Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x0600376F RID: 14191 RVA: 0x00086CBC File Offset: 0x00084EBC
		// (set) Token: 0x06003770 RID: 14192 RVA: 0x00086CC4 File Offset: 0x00084EC4
		[XmlAttribute]
		public string DataBindingName
		{
			get
			{
				return this.dataBindingNameField;
			}
			set
			{
				this.dataBindingNameField = value;
			}
		}

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06003771 RID: 14193 RVA: 0x00086CCD File Offset: 0x00084ECD
		[XmlIgnore]
		public bool outlineSpecified
		{
			get
			{
				return null != this.dataBindingNameField;
			}
		}

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06003772 RID: 14194 RVA: 0x00086CDB File Offset: 0x00084EDB
		// (set) Token: 0x06003773 RID: 14195 RVA: 0x00086CF7 File Offset: 0x00084EF7
		[XmlAttribute]
		public bool FileBinding
		{
			get
			{
				return this.fileBindingField != null && this.fileBindingField.Value;
			}
			set
			{
				this.fileBindingField = new bool?(value);
			}
		}

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x06003774 RID: 14196 RVA: 0x00086D05 File Offset: 0x00084F05
		[XmlIgnore]
		public bool FileBindingSpecified
		{
			get
			{
				return this.fileBindingField != null;
			}
		}

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06003775 RID: 14197 RVA: 0x00086D12 File Offset: 0x00084F12
		// (set) Token: 0x06003776 RID: 14198 RVA: 0x00086D2E File Offset: 0x00084F2E
		[XmlAttribute]
		public uint ConnectionID
		{
			get
			{
				if (this.connectionIDField != null)
				{
					return this.connectionIDField.Value;
				}
				return 0U;
			}
			set
			{
				this.connectionIDField = new uint?(value);
			}
		}

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x06003777 RID: 14199 RVA: 0x00086D3C File Offset: 0x00084F3C
		[XmlIgnore]
		public bool ConnectionIDSpecified
		{
			get
			{
				return this.connectionIDField != null;
			}
		}

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x06003778 RID: 14200 RVA: 0x00086D49 File Offset: 0x00084F49
		// (set) Token: 0x06003779 RID: 14201 RVA: 0x00086D51 File Offset: 0x00084F51
		[XmlAttribute]
		public string FileBindingName
		{
			get
			{
				return this.fileBindingNameField;
			}
			set
			{
				this.fileBindingNameField = value;
			}
		}

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x0600377A RID: 14202 RVA: 0x00086D5A File Offset: 0x00084F5A
		[XmlIgnore]
		public bool FileBindingNameSpecified
		{
			get
			{
				return null != this.fileBindingNameField;
			}
		}

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x0600377B RID: 14203 RVA: 0x00086D68 File Offset: 0x00084F68
		// (set) Token: 0x0600377C RID: 14204 RVA: 0x00086D70 File Offset: 0x00084F70
		[XmlAttribute]
		public uint DataBindingLoadMode
		{
			get
			{
				return this.dataBindingLoadModeField;
			}
			set
			{
				this.dataBindingLoadModeField = value;
			}
		}

		// Token: 0x0400232F RID: 9007
		private XmlElement anyField;

		// Token: 0x04002330 RID: 9008
		private string dataBindingNameField;

		// Token: 0x04002331 RID: 9009
		private bool? fileBindingField = null;

		// Token: 0x04002332 RID: 9010
		private uint? connectionIDField = null;

		// Token: 0x04002333 RID: 9011
		private string fileBindingNameField;

		// Token: 0x04002334 RID: 9012
		private uint dataBindingLoadModeField;
	}
}

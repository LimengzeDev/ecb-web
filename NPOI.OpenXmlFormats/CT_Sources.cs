using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200048A RID: 1162
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Sources
	{
		// Token: 0x06002DD2 RID: 11730 RVA: 0x000772C0 File Offset: 0x000754C0
		public CT_Sources()
		{
			this.sourceField = new List<CT_SourceType>();
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x000772D3 File Offset: 0x000754D3
		// (set) Token: 0x06002DD4 RID: 11732 RVA: 0x000772DB File Offset: 0x000754DB
		[XmlElement("Source")]
		public List<CT_SourceType> Source
		{
			get
			{
				return this.sourceField;
			}
			set
			{
				this.sourceField = value;
			}
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x000772E4 File Offset: 0x000754E4
		// (set) Token: 0x06002DD6 RID: 11734 RVA: 0x000772EC File Offset: 0x000754EC
		[XmlAttribute]
		public string SelectedStyle
		{
			get
			{
				return this.selectedStyleField;
			}
			set
			{
				this.selectedStyleField = value;
			}
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06002DD7 RID: 11735 RVA: 0x000772F5 File Offset: 0x000754F5
		// (set) Token: 0x06002DD8 RID: 11736 RVA: 0x000772FD File Offset: 0x000754FD
		[XmlAttribute]
		public string StyleName
		{
			get
			{
				return this.styleNameField;
			}
			set
			{
				this.styleNameField = value;
			}
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06002DD9 RID: 11737 RVA: 0x00077306 File Offset: 0x00075506
		// (set) Token: 0x06002DDA RID: 11738 RVA: 0x0007730E File Offset: 0x0007550E
		[XmlAttribute]
		public string URI
		{
			get
			{
				return this.uRIField;
			}
			set
			{
				this.uRIField = value;
			}
		}

		// Token: 0x04001D32 RID: 7474
		private List<CT_SourceType> sourceField;

		// Token: 0x04001D33 RID: 7475
		private string selectedStyleField;

		// Token: 0x04001D34 RID: 7476
		private string styleNameField;

		// Token: 0x04001D35 RID: 7477
		private string uRIField;
	}
}

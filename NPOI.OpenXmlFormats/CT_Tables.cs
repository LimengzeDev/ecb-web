using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200055B RID: 1371
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Tables
	{
		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x0600367A RID: 13946 RVA: 0x000862EF File Offset: 0x000844EF
		// (set) Token: 0x0600367B RID: 13947 RVA: 0x000862F7 File Offset: 0x000844F7
		[XmlElement("s", typeof(CT_XStringElement))]
		[XmlElement("m", typeof(CT_TableMissing))]
		[XmlElement("x", typeof(CT_Index))]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x0600367C RID: 13948 RVA: 0x00086300 File Offset: 0x00084500
		// (set) Token: 0x0600367D RID: 13949 RVA: 0x00086308 File Offset: 0x00084508
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x0600367E RID: 13950 RVA: 0x00086311 File Offset: 0x00084511
		// (set) Token: 0x0600367F RID: 13951 RVA: 0x00086319 File Offset: 0x00084519
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x0400229A RID: 8858
		private List<object> itemsField;

		// Token: 0x0400229B RID: 8859
		private uint countField;

		// Token: 0x0400229C RID: 8860
		private bool countFieldSpecified;
	}
}

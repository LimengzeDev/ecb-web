using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000559 RID: 1369
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_OlapPr
	{
		// Token: 0x06003648 RID: 13896 RVA: 0x000860C2 File Offset: 0x000842C2
		public CT_OlapPr()
		{
			this.localField = false;
			this.localRefreshField = true;
			this.sendLocaleField = false;
			this.serverFillField = true;
			this.serverNumberFormatField = true;
			this.serverFontField = true;
			this.serverFontColorField = true;
		}

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06003649 RID: 13897 RVA: 0x000860FB File Offset: 0x000842FB
		// (set) Token: 0x0600364A RID: 13898 RVA: 0x00086103 File Offset: 0x00084303
		[XmlAttribute]
		[DefaultValue(false)]
		public bool local
		{
			get
			{
				return this.localField;
			}
			set
			{
				this.localField = value;
			}
		}

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x0600364B RID: 13899 RVA: 0x0008610C File Offset: 0x0008430C
		// (set) Token: 0x0600364C RID: 13900 RVA: 0x00086114 File Offset: 0x00084314
		[XmlAttribute]
		public string localConnection
		{
			get
			{
				return this.localConnectionField;
			}
			set
			{
				this.localConnectionField = value;
			}
		}

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600364D RID: 13901 RVA: 0x0008611D File Offset: 0x0008431D
		// (set) Token: 0x0600364E RID: 13902 RVA: 0x00086125 File Offset: 0x00084325
		[DefaultValue(true)]
		[XmlAttribute]
		public bool localRefresh
		{
			get
			{
				return this.localRefreshField;
			}
			set
			{
				this.localRefreshField = value;
			}
		}

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x0600364F RID: 13903 RVA: 0x0008612E File Offset: 0x0008432E
		// (set) Token: 0x06003650 RID: 13904 RVA: 0x00086136 File Offset: 0x00084336
		[XmlAttribute]
		[DefaultValue(false)]
		public bool sendLocale
		{
			get
			{
				return this.sendLocaleField;
			}
			set
			{
				this.sendLocaleField = value;
			}
		}

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06003651 RID: 13905 RVA: 0x0008613F File Offset: 0x0008433F
		// (set) Token: 0x06003652 RID: 13906 RVA: 0x00086147 File Offset: 0x00084347
		[XmlAttribute]
		public uint rowDrillCount
		{
			get
			{
				return this.rowDrillCountField;
			}
			set
			{
				this.rowDrillCountField = value;
			}
		}

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06003653 RID: 13907 RVA: 0x00086150 File Offset: 0x00084350
		// (set) Token: 0x06003654 RID: 13908 RVA: 0x00086158 File Offset: 0x00084358
		[XmlIgnore]
		public bool rowDrillCountSpecified
		{
			get
			{
				return this.rowDrillCountFieldSpecified;
			}
			set
			{
				this.rowDrillCountFieldSpecified = value;
			}
		}

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06003655 RID: 13909 RVA: 0x00086161 File Offset: 0x00084361
		// (set) Token: 0x06003656 RID: 13910 RVA: 0x00086169 File Offset: 0x00084369
		[DefaultValue(true)]
		[XmlAttribute]
		public bool serverFill
		{
			get
			{
				return this.serverFillField;
			}
			set
			{
				this.serverFillField = value;
			}
		}

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06003657 RID: 13911 RVA: 0x00086172 File Offset: 0x00084372
		// (set) Token: 0x06003658 RID: 13912 RVA: 0x0008617A File Offset: 0x0008437A
		[XmlAttribute]
		[DefaultValue(true)]
		public bool serverNumberFormat
		{
			get
			{
				return this.serverNumberFormatField;
			}
			set
			{
				this.serverNumberFormatField = value;
			}
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x00086183 File Offset: 0x00084383
		// (set) Token: 0x0600365A RID: 13914 RVA: 0x0008618B File Offset: 0x0008438B
		[XmlAttribute]
		[DefaultValue(true)]
		public bool serverFont
		{
			get
			{
				return this.serverFontField;
			}
			set
			{
				this.serverFontField = value;
			}
		}

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600365B RID: 13915 RVA: 0x00086194 File Offset: 0x00084394
		// (set) Token: 0x0600365C RID: 13916 RVA: 0x0008619C File Offset: 0x0008439C
		[DefaultValue(true)]
		[XmlAttribute]
		public bool serverFontColor
		{
			get
			{
				return this.serverFontColorField;
			}
			set
			{
				this.serverFontColorField = value;
			}
		}

		// Token: 0x04002282 RID: 8834
		private bool localField;

		// Token: 0x04002283 RID: 8835
		private string localConnectionField;

		// Token: 0x04002284 RID: 8836
		private bool localRefreshField;

		// Token: 0x04002285 RID: 8837
		private bool sendLocaleField;

		// Token: 0x04002286 RID: 8838
		private uint rowDrillCountField;

		// Token: 0x04002287 RID: 8839
		private bool rowDrillCountFieldSpecified;

		// Token: 0x04002288 RID: 8840
		private bool serverFillField;

		// Token: 0x04002289 RID: 8841
		private bool serverNumberFormatField;

		// Token: 0x0400228A RID: 8842
		private bool serverFontField;

		// Token: 0x0400228B RID: 8843
		private bool serverFontColorField;
	}
}

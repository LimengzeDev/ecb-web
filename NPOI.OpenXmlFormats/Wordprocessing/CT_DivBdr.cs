using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000363 RID: 867
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DivBdr
	{
		// Token: 0x0600235B RID: 9051 RVA: 0x0005AC44 File Offset: 0x00058E44
		public CT_DivBdr()
		{
			this.rightField = new CT_Border();
			this.bottomField = new CT_Border();
			this.leftField = new CT_Border();
			this.topField = new CT_Border();
		}

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x0005AC78 File Offset: 0x00058E78
		// (set) Token: 0x0600235D RID: 9053 RVA: 0x0005AC80 File Offset: 0x00058E80
		[XmlElement(Order = 0)]
		public CT_Border top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x0600235E RID: 9054 RVA: 0x0005AC89 File Offset: 0x00058E89
		// (set) Token: 0x0600235F RID: 9055 RVA: 0x0005AC91 File Offset: 0x00058E91
		[XmlElement(Order = 1)]
		public CT_Border left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x0005AC9A File Offset: 0x00058E9A
		// (set) Token: 0x06002361 RID: 9057 RVA: 0x0005ACA2 File Offset: 0x00058EA2
		[XmlElement(Order = 2)]
		public CT_Border bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06002362 RID: 9058 RVA: 0x0005ACAB File Offset: 0x00058EAB
		// (set) Token: 0x06002363 RID: 9059 RVA: 0x0005ACB3 File Offset: 0x00058EB3
		[XmlElement(Order = 3)]
		public CT_Border right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x0400143A RID: 5178
		private CT_Border topField;

		// Token: 0x0400143B RID: 5179
		private CT_Border leftField;

		// Token: 0x0400143C RID: 5180
		private CT_Border bottomField;

		// Token: 0x0400143D RID: 5181
		private CT_Border rightField;
	}
}

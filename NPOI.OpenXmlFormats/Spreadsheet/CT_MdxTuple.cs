using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000543 RID: 1347
	public class CT_MdxTuple
	{
		// Token: 0x0600358A RID: 13706 RVA: 0x0008573B File Offset: 0x0008393B
		public CT_MdxTuple()
		{
			this.nField = new List<CT_MetadataStringIndex>();
			this.cField = 0U;
			this.iField = false;
			this.uField = false;
			this.stField = false;
			this.bField = false;
		}

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x0600358B RID: 13707 RVA: 0x00085771 File Offset: 0x00083971
		// (set) Token: 0x0600358C RID: 13708 RVA: 0x00085779 File Offset: 0x00083979
		public List<CT_MetadataStringIndex> n
		{
			get
			{
				return this.nField;
			}
			set
			{
				this.nField = value;
			}
		}

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x0600358D RID: 13709 RVA: 0x00085782 File Offset: 0x00083982
		// (set) Token: 0x0600358E RID: 13710 RVA: 0x0008578A File Offset: 0x0008398A
		[DefaultValue(typeof(uint), "0")]
		public uint c
		{
			get
			{
				return this.cField;
			}
			set
			{
				this.cField = value;
			}
		}

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x0600358F RID: 13711 RVA: 0x00085793 File Offset: 0x00083993
		// (set) Token: 0x06003590 RID: 13712 RVA: 0x0008579B File Offset: 0x0008399B
		public string ct
		{
			get
			{
				return this.ctField;
			}
			set
			{
				this.ctField = value;
			}
		}

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06003591 RID: 13713 RVA: 0x000857A4 File Offset: 0x000839A4
		// (set) Token: 0x06003592 RID: 13714 RVA: 0x000857AC File Offset: 0x000839AC
		public uint si
		{
			get
			{
				return this.siField;
			}
			set
			{
				this.siField = value;
			}
		}

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06003593 RID: 13715 RVA: 0x000857B5 File Offset: 0x000839B5
		// (set) Token: 0x06003594 RID: 13716 RVA: 0x000857BD File Offset: 0x000839BD
		[XmlIgnore]
		public bool siSpecified
		{
			get
			{
				return this.siFieldSpecified;
			}
			set
			{
				this.siFieldSpecified = value;
			}
		}

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06003595 RID: 13717 RVA: 0x000857C6 File Offset: 0x000839C6
		// (set) Token: 0x06003596 RID: 13718 RVA: 0x000857CE File Offset: 0x000839CE
		public uint fi
		{
			get
			{
				return this.fiField;
			}
			set
			{
				this.fiField = value;
			}
		}

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06003597 RID: 13719 RVA: 0x000857D7 File Offset: 0x000839D7
		// (set) Token: 0x06003598 RID: 13720 RVA: 0x000857DF File Offset: 0x000839DF
		[XmlIgnore]
		public bool fiSpecified
		{
			get
			{
				return this.fiFieldSpecified;
			}
			set
			{
				this.fiFieldSpecified = value;
			}
		}

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x06003599 RID: 13721 RVA: 0x000857E8 File Offset: 0x000839E8
		// (set) Token: 0x0600359A RID: 13722 RVA: 0x000857F0 File Offset: 0x000839F0
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] bc
		{
			get
			{
				return this.bcField;
			}
			set
			{
				this.bcField = value;
			}
		}

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x0600359B RID: 13723 RVA: 0x000857F9 File Offset: 0x000839F9
		// (set) Token: 0x0600359C RID: 13724 RVA: 0x00085801 File Offset: 0x00083A01
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] fc
		{
			get
			{
				return this.fcField;
			}
			set
			{
				this.fcField = value;
			}
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x0600359D RID: 13725 RVA: 0x0008580A File Offset: 0x00083A0A
		// (set) Token: 0x0600359E RID: 13726 RVA: 0x00085812 File Offset: 0x00083A12
		[DefaultValue(false)]
		public bool i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x0600359F RID: 13727 RVA: 0x0008581B File Offset: 0x00083A1B
		// (set) Token: 0x060035A0 RID: 13728 RVA: 0x00085823 File Offset: 0x00083A23
		[DefaultValue(false)]
		public bool u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
			}
		}

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x060035A1 RID: 13729 RVA: 0x0008582C File Offset: 0x00083A2C
		// (set) Token: 0x060035A2 RID: 13730 RVA: 0x00085834 File Offset: 0x00083A34
		[DefaultValue(false)]
		public bool st
		{
			get
			{
				return this.stField;
			}
			set
			{
				this.stField = value;
			}
		}

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x060035A3 RID: 13731 RVA: 0x0008583D File Offset: 0x00083A3D
		// (set) Token: 0x060035A4 RID: 13732 RVA: 0x00085845 File Offset: 0x00083A45
		[DefaultValue(false)]
		public bool b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x040021E9 RID: 8681
		private List<CT_MetadataStringIndex> nField;

		// Token: 0x040021EA RID: 8682
		private uint cField;

		// Token: 0x040021EB RID: 8683
		private string ctField;

		// Token: 0x040021EC RID: 8684
		private uint siField;

		// Token: 0x040021ED RID: 8685
		private bool siFieldSpecified;

		// Token: 0x040021EE RID: 8686
		private uint fiField;

		// Token: 0x040021EF RID: 8687
		private bool fiFieldSpecified;

		// Token: 0x040021F0 RID: 8688
		private byte[] bcField;

		// Token: 0x040021F1 RID: 8689
		private byte[] fcField;

		// Token: 0x040021F2 RID: 8690
		private bool iField;

		// Token: 0x040021F3 RID: 8691
		private bool uField;

		// Token: 0x040021F4 RID: 8692
		private bool stField;

		// Token: 0x040021F5 RID: 8693
		private bool bField;
	}
}

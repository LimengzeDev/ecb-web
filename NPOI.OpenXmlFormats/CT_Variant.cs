using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200047E RID: 1150
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Variant
	{
		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x00076CCE File Offset: 0x00074ECE
		// (set) Token: 0x06002D83 RID: 11651 RVA: 0x00076CD6 File Offset: 0x00074ED6
		[XmlElement]
		public short i2
		{
			get
			{
				return this.i2Field;
			}
			set
			{
				this.i2Field = value;
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x00076CDF File Offset: 0x00074EDF
		// (set) Token: 0x06002D85 RID: 11653 RVA: 0x00076CE7 File Offset: 0x00074EE7
		[XmlIgnore]
		public bool i2Specified
		{
			get
			{
				return this.i2SpecifiedField;
			}
			set
			{
				this.i2SpecifiedField = value;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x00076CF0 File Offset: 0x00074EF0
		// (set) Token: 0x06002D87 RID: 11655 RVA: 0x00076CF8 File Offset: 0x00074EF8
		[XmlElement]
		public int i4
		{
			get
			{
				return this.i4Field;
			}
			set
			{
				this.i4Field = value;
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x00076D01 File Offset: 0x00074F01
		// (set) Token: 0x06002D89 RID: 11657 RVA: 0x00076D09 File Offset: 0x00074F09
		[XmlIgnore]
		public bool i4Specified
		{
			get
			{
				return this.i4SpecifiedField;
			}
			set
			{
				this.i4SpecifiedField = value;
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06002D8A RID: 11658 RVA: 0x00076D12 File Offset: 0x00074F12
		// (set) Token: 0x06002D8B RID: 11659 RVA: 0x00076D1A File Offset: 0x00074F1A
		[XmlElement]
		public long i8
		{
			get
			{
				return this.i8Field;
			}
			set
			{
				this.i8Field = value;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06002D8C RID: 11660 RVA: 0x00076D23 File Offset: 0x00074F23
		// (set) Token: 0x06002D8D RID: 11661 RVA: 0x00076D2B File Offset: 0x00074F2B
		[XmlIgnore]
		public bool i8Specified
		{
			get
			{
				return this.i8SpecifiedField;
			}
			set
			{
				this.i8SpecifiedField = value;
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x00076D34 File Offset: 0x00074F34
		// (set) Token: 0x06002D8F RID: 11663 RVA: 0x00076D3C File Offset: 0x00074F3C
		[XmlElement]
		public string lpstr
		{
			get
			{
				return this.lpstrField;
			}
			set
			{
				this.lpstrField = value;
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x00076D45 File Offset: 0x00074F45
		// (set) Token: 0x06002D91 RID: 11665 RVA: 0x00076D4D File Offset: 0x00074F4D
		[XmlElement]
		public string lpwstr
		{
			get
			{
				return this.lpwstrField;
			}
			set
			{
				this.lpwstrField = value;
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06002D92 RID: 11666 RVA: 0x00076D56 File Offset: 0x00074F56
		// (set) Token: 0x06002D93 RID: 11667 RVA: 0x00076D5E File Offset: 0x00074F5E
		[XmlElement]
		public float r4
		{
			get
			{
				return this.r4Field;
			}
			set
			{
				this.r4Field = value;
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06002D94 RID: 11668 RVA: 0x00076D67 File Offset: 0x00074F67
		// (set) Token: 0x06002D95 RID: 11669 RVA: 0x00076D6F File Offset: 0x00074F6F
		[XmlIgnore]
		public bool r4Specified
		{
			get
			{
				return this.r4SpecifiedField;
			}
			set
			{
				this.r4SpecifiedField = value;
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06002D96 RID: 11670 RVA: 0x00076D78 File Offset: 0x00074F78
		// (set) Token: 0x06002D97 RID: 11671 RVA: 0x00076D80 File Offset: 0x00074F80
		[XmlElement]
		public double r8
		{
			get
			{
				return this.r8Field;
			}
			set
			{
				this.r8Field = value;
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06002D98 RID: 11672 RVA: 0x00076D89 File Offset: 0x00074F89
		// (set) Token: 0x06002D99 RID: 11673 RVA: 0x00076D91 File Offset: 0x00074F91
		[XmlIgnore]
		public bool r8Specified
		{
			get
			{
				return this.r8SpecifiedField;
			}
			set
			{
				this.r8SpecifiedField = value;
			}
		}

		// Token: 0x04001CE6 RID: 7398
		private short i2Field;

		// Token: 0x04001CE7 RID: 7399
		private bool i2SpecifiedField;

		// Token: 0x04001CE8 RID: 7400
		private int i4Field;

		// Token: 0x04001CE9 RID: 7401
		private bool i4SpecifiedField;

		// Token: 0x04001CEA RID: 7402
		private long i8Field;

		// Token: 0x04001CEB RID: 7403
		private bool i8SpecifiedField;

		// Token: 0x04001CEC RID: 7404
		private string lpstrField;

		// Token: 0x04001CED RID: 7405
		private string lpwstrField;

		// Token: 0x04001CEE RID: 7406
		private float r4Field;

		// Token: 0x04001CEF RID: 7407
		private bool r4SpecifiedField;

		// Token: 0x04001CF0 RID: 7408
		private double r8Field;

		// Token: 0x04001CF1 RID: 7409
		private bool r8SpecifiedField;
	}
}

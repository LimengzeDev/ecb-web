using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C4 RID: 1220
	public class CT_RevisionAutoFormatting
	{
		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06002F31 RID: 12081 RVA: 0x00079769 File Offset: 0x00077969
		// (set) Token: 0x06002F32 RID: 12082 RVA: 0x00079771 File Offset: 0x00077971
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x0007977A File Offset: 0x0007797A
		// (set) Token: 0x06002F34 RID: 12084 RVA: 0x00079782 File Offset: 0x00077982
		public uint autoFormatId
		{
			get
			{
				return this.autoFormatIdField;
			}
			set
			{
				this.autoFormatIdField = value;
			}
		}

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0007978B File Offset: 0x0007798B
		// (set) Token: 0x06002F36 RID: 12086 RVA: 0x00079793 File Offset: 0x00077993
		[XmlIgnore]
		public bool autoFormatIdSpecified
		{
			get
			{
				return this.autoFormatIdFieldSpecified;
			}
			set
			{
				this.autoFormatIdFieldSpecified = value;
			}
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x0007979C File Offset: 0x0007799C
		// (set) Token: 0x06002F38 RID: 12088 RVA: 0x000797A4 File Offset: 0x000779A4
		public bool applyNumberFormats
		{
			get
			{
				return this.applyNumberFormatsField;
			}
			set
			{
				this.applyNumberFormatsField = value;
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x000797AD File Offset: 0x000779AD
		// (set) Token: 0x06002F3A RID: 12090 RVA: 0x000797B5 File Offset: 0x000779B5
		[XmlIgnore]
		public bool applyNumberFormatsSpecified
		{
			get
			{
				return this.applyNumberFormatsFieldSpecified;
			}
			set
			{
				this.applyNumberFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06002F3B RID: 12091 RVA: 0x000797BE File Offset: 0x000779BE
		// (set) Token: 0x06002F3C RID: 12092 RVA: 0x000797C6 File Offset: 0x000779C6
		public bool applyBorderFormats
		{
			get
			{
				return this.applyBorderFormatsField;
			}
			set
			{
				this.applyBorderFormatsField = value;
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06002F3D RID: 12093 RVA: 0x000797CF File Offset: 0x000779CF
		// (set) Token: 0x06002F3E RID: 12094 RVA: 0x000797D7 File Offset: 0x000779D7
		[XmlIgnore]
		public bool applyBorderFormatsSpecified
		{
			get
			{
				return this.applyBorderFormatsFieldSpecified;
			}
			set
			{
				this.applyBorderFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06002F3F RID: 12095 RVA: 0x000797E0 File Offset: 0x000779E0
		// (set) Token: 0x06002F40 RID: 12096 RVA: 0x000797E8 File Offset: 0x000779E8
		public bool applyFontFormats
		{
			get
			{
				return this.applyFontFormatsField;
			}
			set
			{
				this.applyFontFormatsField = value;
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06002F41 RID: 12097 RVA: 0x000797F1 File Offset: 0x000779F1
		// (set) Token: 0x06002F42 RID: 12098 RVA: 0x000797F9 File Offset: 0x000779F9
		[XmlIgnore]
		public bool applyFontFormatsSpecified
		{
			get
			{
				return this.applyFontFormatsFieldSpecified;
			}
			set
			{
				this.applyFontFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06002F43 RID: 12099 RVA: 0x00079802 File Offset: 0x00077A02
		// (set) Token: 0x06002F44 RID: 12100 RVA: 0x0007980A File Offset: 0x00077A0A
		public bool applyPatternFormats
		{
			get
			{
				return this.applyPatternFormatsField;
			}
			set
			{
				this.applyPatternFormatsField = value;
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x00079813 File Offset: 0x00077A13
		// (set) Token: 0x06002F46 RID: 12102 RVA: 0x0007981B File Offset: 0x00077A1B
		[XmlIgnore]
		public bool applyPatternFormatsSpecified
		{
			get
			{
				return this.applyPatternFormatsFieldSpecified;
			}
			set
			{
				this.applyPatternFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x00079824 File Offset: 0x00077A24
		// (set) Token: 0x06002F48 RID: 12104 RVA: 0x0007982C File Offset: 0x00077A2C
		public bool applyAlignmentFormats
		{
			get
			{
				return this.applyAlignmentFormatsField;
			}
			set
			{
				this.applyAlignmentFormatsField = value;
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x00079835 File Offset: 0x00077A35
		// (set) Token: 0x06002F4A RID: 12106 RVA: 0x0007983D File Offset: 0x00077A3D
		[XmlIgnore]
		public bool applyAlignmentFormatsSpecified
		{
			get
			{
				return this.applyAlignmentFormatsFieldSpecified;
			}
			set
			{
				this.applyAlignmentFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x00079846 File Offset: 0x00077A46
		// (set) Token: 0x06002F4C RID: 12108 RVA: 0x0007984E File Offset: 0x00077A4E
		public bool applyWidthHeightFormats
		{
			get
			{
				return this.applyWidthHeightFormatsField;
			}
			set
			{
				this.applyWidthHeightFormatsField = value;
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x00079857 File Offset: 0x00077A57
		// (set) Token: 0x06002F4E RID: 12110 RVA: 0x0007985F File Offset: 0x00077A5F
		[XmlIgnore]
		public bool applyWidthHeightFormatsSpecified
		{
			get
			{
				return this.applyWidthHeightFormatsFieldSpecified;
			}
			set
			{
				this.applyWidthHeightFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06002F4F RID: 12111 RVA: 0x00079868 File Offset: 0x00077A68
		// (set) Token: 0x06002F50 RID: 12112 RVA: 0x00079870 File Offset: 0x00077A70
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x04001E91 RID: 7825
		private uint sheetIdField;

		// Token: 0x04001E92 RID: 7826
		private uint autoFormatIdField;

		// Token: 0x04001E93 RID: 7827
		private bool autoFormatIdFieldSpecified;

		// Token: 0x04001E94 RID: 7828
		private bool applyNumberFormatsField;

		// Token: 0x04001E95 RID: 7829
		private bool applyNumberFormatsFieldSpecified;

		// Token: 0x04001E96 RID: 7830
		private bool applyBorderFormatsField;

		// Token: 0x04001E97 RID: 7831
		private bool applyBorderFormatsFieldSpecified;

		// Token: 0x04001E98 RID: 7832
		private bool applyFontFormatsField;

		// Token: 0x04001E99 RID: 7833
		private bool applyFontFormatsFieldSpecified;

		// Token: 0x04001E9A RID: 7834
		private bool applyPatternFormatsField;

		// Token: 0x04001E9B RID: 7835
		private bool applyPatternFormatsFieldSpecified;

		// Token: 0x04001E9C RID: 7836
		private bool applyAlignmentFormatsField;

		// Token: 0x04001E9D RID: 7837
		private bool applyAlignmentFormatsFieldSpecified;

		// Token: 0x04001E9E RID: 7838
		private bool applyWidthHeightFormatsField;

		// Token: 0x04001E9F RID: 7839
		private bool applyWidthHeightFormatsFieldSpecified;

		// Token: 0x04001EA0 RID: 7840
		private string refField;
	}
}

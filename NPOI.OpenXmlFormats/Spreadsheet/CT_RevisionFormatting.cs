using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004CB RID: 1227
	public class CT_RevisionFormatting
	{
		// Token: 0x06002FE3 RID: 12259 RVA: 0x00079E67 File Offset: 0x00078067
		public CT_RevisionFormatting()
		{
			this.sqrefField = new List<string>();
			this.extLstField = new CT_ExtensionList();
			this.dxfField = new CT_Dxf();
			this.xfDxfField = false;
			this.sField = false;
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00079E9E File Offset: 0x0007809E
		// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x00079EA6 File Offset: 0x000780A6
		public CT_Dxf dxf
		{
			get
			{
				return this.dxfField;
			}
			set
			{
				this.dxfField = value;
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00079EAF File Offset: 0x000780AF
		// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x00079EB7 File Offset: 0x000780B7
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x00079EC0 File Offset: 0x000780C0
		// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x00079EC8 File Offset: 0x000780C8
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

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x00079ED1 File Offset: 0x000780D1
		// (set) Token: 0x06002FEB RID: 12267 RVA: 0x00079ED9 File Offset: 0x000780D9
		[DefaultValue(false)]
		public bool xfDxf
		{
			get
			{
				return this.xfDxfField;
			}
			set
			{
				this.xfDxfField = value;
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06002FEC RID: 12268 RVA: 0x00079EE2 File Offset: 0x000780E2
		// (set) Token: 0x06002FED RID: 12269 RVA: 0x00079EEA File Offset: 0x000780EA
		[DefaultValue(false)]
		public bool s
		{
			get
			{
				return this.sField;
			}
			set
			{
				this.sField = value;
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06002FEE RID: 12270 RVA: 0x00079EF3 File Offset: 0x000780F3
		// (set) Token: 0x06002FEF RID: 12271 RVA: 0x00079EFB File Offset: 0x000780FB
		public List<string> sqref
		{
			get
			{
				return this.sqrefField;
			}
			set
			{
				this.sqrefField = value;
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x00079F04 File Offset: 0x00078104
		// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x00079F0C File Offset: 0x0007810C
		public uint start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x00079F15 File Offset: 0x00078115
		// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x00079F1D File Offset: 0x0007811D
		[XmlIgnore]
		public bool startSpecified
		{
			get
			{
				return this.startFieldSpecified;
			}
			set
			{
				this.startFieldSpecified = value;
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x00079F26 File Offset: 0x00078126
		// (set) Token: 0x06002FF5 RID: 12277 RVA: 0x00079F2E File Offset: 0x0007812E
		public uint length
		{
			get
			{
				return this.lengthField;
			}
			set
			{
				this.lengthField = value;
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x00079F37 File Offset: 0x00078137
		// (set) Token: 0x06002FF7 RID: 12279 RVA: 0x00079F3F File Offset: 0x0007813F
		[XmlIgnore]
		public bool lengthSpecified
		{
			get
			{
				return this.lengthFieldSpecified;
			}
			set
			{
				this.lengthFieldSpecified = value;
			}
		}

		// Token: 0x04001EEA RID: 7914
		private CT_Dxf dxfField;

		// Token: 0x04001EEB RID: 7915
		private CT_ExtensionList extLstField;

		// Token: 0x04001EEC RID: 7916
		private uint sheetIdField;

		// Token: 0x04001EED RID: 7917
		private bool xfDxfField;

		// Token: 0x04001EEE RID: 7918
		private bool sField;

		// Token: 0x04001EEF RID: 7919
		private List<string> sqrefField;

		// Token: 0x04001EF0 RID: 7920
		private uint startField;

		// Token: 0x04001EF1 RID: 7921
		private bool startFieldSpecified;

		// Token: 0x04001EF2 RID: 7922
		private uint lengthField;

		// Token: 0x04001EF3 RID: 7923
		private bool lengthFieldSpecified;
	}
}

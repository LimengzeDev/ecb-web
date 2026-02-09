using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004CE RID: 1230
	public class CT_UndoInfo
	{
		// Token: 0x06003016 RID: 12310 RVA: 0x0007A074 File Offset: 0x00078274
		public CT_UndoInfo()
		{
			this.ref3DField = false;
			this.arrayField = false;
			this.vField = false;
			this.nfField = false;
			this.csField = false;
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06003017 RID: 12311 RVA: 0x0007A09F File Offset: 0x0007829F
		// (set) Token: 0x06003018 RID: 12312 RVA: 0x0007A0A7 File Offset: 0x000782A7
		public uint index
		{
			get
			{
				return this.indexField;
			}
			set
			{
				this.indexField = value;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x0007A0B0 File Offset: 0x000782B0
		// (set) Token: 0x0600301A RID: 12314 RVA: 0x0007A0B8 File Offset: 0x000782B8
		public ST_FormulaExpression exp
		{
			get
			{
				return this.expField;
			}
			set
			{
				this.expField = value;
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x0600301B RID: 12315 RVA: 0x0007A0C1 File Offset: 0x000782C1
		// (set) Token: 0x0600301C RID: 12316 RVA: 0x0007A0C9 File Offset: 0x000782C9
		[DefaultValue(false)]
		public bool ref3D
		{
			get
			{
				return this.ref3DField;
			}
			set
			{
				this.ref3DField = value;
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x0007A0D2 File Offset: 0x000782D2
		// (set) Token: 0x0600301E RID: 12318 RVA: 0x0007A0DA File Offset: 0x000782DA
		[DefaultValue(false)]
		public bool array
		{
			get
			{
				return this.arrayField;
			}
			set
			{
				this.arrayField = value;
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x0600301F RID: 12319 RVA: 0x0007A0E3 File Offset: 0x000782E3
		// (set) Token: 0x06003020 RID: 12320 RVA: 0x0007A0EB File Offset: 0x000782EB
		[DefaultValue(false)]
		public bool v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x0007A0F4 File Offset: 0x000782F4
		// (set) Token: 0x06003022 RID: 12322 RVA: 0x0007A0FC File Offset: 0x000782FC
		[DefaultValue(false)]
		public bool nf
		{
			get
			{
				return this.nfField;
			}
			set
			{
				this.nfField = value;
			}
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06003023 RID: 12323 RVA: 0x0007A105 File Offset: 0x00078305
		// (set) Token: 0x06003024 RID: 12324 RVA: 0x0007A10D File Offset: 0x0007830D
		[DefaultValue(false)]
		public bool cs
		{
			get
			{
				return this.csField;
			}
			set
			{
				this.csField = value;
			}
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x0007A116 File Offset: 0x00078316
		// (set) Token: 0x06003026 RID: 12326 RVA: 0x0007A11E File Offset: 0x0007831E
		public string dr
		{
			get
			{
				return this.drField;
			}
			set
			{
				this.drField = value;
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x0007A127 File Offset: 0x00078327
		// (set) Token: 0x06003028 RID: 12328 RVA: 0x0007A12F File Offset: 0x0007832F
		public string dn
		{
			get
			{
				return this.dnField;
			}
			set
			{
				this.dnField = value;
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06003029 RID: 12329 RVA: 0x0007A138 File Offset: 0x00078338
		// (set) Token: 0x0600302A RID: 12330 RVA: 0x0007A140 File Offset: 0x00078340
		public string r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x0600302B RID: 12331 RVA: 0x0007A149 File Offset: 0x00078349
		// (set) Token: 0x0600302C RID: 12332 RVA: 0x0007A151 File Offset: 0x00078351
		public uint sId
		{
			get
			{
				return this.sIdField;
			}
			set
			{
				this.sIdField = value;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x0007A15A File Offset: 0x0007835A
		// (set) Token: 0x0600302E RID: 12334 RVA: 0x0007A162 File Offset: 0x00078362
		[XmlIgnore]
		public bool sIdSpecified
		{
			get
			{
				return this.sIdFieldSpecified;
			}
			set
			{
				this.sIdFieldSpecified = value;
			}
		}

		// Token: 0x04001F02 RID: 7938
		private uint indexField;

		// Token: 0x04001F03 RID: 7939
		private ST_FormulaExpression expField;

		// Token: 0x04001F04 RID: 7940
		private bool ref3DField;

		// Token: 0x04001F05 RID: 7941
		private bool arrayField;

		// Token: 0x04001F06 RID: 7942
		private bool vField;

		// Token: 0x04001F07 RID: 7943
		private bool nfField;

		// Token: 0x04001F08 RID: 7944
		private bool csField;

		// Token: 0x04001F09 RID: 7945
		private string drField;

		// Token: 0x04001F0A RID: 7946
		private string dnField;

		// Token: 0x04001F0B RID: 7947
		private string rField;

		// Token: 0x04001F0C RID: 7948
		private uint sIdField;

		// Token: 0x04001F0D RID: 7949
		private bool sIdFieldSpecified;
	}
}

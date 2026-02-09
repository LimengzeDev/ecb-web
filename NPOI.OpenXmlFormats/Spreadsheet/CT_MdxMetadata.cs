using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000546 RID: 1350
	public class CT_MdxMetadata
	{
		// Token: 0x060035AC RID: 13740 RVA: 0x00085889 File Offset: 0x00083A89
		public CT_MdxMetadata()
		{
			this.mdxField = new List<CT_Mdx>();
			this.countField = 0U;
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x060035AD RID: 13741 RVA: 0x000858A3 File Offset: 0x00083AA3
		// (set) Token: 0x060035AE RID: 13742 RVA: 0x000858AB File Offset: 0x00083AAB
		public List<CT_Mdx> mdx
		{
			get
			{
				return this.mdxField;
			}
			set
			{
				this.mdxField = value;
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x000858B4 File Offset: 0x00083AB4
		// (set) Token: 0x060035B0 RID: 13744 RVA: 0x000858BC File Offset: 0x00083ABC
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x04002201 RID: 8705
		private List<CT_Mdx> mdxField;

		// Token: 0x04002202 RID: 8706
		private uint countField;
	}
}

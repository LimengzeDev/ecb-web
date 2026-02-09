using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020003D5 RID: 981
	public class ExternalName
	{
		// Token: 0x060026E5 RID: 9957 RVA: 0x0007CEFC File Offset: 0x0007B0FC
		public ExternalName(string nameName, int nameNumber, int ix)
		{
			this._nameName = nameName;
			this._nameNumber = nameNumber;
			this._ix = ix;
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x0007CF19 File Offset: 0x0007B119
		public string Name
		{
			get
			{
				return this._nameName;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x0007CF21 File Offset: 0x0007B121
		public int Number
		{
			get
			{
				return this._nameNumber;
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x0007CF29 File Offset: 0x0007B129
		public int Ix
		{
			get
			{
				return this._ix;
			}
		}

		// Token: 0x040012CF RID: 4815
		private string _nameName;

		// Token: 0x040012D0 RID: 4816
		private int _nameNumber;

		// Token: 0x040012D1 RID: 4817
		private int _ix;
	}
}

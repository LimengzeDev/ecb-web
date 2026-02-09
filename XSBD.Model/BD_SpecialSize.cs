using System;

namespace XSBD.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class BD_SpecialSize
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002518 File Offset: 0x00000718
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000250B File Offset: 0x0000070B
		public Guid BD_Id
		{
			get
			{
				return this._bd_id;
			}
			set
			{
				this._bd_id = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000253C File Offset: 0x0000073C
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002530 File Offset: 0x00000730
		public string YaoWei
		{
			get
			{
				return this._yaowei;
			}
			set
			{
				this._yaowei = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002560 File Offset: 0x00000760
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002554 File Offset: 0x00000754
		public string ShenGao
		{
			get
			{
				return this._shengao;
			}
			set
			{
				this._shengao = value;
			}
		}

		// Token: 0x04000021 RID: 33
		private Guid _bd_id;

		// Token: 0x04000022 RID: 34
		private string _yaowei;

		// Token: 0x04000023 RID: 35
		private string _shengao;
	}
}

using System;

namespace log4net.Util
{
	// Token: 0x02000107 RID: 263
	public class PropertyEntry
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0001F04C File Offset: 0x0001E04C
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0001F064 File Offset: 0x0001E064
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0001F070 File Offset: 0x0001E070
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0001F088 File Offset: 0x0001E088
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001F094 File Offset: 0x0001E094
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"PropertyEntry(Key=",
				this.m_key,
				", Value=",
				this.m_value,
				")"
			});
		}

		// Token: 0x040002E2 RID: 738
		private string m_key = null;

		// Token: 0x040002E3 RID: 739
		private object m_value = null;
	}
}

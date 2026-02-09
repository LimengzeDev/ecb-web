using System;

namespace System.Diagnostics
{
	// Token: 0x020004D7 RID: 1239
	public class InstanceData
	{
		// Token: 0x06002ED1 RID: 11985 RVA: 0x000D2429 File Offset: 0x000D0629
		public InstanceData(string instanceName, CounterSample sample)
		{
			this.instanceName = instanceName;
			this.sample = sample;
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x000D243F File Offset: 0x000D063F
		public string InstanceName
		{
			get
			{
				return this.instanceName;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06002ED3 RID: 11987 RVA: 0x000D2447 File Offset: 0x000D0647
		public CounterSample Sample
		{
			get
			{
				return this.sample;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x000D244F File Offset: 0x000D064F
		public long RawValue
		{
			get
			{
				return this.sample.RawValue;
			}
		}

		// Token: 0x04002780 RID: 10112
		private string instanceName;

		// Token: 0x04002781 RID: 10113
		private CounterSample sample;
	}
}

using System;

namespace System.Diagnostics
{
	// Token: 0x020004C3 RID: 1219
	public class DataReceivedEventArgs : EventArgs
	{
		// Token: 0x06002D8D RID: 11661 RVA: 0x000CCA9B File Offset: 0x000CAC9B
		internal DataReceivedEventArgs(string data)
		{
			this._data = data;
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x000CCAAA File Offset: 0x000CACAA
		public string Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x04002712 RID: 10002
		internal string _data;
	}
}

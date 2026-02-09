using System;

namespace CKFinder.Connector
{
	// Token: 0x0200000A RID: 10
	public class ConnectorException : Exception
	{
		// Token: 0x06000048 RID: 72 RVA: 0x0000364A File Offset: 0x0000264A
		public ConnectorException(int number)
		{
			this._Number = number;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000365C File Offset: 0x0000265C
		public int Number
		{
			get
			{
				return this._Number;
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003674 File Offset: 0x00002674
		public static void Throw(int errorNumber)
		{
			throw new ConnectorException(errorNumber);
		}

		// Token: 0x04000045 RID: 69
		private int _Number;
	}
}

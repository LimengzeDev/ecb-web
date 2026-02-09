using System;
using System.Globalization;

namespace System.Xml
{
	// Token: 0x02000125 RID: 293
	internal struct BinXmlSqlMoney
	{
		// Token: 0x0600147E RID: 5246 RVA: 0x00054FB2 File Offset: 0x000531B2
		public BinXmlSqlMoney(int v)
		{
			this.data = (long)v;
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00054FBC File Offset: 0x000531BC
		public BinXmlSqlMoney(long v)
		{
			this.data = v;
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00054FC8 File Offset: 0x000531C8
		public decimal ToDecimal()
		{
			bool isNegative;
			ulong num;
			if (this.data < 0L)
			{
				isNegative = true;
				num = (ulong)(-(ulong)this.data);
			}
			else
			{
				isNegative = false;
				num = (ulong)this.data;
			}
			return new decimal((int)num, (int)(num >> 32), 0, isNegative, 4);
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x00055004 File Offset: 0x00053204
		public override string ToString()
		{
			return this.ToDecimal().ToString("#0.00##", CultureInfo.InvariantCulture);
		}

		// Token: 0x040005E8 RID: 1512
		private long data;
	}
}

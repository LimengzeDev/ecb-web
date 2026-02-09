using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x0200021B RID: 539
	[Serializable]
	internal struct SafeBitVector32
	{
		// Token: 0x06001A01 RID: 6657 RVA: 0x000513F0 File Offset: 0x0004F5F0
		internal SafeBitVector32(int data)
		{
			this._data = data;
		}

		// Token: 0x1700076C RID: 1900
		internal bool this[int bit]
		{
			get
			{
				int data = this._data;
				return (data & bit) == bit;
			}
			set
			{
				int data;
				int num;
				do
				{
					data = this._data;
					int value2;
					if (value)
					{
						value2 = (data | bit);
					}
					else
					{
						value2 = (data & ~bit);
					}
					num = Interlocked.CompareExchange(ref this._data, value2, data);
				}
				while (num != data);
			}
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00051450 File Offset: 0x0004F650
		internal bool ChangeValue(int bit, bool value)
		{
			for (;;)
			{
				int data = this._data;
				int num;
				if (value)
				{
					num = (data | bit);
				}
				else
				{
					num = (data & ~bit);
				}
				if (data == num)
				{
					break;
				}
				int num2 = Interlocked.CompareExchange(ref this._data, num, data);
				if (num2 == data)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001809 RID: 6153
		private volatile int _data;
	}
}

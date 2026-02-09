using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000CE RID: 206
	internal class EnumValue<T> where T : struct
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x000236C4 File Offset: 0x000218C4
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x000236CC File Offset: 0x000218CC
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x000236D4 File Offset: 0x000218D4
		public EnumValue(string name, T value)
		{
			this._name = name;
			this._value = value;
		}

		// Token: 0x0400030F RID: 783
		private readonly string _name;

		// Token: 0x04000310 RID: 784
		private readonly T _value;
	}
}

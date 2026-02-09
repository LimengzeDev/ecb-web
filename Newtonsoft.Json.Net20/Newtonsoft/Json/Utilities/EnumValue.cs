using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200007C RID: 124
	internal class EnumValue<T> where T : struct
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00018604 File Offset: 0x00016804
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001860C File Offset: 0x0001680C
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00018614 File Offset: 0x00016814
		public EnumValue(string name, T value)
		{
			this._name = name;
			this._value = value;
		}

		// Token: 0x040001D8 RID: 472
		private string _name;

		// Token: 0x040001D9 RID: 473
		private T _value;
	}
}

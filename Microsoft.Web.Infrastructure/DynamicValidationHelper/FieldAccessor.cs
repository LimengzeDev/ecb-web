using System;
using System.Security;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000004 RID: 4
	[SecurityCritical]
	internal struct FieldAccessor<T>
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000024C5 File Offset: 0x000006C5
		public FieldAccessor(Func<T> getter, Action<T> setter)
		{
			this._getter = getter;
			this._setter = setter;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000024D5 File Offset: 0x000006D5
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000024E2 File Offset: 0x000006E2
		public T Value
		{
			get
			{
				return this._getter();
			}
			set
			{
				this._setter(value);
			}
		}

		// Token: 0x04000006 RID: 6
		private readonly Func<T> _getter;

		// Token: 0x04000007 RID: 7
		private readonly Action<T> _setter;
	}
}

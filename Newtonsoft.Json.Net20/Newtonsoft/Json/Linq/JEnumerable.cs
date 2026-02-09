using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003A RID: 58
	public struct JEnumerable<T> : IJEnumerable<T>, IEnumerable<T>, IEnumerable where T : JToken
	{
		// Token: 0x06000345 RID: 837 RVA: 0x0000DC24 File Offset: 0x0000BE24
		public JEnumerable(IEnumerable<T> enumerable)
		{
			ValidationUtils.ArgumentNotNull(enumerable, "enumerable");
			this._enumerable = enumerable;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000DC38 File Offset: 0x0000BE38
		public IEnumerator<T> GetEnumerator()
		{
			return this._enumerable.GetEnumerator();
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000DC48 File Offset: 0x0000BE48
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000080 RID: 128
		public IJEnumerable<JToken> this[object key]
		{
			get
			{
				return new JEnumerable<JToken>(this._enumerable.Values(key));
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000DC68 File Offset: 0x0000BE68
		public override bool Equals(object obj)
		{
			return obj is JEnumerable<T> && this._enumerable.Equals(((JEnumerable<T>)obj)._enumerable);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000DC90 File Offset: 0x0000BE90
		public override int GetHashCode()
		{
			return this._enumerable.GetHashCode();
		}

		// Token: 0x040000CD RID: 205
		public static readonly JEnumerable<T> Empty = new JEnumerable<T>(Enumerable.Empty<T>());

		// Token: 0x040000CE RID: 206
		private IEnumerable<T> _enumerable;
	}
}

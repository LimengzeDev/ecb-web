using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000078 RID: 120
	public struct JEnumerable<T> : IJEnumerable<T>, IEnumerable<T>, IEnumerable where T : JToken
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x00014694 File Offset: 0x00012894
		public JEnumerable(IEnumerable<T> enumerable)
		{
			ValidationUtils.ArgumentNotNull(enumerable, "enumerable");
			this._enumerable = enumerable;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000146A8 File Offset: 0x000128A8
		public IEnumerator<T> GetEnumerator()
		{
			return this._enumerable.GetEnumerator();
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000146B5 File Offset: 0x000128B5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000127 RID: 295
		public IJEnumerable<JToken> this[object key]
		{
			get
			{
				return new JEnumerable<JToken>(this._enumerable.Values(key));
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000146D5 File Offset: 0x000128D5
		public override bool Equals(object obj)
		{
			return obj is JEnumerable<T> && this._enumerable.Equals(((JEnumerable<T>)obj)._enumerable);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000146F7 File Offset: 0x000128F7
		public override int GetHashCode()
		{
			return this._enumerable.GetHashCode();
		}

		// Token: 0x040001A5 RID: 421
		public static readonly JEnumerable<T> Empty = new JEnumerable<T>(Enumerable.Empty<T>());

		// Token: 0x040001A6 RID: 422
		private readonly IEnumerable<T> _enumerable;
	}
}

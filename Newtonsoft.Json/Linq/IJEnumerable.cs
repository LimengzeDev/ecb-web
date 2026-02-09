using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000038 RID: 56
	public interface IJEnumerable<out T> : IEnumerable<T>, IEnumerable where T : JToken
	{
		// Token: 0x17000052 RID: 82
		IJEnumerable<JToken> this[object key]
		{
			get;
		}
	}
}

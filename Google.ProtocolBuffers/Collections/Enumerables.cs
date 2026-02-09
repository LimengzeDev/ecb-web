using System;
using System.Collections;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000016 RID: 22
	public static class Enumerables
	{
		// Token: 0x06000108 RID: 264 RVA: 0x00003128 File Offset: 0x00001328
		public static bool Equals(IEnumerable left, IEnumerable right)
		{
			using (IEnumerator enumerator = left.GetEnumerator())
			{
				foreach (object objB in right)
				{
					if (!enumerator.MoveNext())
					{
						return false;
					}
					if (!object.Equals(enumerator.Current, objB))
					{
						return false;
					}
				}
				if (enumerator.MoveNext())
				{
					return false;
				}
			}
			return true;
		}
	}
}

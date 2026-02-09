using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000035 RID: 53
	public static class Lists<T>
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00008DE4 File Offset: 0x00006FE4
		public static ReadOnlyCollection<T> Empty
		{
			get
			{
				return Lists<T>.empty;
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00008DEB File Offset: 0x00006FEB
		public static IList<T> AsReadOnly(IList<T> list)
		{
			if (!list.IsReadOnly)
			{
				return new ReadOnlyCollection<T>(list);
			}
			return list;
		}

		// Token: 0x04000039 RID: 57
		private static readonly ReadOnlyCollection<T> empty = new ReadOnlyCollection<T>(new T[0]);
	}
}

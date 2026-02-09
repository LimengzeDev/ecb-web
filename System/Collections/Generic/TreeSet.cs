using System;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x020003C7 RID: 967
	[Serializable]
	internal class TreeSet<T> : SortedSet<T>
	{
		// Token: 0x060024CA RID: 9418 RVA: 0x000AB34F File Offset: 0x000A954F
		public TreeSet()
		{
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000AB357 File Offset: 0x000A9557
		public TreeSet(IComparer<T> comparer) : base(comparer)
		{
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000AB360 File Offset: 0x000A9560
		public TreeSet(ICollection<T> collection) : base(collection)
		{
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000AB369 File Offset: 0x000A9569
		public TreeSet(ICollection<T> collection, IComparer<T> comparer) : base(collection, comparer)
		{
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000AB373 File Offset: 0x000A9573
		public TreeSet(SerializationInfo siInfo, StreamingContext context) : base(siInfo, context)
		{
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000AB380 File Offset: 0x000A9580
		internal override bool AddIfNotPresent(T item)
		{
			bool flag = base.AddIfNotPresent(item);
			if (!flag)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_AddingDuplicate);
			}
			return flag;
		}
	}
}

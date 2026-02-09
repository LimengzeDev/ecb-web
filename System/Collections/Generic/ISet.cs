using System;

namespace System.Collections.Generic
{
	// Token: 0x020003CD RID: 973
	[__DynamicallyInvokable]
	public interface ISet<T> : ICollection<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06002533 RID: 9523
		[__DynamicallyInvokable]
		bool Add(T item);

		// Token: 0x06002534 RID: 9524
		[__DynamicallyInvokable]
		void UnionWith(IEnumerable<T> other);

		// Token: 0x06002535 RID: 9525
		[__DynamicallyInvokable]
		void IntersectWith(IEnumerable<T> other);

		// Token: 0x06002536 RID: 9526
		[__DynamicallyInvokable]
		void ExceptWith(IEnumerable<T> other);

		// Token: 0x06002537 RID: 9527
		[__DynamicallyInvokable]
		void SymmetricExceptWith(IEnumerable<T> other);

		// Token: 0x06002538 RID: 9528
		[__DynamicallyInvokable]
		bool IsSubsetOf(IEnumerable<T> other);

		// Token: 0x06002539 RID: 9529
		[__DynamicallyInvokable]
		bool IsSupersetOf(IEnumerable<T> other);

		// Token: 0x0600253A RID: 9530
		[__DynamicallyInvokable]
		bool IsProperSupersetOf(IEnumerable<T> other);

		// Token: 0x0600253B RID: 9531
		[__DynamicallyInvokable]
		bool IsProperSubsetOf(IEnumerable<T> other);

		// Token: 0x0600253C RID: 9532
		[__DynamicallyInvokable]
		bool Overlaps(IEnumerable<T> other);

		// Token: 0x0600253D RID: 9533
		[__DynamicallyInvokable]
		bool SetEquals(IEnumerable<T> other);
	}
}

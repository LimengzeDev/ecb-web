using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security;
using System.Threading;

namespace System.Collections.Generic
{
	// Token: 0x020003CA RID: 970
	[DebuggerTypeProxy(typeof(SortedSetDebugView<>))]
	[DebuggerDisplay("Count = {Count}")]
	[__DynamicallyInvokable]
	[Serializable]
	public class SortedSet<T> : ISet<T>, ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection, ISerializable, IDeserializationCallback, IReadOnlyCollection<T>
	{
		// Token: 0x060024D4 RID: 9428 RVA: 0x000AB39F File Offset: 0x000A959F
		[__DynamicallyInvokable]
		public SortedSet()
		{
			this.comparer = Comparer<T>.Default;
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000AB3B2 File Offset: 0x000A95B2
		[__DynamicallyInvokable]
		public SortedSet(IComparer<T> comparer)
		{
			if (comparer == null)
			{
				this.comparer = Comparer<T>.Default;
				return;
			}
			this.comparer = comparer;
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x000AB3D0 File Offset: 0x000A95D0
		[__DynamicallyInvokable]
		public SortedSet(IEnumerable<T> collection) : this(collection, Comparer<T>.Default)
		{
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x000AB3E0 File Offset: 0x000A95E0
		[__DynamicallyInvokable]
		public SortedSet(IEnumerable<T> collection, IComparer<T> comparer) : this(comparer)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			SortedSet<T> sortedSet = collection as SortedSet<T>;
			SortedSet<T> sortedSet2 = collection as SortedSet<T>.TreeSubSet;
			if (sortedSet == null || sortedSet2 != null || !SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				List<T> list = new List<T>(collection);
				list.Sort(this.comparer);
				for (int i = 1; i < list.Count; i++)
				{
					if (comparer.Compare(list[i], list[i - 1]) == 0)
					{
						list.RemoveAt(i);
						i--;
					}
				}
				this.root = SortedSet<T>.ConstructRootFromSortedArray(list.ToArray(), 0, list.Count - 1, null);
				this.count = list.Count;
				this.version = 0;
				return;
			}
			if (sortedSet.Count == 0)
			{
				this.count = 0;
				this.version = 0;
				this.root = null;
				return;
			}
			Stack<SortedSet<T>.Node> stack = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(sortedSet.Count) + 2);
			Stack<SortedSet<T>.Node> stack2 = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(sortedSet.Count) + 2);
			SortedSet<T>.Node node = sortedSet.root;
			SortedSet<T>.Node node2 = (node != null) ? new SortedSet<T>.Node(node.Item, node.IsRed) : null;
			this.root = node2;
			while (node != null)
			{
				stack.Push(node);
				stack2.Push(node2);
				node2.Left = ((node.Left != null) ? new SortedSet<T>.Node(node.Left.Item, node.Left.IsRed) : null);
				node = node.Left;
				node2 = node2.Left;
			}
			while (stack.Count != 0)
			{
				node = stack.Pop();
				node2 = stack2.Pop();
				SortedSet<T>.Node node3 = node.Right;
				SortedSet<T>.Node node4 = null;
				if (node3 != null)
				{
					node4 = new SortedSet<T>.Node(node3.Item, node3.IsRed);
				}
				node2.Right = node4;
				while (node3 != null)
				{
					stack.Push(node3);
					stack2.Push(node4);
					node4.Left = ((node3.Left != null) ? new SortedSet<T>.Node(node3.Left.Item, node3.Left.IsRed) : null);
					node3 = node3.Left;
					node4 = node4.Left;
				}
			}
			this.count = sortedSet.count;
			this.version = 0;
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000AB635 File Offset: 0x000A9835
		protected SortedSet(SerializationInfo info, StreamingContext context)
		{
			this.siInfo = info;
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000AB644 File Offset: 0x000A9844
		private void AddAllElements(IEnumerable<T> collection)
		{
			foreach (T item in collection)
			{
				if (!this.Contains(item))
				{
					this.Add(item);
				}
			}
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000AB698 File Offset: 0x000A9898
		private void RemoveAllElements(IEnumerable<T> collection)
		{
			T min = this.Min;
			T max = this.Max;
			foreach (T t in collection)
			{
				if (this.comparer.Compare(t, min) >= 0 && this.comparer.Compare(t, max) <= 0 && this.Contains(t))
				{
					this.Remove(t);
				}
			}
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000AB718 File Offset: 0x000A9918
		private bool ContainsAllElements(IEnumerable<T> collection)
		{
			foreach (T item in collection)
			{
				if (!this.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000AB76C File Offset: 0x000A996C
		internal bool InOrderTreeWalk(TreeWalkPredicate<T> action)
		{
			return this.InOrderTreeWalk(action, false);
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000AB778 File Offset: 0x000A9978
		internal virtual bool InOrderTreeWalk(TreeWalkPredicate<T> action, bool reverse)
		{
			if (this.root == null)
			{
				return true;
			}
			Stack<SortedSet<T>.Node> stack = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(this.Count + 1));
			for (SortedSet<T>.Node node = this.root; node != null; node = (reverse ? node.Right : node.Left))
			{
				stack.Push(node);
			}
			while (stack.Count != 0)
			{
				SortedSet<T>.Node node = stack.Pop();
				if (!action(node))
				{
					return false;
				}
				for (SortedSet<T>.Node node2 = reverse ? node.Left : node.Right; node2 != null; node2 = (reverse ? node2.Right : node2.Left))
				{
					stack.Push(node2);
				}
			}
			return true;
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000AB818 File Offset: 0x000A9A18
		internal virtual bool BreadthFirstTreeWalk(TreeWalkPredicate<T> action)
		{
			if (this.root == null)
			{
				return true;
			}
			List<SortedSet<T>.Node> list = new List<SortedSet<T>.Node>();
			list.Add(this.root);
			while (list.Count != 0)
			{
				SortedSet<T>.Node node = list[0];
				list.RemoveAt(0);
				if (!action(node))
				{
					return false;
				}
				if (node.Left != null)
				{
					list.Add(node.Left);
				}
				if (node.Right != null)
				{
					list.Add(node.Right);
				}
			}
			return true;
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060024DF RID: 9439 RVA: 0x000AB88E File Offset: 0x000A9A8E
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				this.VersionCheck();
				return this.count;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060024E0 RID: 9440 RVA: 0x000AB89C File Offset: 0x000A9A9C
		[__DynamicallyInvokable]
		public IComparer<T> Comparer
		{
			[__DynamicallyInvokable]
			get
			{
				return this.comparer;
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060024E1 RID: 9441 RVA: 0x000AB8A4 File Offset: 0x000A9AA4
		[__DynamicallyInvokable]
		bool ICollection<!0>.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x000AB8A7 File Offset: 0x000A9AA7
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x000AB8AA File Offset: 0x000A9AAA
		[__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[__DynamicallyInvokable]
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x000AB8CC File Offset: 0x000A9ACC
		internal virtual void VersionCheck()
		{
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x000AB8CE File Offset: 0x000A9ACE
		internal virtual bool IsWithinRange(T item)
		{
			return true;
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x000AB8D1 File Offset: 0x000A9AD1
		[__DynamicallyInvokable]
		public bool Add(T item)
		{
			return this.AddIfNotPresent(item);
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x000AB8DA File Offset: 0x000A9ADA
		[__DynamicallyInvokable]
		void ICollection<!0>.Add(T item)
		{
			this.AddIfNotPresent(item);
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x000AB8E4 File Offset: 0x000A9AE4
		internal virtual bool AddIfNotPresent(T item)
		{
			if (this.root == null)
			{
				this.root = new SortedSet<T>.Node(item, false);
				this.count = 1;
				this.version++;
				return true;
			}
			SortedSet<T>.Node node = this.root;
			SortedSet<T>.Node node2 = null;
			SortedSet<T>.Node node3 = null;
			SortedSet<T>.Node greatGrandParent = null;
			this.version++;
			int num = 0;
			while (node != null)
			{
				num = this.comparer.Compare(item, node.Item);
				if (num == 0)
				{
					this.root.IsRed = false;
					return false;
				}
				if (SortedSet<T>.Is4Node(node))
				{
					SortedSet<T>.Split4Node(node);
					if (SortedSet<T>.IsRed(node2))
					{
						this.InsertionBalance(node, ref node2, node3, greatGrandParent);
					}
				}
				greatGrandParent = node3;
				node3 = node2;
				node2 = node;
				node = ((num < 0) ? node.Left : node.Right);
			}
			SortedSet<T>.Node node4 = new SortedSet<T>.Node(item);
			if (num > 0)
			{
				node2.Right = node4;
			}
			else
			{
				node2.Left = node4;
			}
			if (node2.IsRed)
			{
				this.InsertionBalance(node4, ref node2, node3, greatGrandParent);
			}
			this.root.IsRed = false;
			this.count++;
			return true;
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x000AB9EF File Offset: 0x000A9BEF
		[__DynamicallyInvokable]
		public bool Remove(T item)
		{
			return this.DoRemove(item);
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x000AB9F8 File Offset: 0x000A9BF8
		internal virtual bool DoRemove(T item)
		{
			if (this.root == null)
			{
				return false;
			}
			this.version++;
			SortedSet<T>.Node node = this.root;
			SortedSet<T>.Node node2 = null;
			SortedSet<T>.Node node3 = null;
			SortedSet<T>.Node node4 = null;
			SortedSet<T>.Node parentOfMatch = null;
			bool flag = false;
			while (node != null)
			{
				if (SortedSet<T>.Is2Node(node))
				{
					if (node2 == null)
					{
						node.IsRed = true;
					}
					else
					{
						SortedSet<T>.Node node5 = SortedSet<T>.GetSibling(node, node2);
						if (node5.IsRed)
						{
							if (node2.Right == node5)
							{
								SortedSet<T>.RotateLeft(node2);
							}
							else
							{
								SortedSet<T>.RotateRight(node2);
							}
							node2.IsRed = true;
							node5.IsRed = false;
							this.ReplaceChildOfNodeOrRoot(node3, node2, node5);
							node3 = node5;
							if (node2 == node4)
							{
								parentOfMatch = node5;
							}
							node5 = ((node2.Left == node) ? node2.Right : node2.Left);
						}
						if (SortedSet<T>.Is2Node(node5))
						{
							SortedSet<T>.Merge2Nodes(node2, node, node5);
						}
						else
						{
							TreeRotation treeRotation = SortedSet<T>.RotationNeeded(node2, node, node5);
							SortedSet<T>.Node node6 = null;
							switch (treeRotation)
							{
							case TreeRotation.LeftRotation:
								node5.Right.IsRed = false;
								node6 = SortedSet<T>.RotateLeft(node2);
								break;
							case TreeRotation.RightRotation:
								node5.Left.IsRed = false;
								node6 = SortedSet<T>.RotateRight(node2);
								break;
							case TreeRotation.RightLeftRotation:
								node6 = SortedSet<T>.RotateRightLeft(node2);
								break;
							case TreeRotation.LeftRightRotation:
								node6 = SortedSet<T>.RotateLeftRight(node2);
								break;
							}
							node6.IsRed = node2.IsRed;
							node2.IsRed = false;
							node.IsRed = true;
							this.ReplaceChildOfNodeOrRoot(node3, node2, node6);
							if (node2 == node4)
							{
								parentOfMatch = node6;
							}
						}
					}
				}
				int num = flag ? -1 : this.comparer.Compare(item, node.Item);
				if (num == 0)
				{
					flag = true;
					node4 = node;
					parentOfMatch = node2;
				}
				node3 = node2;
				node2 = node;
				if (num < 0)
				{
					node = node.Left;
				}
				else
				{
					node = node.Right;
				}
			}
			if (node4 != null)
			{
				this.ReplaceNode(node4, parentOfMatch, node2, node3);
				this.count--;
			}
			if (this.root != null)
			{
				this.root.IsRed = false;
			}
			return flag;
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000ABBE0 File Offset: 0x000A9DE0
		[__DynamicallyInvokable]
		public virtual void Clear()
		{
			this.root = null;
			this.count = 0;
			this.version++;
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000ABBFE File Offset: 0x000A9DFE
		[__DynamicallyInvokable]
		public virtual bool Contains(T item)
		{
			return this.FindNode(item) != null;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000ABC0A File Offset: 0x000A9E0A
		[__DynamicallyInvokable]
		public void CopyTo(T[] array)
		{
			this.CopyTo(array, 0, this.Count);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000ABC1A File Offset: 0x000A9E1A
		[__DynamicallyInvokable]
		public void CopyTo(T[] array, int index)
		{
			this.CopyTo(array, index, this.Count);
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000ABC2C File Offset: 0x000A9E2C
		[__DynamicallyInvokable]
		public void CopyTo(T[] array, int index, int count)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (index > array.Length || count > array.Length - index)
			{
				throw new ArgumentException(SR.GetString("Arg_ArrayPlusOffTooSmall"));
			}
			count += index;
			this.InOrderTreeWalk(delegate(SortedSet<T>.Node node)
			{
				if (index >= count)
				{
					return false;
				}
				T[] array2 = array;
				int index2 = index;
				index = index2 + 1;
				array2[index2] = node.Item;
				return true;
			});
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000ABCF0 File Offset: 0x000A9EF0
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int index)
		{
			SortedSet<T>.<>c__DisplayClass53_1 CS$<>8__locals1 = new SortedSet<T>.<>c__DisplayClass53_1();
			CS$<>8__locals1.index = index;
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			if (array.Rank != 1)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
			}
			if (array.GetLowerBound(0) != 0)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_NonZeroLowerBound);
			}
			if (CS$<>8__locals1.index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - CS$<>8__locals1.index < this.Count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			T[] array2 = array as T[];
			if (array2 != null)
			{
				this.CopyTo(array2, CS$<>8__locals1.index);
				return;
			}
			object[] objects = array as object[];
			if (objects == null)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
			try
			{
				this.InOrderTreeWalk(delegate(SortedSet<T>.Node node)
				{
					object[] objects = objects;
					int index2 = CS$<>8__locals1.index;
					CS$<>8__locals1.index = index2 + 1;
					objects[index2] = node.Item;
					return true;
				});
			}
			catch (ArrayTypeMismatchException)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x000ABDD0 File Offset: 0x000A9FD0
		[__DynamicallyInvokable]
		public SortedSet<T>.Enumerator GetEnumerator()
		{
			return new SortedSet<T>.Enumerator(this);
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000ABDD8 File Offset: 0x000A9FD8
		[__DynamicallyInvokable]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new SortedSet<T>.Enumerator(this);
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000ABDE5 File Offset: 0x000A9FE5
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SortedSet<T>.Enumerator(this);
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000ABDF2 File Offset: 0x000A9FF2
		private static SortedSet<T>.Node GetSibling(SortedSet<T>.Node node, SortedSet<T>.Node parent)
		{
			if (parent.Left == node)
			{
				return parent.Right;
			}
			return parent.Left;
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000ABE0C File Offset: 0x000AA00C
		private void InsertionBalance(SortedSet<T>.Node current, ref SortedSet<T>.Node parent, SortedSet<T>.Node grandParent, SortedSet<T>.Node greatGrandParent)
		{
			bool flag = grandParent.Right == parent;
			bool flag2 = parent.Right == current;
			SortedSet<T>.Node node;
			if (flag == flag2)
			{
				node = (flag2 ? SortedSet<T>.RotateLeft(grandParent) : SortedSet<T>.RotateRight(grandParent));
			}
			else
			{
				node = (flag2 ? SortedSet<T>.RotateLeftRight(grandParent) : SortedSet<T>.RotateRightLeft(grandParent));
				parent = greatGrandParent;
			}
			grandParent.IsRed = true;
			node.IsRed = false;
			this.ReplaceChildOfNodeOrRoot(greatGrandParent, grandParent, node);
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000ABE75 File Offset: 0x000AA075
		private static bool Is2Node(SortedSet<T>.Node node)
		{
			return SortedSet<T>.IsBlack(node) && SortedSet<T>.IsNullOrBlack(node.Left) && SortedSet<T>.IsNullOrBlack(node.Right);
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000ABE99 File Offset: 0x000AA099
		private static bool Is4Node(SortedSet<T>.Node node)
		{
			return SortedSet<T>.IsRed(node.Left) && SortedSet<T>.IsRed(node.Right);
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000ABEB5 File Offset: 0x000AA0B5
		private static bool IsBlack(SortedSet<T>.Node node)
		{
			return node != null && !node.IsRed;
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x000ABEC5 File Offset: 0x000AA0C5
		private static bool IsNullOrBlack(SortedSet<T>.Node node)
		{
			return node == null || !node.IsRed;
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x000ABED5 File Offset: 0x000AA0D5
		private static bool IsRed(SortedSet<T>.Node node)
		{
			return node != null && node.IsRed;
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000ABEE2 File Offset: 0x000AA0E2
		private static void Merge2Nodes(SortedSet<T>.Node parent, SortedSet<T>.Node child1, SortedSet<T>.Node child2)
		{
			parent.IsRed = false;
			child1.IsRed = true;
			child2.IsRed = true;
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000ABEF9 File Offset: 0x000AA0F9
		private void ReplaceChildOfNodeOrRoot(SortedSet<T>.Node parent, SortedSet<T>.Node child, SortedSet<T>.Node newChild)
		{
			if (parent == null)
			{
				this.root = newChild;
				return;
			}
			if (parent.Left == child)
			{
				parent.Left = newChild;
				return;
			}
			parent.Right = newChild;
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x000ABF20 File Offset: 0x000AA120
		private void ReplaceNode(SortedSet<T>.Node match, SortedSet<T>.Node parentOfMatch, SortedSet<T>.Node succesor, SortedSet<T>.Node parentOfSuccesor)
		{
			if (succesor == match)
			{
				succesor = match.Left;
			}
			else
			{
				if (succesor.Right != null)
				{
					succesor.Right.IsRed = false;
				}
				if (parentOfSuccesor != match)
				{
					parentOfSuccesor.Left = succesor.Right;
					succesor.Right = match.Right;
				}
				succesor.Left = match.Left;
			}
			if (succesor != null)
			{
				succesor.IsRed = match.IsRed;
			}
			this.ReplaceChildOfNodeOrRoot(parentOfMatch, match, succesor);
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x000ABF94 File Offset: 0x000AA194
		internal virtual SortedSet<T>.Node FindNode(T item)
		{
			int num;
			for (SortedSet<T>.Node node = this.root; node != null; node = ((num < 0) ? node.Left : node.Right))
			{
				num = this.comparer.Compare(item, node.Item);
				if (num == 0)
				{
					return node;
				}
			}
			return null;
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x000ABFDC File Offset: 0x000AA1DC
		internal virtual int InternalIndexOf(T item)
		{
			SortedSet<T>.Node node = this.root;
			int num = 0;
			while (node != null)
			{
				int num2 = this.comparer.Compare(item, node.Item);
				if (num2 == 0)
				{
					return num;
				}
				node = ((num2 < 0) ? node.Left : node.Right);
				num = ((num2 < 0) ? (2 * num + 1) : (2 * num + 2));
			}
			return -1;
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x000AC034 File Offset: 0x000AA234
		internal SortedSet<T>.Node FindRange(T from, T to)
		{
			return this.FindRange(from, to, true, true);
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x000AC040 File Offset: 0x000AA240
		internal SortedSet<T>.Node FindRange(T from, T to, bool lowerBoundActive, bool upperBoundActive)
		{
			SortedSet<T>.Node node = this.root;
			while (node != null)
			{
				if (lowerBoundActive && this.comparer.Compare(from, node.Item) > 0)
				{
					node = node.Right;
				}
				else
				{
					if (!upperBoundActive || this.comparer.Compare(to, node.Item) >= 0)
					{
						return node;
					}
					node = node.Left;
				}
			}
			return null;
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x000AC09F File Offset: 0x000AA29F
		internal void UpdateVersion()
		{
			this.version++;
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x000AC0B0 File Offset: 0x000AA2B0
		private static SortedSet<T>.Node RotateLeft(SortedSet<T>.Node node)
		{
			SortedSet<T>.Node right = node.Right;
			node.Right = right.Left;
			right.Left = node;
			return right;
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000AC0D8 File Offset: 0x000AA2D8
		private static SortedSet<T>.Node RotateLeftRight(SortedSet<T>.Node node)
		{
			SortedSet<T>.Node left = node.Left;
			SortedSet<T>.Node right = left.Right;
			node.Left = right.Right;
			right.Right = node;
			left.Right = right.Left;
			right.Left = left;
			return right;
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000AC11C File Offset: 0x000AA31C
		private static SortedSet<T>.Node RotateRight(SortedSet<T>.Node node)
		{
			SortedSet<T>.Node left = node.Left;
			node.Left = left.Right;
			left.Right = node;
			return left;
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000AC144 File Offset: 0x000AA344
		private static SortedSet<T>.Node RotateRightLeft(SortedSet<T>.Node node)
		{
			SortedSet<T>.Node right = node.Right;
			SortedSet<T>.Node left = right.Left;
			node.Right = left.Left;
			left.Left = node;
			right.Left = left.Right;
			left.Right = right;
			return left;
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000AC186 File Offset: 0x000AA386
		private static TreeRotation RotationNeeded(SortedSet<T>.Node parent, SortedSet<T>.Node current, SortedSet<T>.Node sibling)
		{
			if (SortedSet<T>.IsRed(sibling.Left))
			{
				if (parent.Left == current)
				{
					return TreeRotation.RightLeftRotation;
				}
				return TreeRotation.RightRotation;
			}
			else
			{
				if (parent.Left == current)
				{
					return TreeRotation.LeftRotation;
				}
				return TreeRotation.LeftRightRotation;
			}
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000AC1AE File Offset: 0x000AA3AE
		public static IEqualityComparer<SortedSet<T>> CreateSetComparer()
		{
			return new SortedSetEqualityComparer<T>();
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000AC1B5 File Offset: 0x000AA3B5
		public static IEqualityComparer<SortedSet<T>> CreateSetComparer(IEqualityComparer<T> memberEqualityComparer)
		{
			return new SortedSetEqualityComparer<T>(memberEqualityComparer);
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000AC1C0 File Offset: 0x000AA3C0
		internal static bool SortedSetEquals(SortedSet<T> set1, SortedSet<T> set2, IComparer<T> comparer)
		{
			if (set1 == null)
			{
				return set2 == null;
			}
			if (set2 == null)
			{
				return false;
			}
			if (SortedSet<T>.AreComparersEqual(set1, set2))
			{
				return set1.Count == set2.Count && set1.SetEquals(set2);
			}
			bool flag = false;
			foreach (T x in set1)
			{
				flag = false;
				foreach (T y in set2)
				{
					if (comparer.Compare(x, y) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000AC28C File Offset: 0x000AA48C
		private static bool AreComparersEqual(SortedSet<T> set1, SortedSet<T> set2)
		{
			return set1.Comparer.Equals(set2.Comparer);
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000AC29F File Offset: 0x000AA49F
		private static void Split4Node(SortedSet<T>.Node node)
		{
			node.IsRed = true;
			node.Left.IsRed = false;
			node.Right.IsRed = false;
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x000AC2C0 File Offset: 0x000AA4C0
		internal T[] ToArray()
		{
			T[] array = new T[this.Count];
			this.CopyTo(array);
			return array;
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x000AC2E4 File Offset: 0x000AA4E4
		[__DynamicallyInvokable]
		public void UnionWith(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			SortedSet<T>.TreeSubSet treeSubSet = this as SortedSet<T>.TreeSubSet;
			if (treeSubSet != null)
			{
				this.VersionCheck();
			}
			if (sortedSet != null && treeSubSet == null && this.count == 0)
			{
				SortedSet<T> sortedSet2 = new SortedSet<T>(sortedSet, this.comparer);
				this.root = sortedSet2.root;
				this.count = sortedSet2.count;
				this.version++;
				return;
			}
			if (sortedSet != null && treeSubSet == null && SortedSet<T>.AreComparersEqual(this, sortedSet) && sortedSet.Count > this.Count / 2)
			{
				T[] array = new T[sortedSet.Count + this.Count];
				int num = 0;
				SortedSet<T>.Enumerator enumerator = this.GetEnumerator();
				SortedSet<T>.Enumerator enumerator2 = sortedSet.GetEnumerator();
				bool flag = !enumerator.MoveNext();
				bool flag2 = !enumerator2.MoveNext();
				while (!flag && !flag2)
				{
					int num2 = this.Comparer.Compare(enumerator.Current, enumerator2.Current);
					if (num2 < 0)
					{
						array[num++] = enumerator.Current;
						flag = !enumerator.MoveNext();
					}
					else if (num2 == 0)
					{
						array[num++] = enumerator2.Current;
						flag = !enumerator.MoveNext();
						flag2 = !enumerator2.MoveNext();
					}
					else
					{
						array[num++] = enumerator2.Current;
						flag2 = !enumerator2.MoveNext();
					}
				}
				if (!flag || !flag2)
				{
					SortedSet<T>.Enumerator enumerator3 = flag ? enumerator2 : enumerator;
					do
					{
						array[num++] = enumerator3.Current;
					}
					while (enumerator3.MoveNext());
				}
				this.root = null;
				this.root = SortedSet<T>.ConstructRootFromSortedArray(array, 0, num - 1, null);
				this.count = num;
				this.version++;
				return;
			}
			this.AddAllElements(other);
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x000AC4D0 File Offset: 0x000AA6D0
		private static SortedSet<T>.Node ConstructRootFromSortedArray(T[] arr, int startIndex, int endIndex, SortedSet<T>.Node redNode)
		{
			int num = endIndex - startIndex + 1;
			if (num == 0)
			{
				return null;
			}
			SortedSet<T>.Node node;
			if (num == 1)
			{
				node = new SortedSet<T>.Node(arr[startIndex], false);
				if (redNode != null)
				{
					node.Left = redNode;
				}
			}
			else if (num == 2)
			{
				node = new SortedSet<T>.Node(arr[startIndex], false);
				node.Right = new SortedSet<T>.Node(arr[endIndex], false);
				node.Right.IsRed = true;
				if (redNode != null)
				{
					node.Left = redNode;
				}
			}
			else if (num == 3)
			{
				node = new SortedSet<T>.Node(arr[startIndex + 1], false);
				node.Left = new SortedSet<T>.Node(arr[startIndex], false);
				node.Right = new SortedSet<T>.Node(arr[endIndex], false);
				if (redNode != null)
				{
					node.Left.Left = redNode;
				}
			}
			else
			{
				int num2 = (startIndex + endIndex) / 2;
				node = new SortedSet<T>.Node(arr[num2], false);
				node.Left = SortedSet<T>.ConstructRootFromSortedArray(arr, startIndex, num2 - 1, redNode);
				if (num % 2 == 0)
				{
					node.Right = SortedSet<T>.ConstructRootFromSortedArray(arr, num2 + 2, endIndex, new SortedSet<T>.Node(arr[num2 + 1], true));
				}
				else
				{
					node.Right = SortedSet<T>.ConstructRootFromSortedArray(arr, num2 + 1, endIndex, null);
				}
			}
			return node;
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x000AC5FC File Offset: 0x000AA7FC
		[__DynamicallyInvokable]
		public virtual void IntersectWith(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.Count == 0)
			{
				return;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			SortedSet<T>.TreeSubSet treeSubSet = this as SortedSet<T>.TreeSubSet;
			if (treeSubSet != null)
			{
				this.VersionCheck();
			}
			if (sortedSet != null && treeSubSet == null && SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				T[] array = new T[this.Count];
				int num = 0;
				SortedSet<T>.Enumerator enumerator = this.GetEnumerator();
				SortedSet<T>.Enumerator enumerator2 = sortedSet.GetEnumerator();
				bool flag = !enumerator.MoveNext();
				bool flag2 = !enumerator2.MoveNext();
				T max = this.Max;
				T min = this.Min;
				while (!flag && !flag2 && this.Comparer.Compare(enumerator2.Current, max) <= 0)
				{
					int num2 = this.Comparer.Compare(enumerator.Current, enumerator2.Current);
					if (num2 < 0)
					{
						flag = !enumerator.MoveNext();
					}
					else if (num2 == 0)
					{
						array[num++] = enumerator2.Current;
						flag = !enumerator.MoveNext();
						flag2 = !enumerator2.MoveNext();
					}
					else
					{
						flag2 = !enumerator2.MoveNext();
					}
				}
				this.root = null;
				this.root = SortedSet<T>.ConstructRootFromSortedArray(array, 0, num - 1, null);
				this.count = num;
				this.version++;
				return;
			}
			this.IntersectWithEnumerable(other);
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x000AC758 File Offset: 0x000AA958
		internal virtual void IntersectWithEnumerable(IEnumerable<T> other)
		{
			List<T> list = new List<T>(this.Count);
			foreach (T item in other)
			{
				if (this.Contains(item))
				{
					list.Add(item);
					this.Remove(item);
				}
			}
			this.Clear();
			this.AddAllElements(list);
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x000AC7CC File Offset: 0x000AA9CC
		[__DynamicallyInvokable]
		public void ExceptWith(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.count == 0)
			{
				return;
			}
			if (other == this)
			{
				this.Clear();
				return;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet != null && SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				if (this.comparer.Compare(sortedSet.Max, this.Min) < 0 || this.comparer.Compare(sortedSet.Min, this.Max) > 0)
				{
					return;
				}
				T min = this.Min;
				T max = this.Max;
				using (IEnumerator<T> enumerator = other.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						T t = enumerator.Current;
						if (this.comparer.Compare(t, min) >= 0)
						{
							if (this.comparer.Compare(t, max) > 0)
							{
								break;
							}
							this.Remove(t);
						}
					}
					return;
				}
			}
			this.RemoveAllElements(other);
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x000AC8C4 File Offset: 0x000AAAC4
		[__DynamicallyInvokable]
		public void SymmetricExceptWith(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.Count == 0)
			{
				this.UnionWith(other);
				return;
			}
			if (other == this)
			{
				this.Clear();
				return;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet != null && SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				this.SymmetricExceptWithSameEC(sortedSet);
				return;
			}
			T[] array = new List<T>(other).ToArray();
			Array.Sort<T>(array, this.Comparer);
			this.SymmetricExceptWithSameEC(array);
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x000AC934 File Offset: 0x000AAB34
		internal void SymmetricExceptWithSameEC(ISet<T> other)
		{
			foreach (T item in other)
			{
				if (this.Contains(item))
				{
					this.Remove(item);
				}
				else
				{
					this.Add(item);
				}
			}
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x000AC990 File Offset: 0x000AAB90
		internal void SymmetricExceptWithSameEC(T[] other)
		{
			if (other.Length == 0)
			{
				return;
			}
			T y = other[0];
			for (int i = 0; i < other.Length; i++)
			{
				while (i < other.Length && i != 0 && this.comparer.Compare(other[i], y) == 0)
				{
					i++;
				}
				if (i >= other.Length)
				{
					break;
				}
				if (this.Contains(other[i]))
				{
					this.Remove(other[i]);
				}
				else
				{
					this.Add(other[i]);
				}
				y = other[i];
			}
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000ACA18 File Offset: 0x000AAC18
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public bool IsSubsetOf(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.Count == 0)
			{
				return true;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet != null && SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				return this.Count <= sortedSet.Count && this.IsSubsetOfSortedSetWithSameEC(sortedSet);
			}
			SortedSet<T>.ElementCount elementCount = this.CheckUniqueAndUnfoundElements(other, false);
			return elementCount.uniqueCount == this.Count && elementCount.unfoundCount >= 0;
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x000ACA90 File Offset: 0x000AAC90
		private bool IsSubsetOfSortedSetWithSameEC(SortedSet<T> asSorted)
		{
			SortedSet<T> viewBetween = asSorted.GetViewBetween(this.Min, this.Max);
			foreach (T item in this)
			{
				if (!viewBetween.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x000ACAFC File Offset: 0x000AACFC
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (other is ICollection && this.Count == 0)
			{
				return (other as ICollection).Count > 0;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet != null && SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				return this.Count < sortedSet.Count && this.IsSubsetOfSortedSetWithSameEC(sortedSet);
			}
			SortedSet<T>.ElementCount elementCount = this.CheckUniqueAndUnfoundElements(other, false);
			return elementCount.uniqueCount == this.Count && elementCount.unfoundCount > 0;
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x000ACB84 File Offset: 0x000AAD84
		[__DynamicallyInvokable]
		public bool IsSupersetOf(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (other is ICollection && (other as ICollection).Count == 0)
			{
				return true;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet == null || !SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				return this.ContainsAllElements(other);
			}
			if (this.Count < sortedSet.Count)
			{
				return false;
			}
			SortedSet<T> viewBetween = this.GetViewBetween(sortedSet.Min, sortedSet.Max);
			foreach (T item in sortedSet)
			{
				if (!viewBetween.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000ACC40 File Offset: 0x000AAE40
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.Count == 0)
			{
				return false;
			}
			if (other is ICollection && (other as ICollection).Count == 0)
			{
				return true;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet == null || !SortedSet<T>.AreComparersEqual(sortedSet, this))
			{
				SortedSet<T>.ElementCount elementCount = this.CheckUniqueAndUnfoundElements(other, true);
				return elementCount.uniqueCount < this.Count && elementCount.unfoundCount == 0;
			}
			if (sortedSet.Count >= this.Count)
			{
				return false;
			}
			SortedSet<T> viewBetween = this.GetViewBetween(sortedSet.Min, sortedSet.Max);
			foreach (T item in sortedSet)
			{
				if (!viewBetween.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000ACD24 File Offset: 0x000AAF24
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public bool SetEquals(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet != null && SortedSet<T>.AreComparersEqual(this, sortedSet))
			{
				IEnumerator<T> enumerator = this.GetEnumerator();
				IEnumerator<T> enumerator2 = sortedSet.GetEnumerator();
				bool flag = !enumerator.MoveNext();
				bool flag2 = !enumerator2.MoveNext();
				while (!flag && !flag2)
				{
					if (this.Comparer.Compare(enumerator.Current, enumerator2.Current) != 0)
					{
						return false;
					}
					flag = !enumerator.MoveNext();
					flag2 = !enumerator2.MoveNext();
				}
				return flag && flag2;
			}
			SortedSet<T>.ElementCount elementCount = this.CheckUniqueAndUnfoundElements(other, true);
			return elementCount.uniqueCount == this.Count && elementCount.unfoundCount == 0;
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000ACDE4 File Offset: 0x000AAFE4
		[__DynamicallyInvokable]
		public bool Overlaps(IEnumerable<T> other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.Count == 0)
			{
				return false;
			}
			if (other is ICollection<!0> && (other as ICollection<!0>).Count == 0)
			{
				return false;
			}
			SortedSet<T> sortedSet = other as SortedSet<T>;
			if (sortedSet != null && SortedSet<T>.AreComparersEqual(this, sortedSet) && (this.comparer.Compare(this.Min, sortedSet.Max) > 0 || this.comparer.Compare(this.Max, sortedSet.Min) < 0))
			{
				return false;
			}
			foreach (T item in other)
			{
				if (this.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x000ACEB0 File Offset: 0x000AB0B0
		[SecurityCritical]
		private unsafe SortedSet<T>.ElementCount CheckUniqueAndUnfoundElements(IEnumerable<T> other, bool returnIfUnfound)
		{
			SortedSet<T>.ElementCount result;
			if (this.Count == 0)
			{
				int num = 0;
				using (IEnumerator<T> enumerator = other.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						T t = enumerator.Current;
						num++;
					}
				}
				result.uniqueCount = 0;
				result.unfoundCount = num;
				return result;
			}
			int n = this.Count;
			int num2 = BitHelper.ToIntArrayLength(n);
			BitHelper bitHelper;
			if (num2 <= 100)
			{
				int* bitArrayPtr = stackalloc int[checked(unchecked((UIntPtr)num2) * 4)];
				bitHelper = new BitHelper(bitArrayPtr, num2);
			}
			else
			{
				int[] bitArray = new int[num2];
				bitHelper = new BitHelper(bitArray, num2);
			}
			int num3 = 0;
			int num4 = 0;
			foreach (T item in other)
			{
				int num5 = this.InternalIndexOf(item);
				if (num5 >= 0)
				{
					if (!bitHelper.IsMarked(num5))
					{
						bitHelper.MarkBit(num5);
						num4++;
					}
				}
				else
				{
					num3++;
					if (returnIfUnfound)
					{
						break;
					}
				}
			}
			result.uniqueCount = num4;
			result.unfoundCount = num3;
			return result;
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000ACFD8 File Offset: 0x000AB1D8
		[__DynamicallyInvokable]
		public int RemoveWhere(Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			List<T> matches = new List<T>(this.Count);
			this.BreadthFirstTreeWalk(delegate(SortedSet<T>.Node n)
			{
				if (match(n.Item))
				{
					matches.Add(n.Item);
				}
				return true;
			});
			int num = 0;
			for (int i = matches.Count - 1; i >= 0; i--)
			{
				if (this.Remove(matches[i]))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x000AD05C File Offset: 0x000AB25C
		[__DynamicallyInvokable]
		public T Min
		{
			[__DynamicallyInvokable]
			get
			{
				T ret = default(T);
				this.InOrderTreeWalk(delegate(SortedSet<T>.Node n)
				{
					ret = n.Item;
					return false;
				});
				return ret;
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x000AD094 File Offset: 0x000AB294
		[__DynamicallyInvokable]
		public T Max
		{
			[__DynamicallyInvokable]
			get
			{
				T ret = default(T);
				this.InOrderTreeWalk(delegate(SortedSet<T>.Node n)
				{
					ret = n.Item;
					return false;
				}, true);
				return ret;
			}
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000AD0CD File Offset: 0x000AB2CD
		[__DynamicallyInvokable]
		public IEnumerable<T> Reverse()
		{
			SortedSet<T>.Enumerator e = new SortedSet<T>.Enumerator(this, true);
			while (e.MoveNext())
			{
				T t = e.Current;
				yield return t;
			}
			yield break;
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x000AD0DD File Offset: 0x000AB2DD
		[__DynamicallyInvokable]
		public virtual SortedSet<T> GetViewBetween(T lowerValue, T upperValue)
		{
			if (this.Comparer.Compare(lowerValue, upperValue) > 0)
			{
				throw new ArgumentException("lowerBound is greater than upperBound");
			}
			return new SortedSet<T>.TreeSubSet(this, lowerValue, upperValue, true, true);
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x000AD104 File Offset: 0x000AB304
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000AD110 File Offset: 0x000AB310
		protected virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.info);
			}
			info.AddValue("Count", this.count);
			info.AddValue("Comparer", this.comparer, typeof(IComparer<T>));
			info.AddValue("Version", this.version);
			if (this.root != null)
			{
				T[] array = new T[this.Count];
				this.CopyTo(array, 0);
				info.AddValue("Items", array, typeof(T[]));
			}
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000AD195 File Offset: 0x000AB395
		void IDeserializationCallback.OnDeserialization(object sender)
		{
			this.OnDeserialization(sender);
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x000AD1A0 File Offset: 0x000AB3A0
		protected virtual void OnDeserialization(object sender)
		{
			if (this.comparer != null)
			{
				return;
			}
			if (this.siInfo == null)
			{
				ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_InvalidOnDeser);
			}
			this.comparer = (IComparer<T>)this.siInfo.GetValue("Comparer", typeof(IComparer<T>));
			int @int = this.siInfo.GetInt32("Count");
			if (@int != 0)
			{
				T[] array = (T[])this.siInfo.GetValue("Items", typeof(T[]));
				if (array == null)
				{
					ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_MissingValues);
				}
				for (int i = 0; i < array.Length; i++)
				{
					this.Add(array[i]);
				}
			}
			this.version = this.siInfo.GetInt32("Version");
			if (this.count != @int)
			{
				ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_MismatchedCount);
			}
			this.siInfo = null;
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x000AD270 File Offset: 0x000AB470
		public bool TryGetValue(T equalValue, out T actualValue)
		{
			SortedSet<T>.Node node = this.FindNode(equalValue);
			if (node != null)
			{
				actualValue = node.Item;
				return true;
			}
			actualValue = default(T);
			return false;
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000AD2A0 File Offset: 0x000AB4A0
		private static int log2(int value)
		{
			int num = 0;
			while (value > 0)
			{
				num++;
				value >>= 1;
			}
			return num;
		}

		// Token: 0x04002016 RID: 8214
		private SortedSet<T>.Node root;

		// Token: 0x04002017 RID: 8215
		private IComparer<T> comparer;

		// Token: 0x04002018 RID: 8216
		private int count;

		// Token: 0x04002019 RID: 8217
		private int version;

		// Token: 0x0400201A RID: 8218
		private object _syncRoot;

		// Token: 0x0400201B RID: 8219
		private const string ComparerName = "Comparer";

		// Token: 0x0400201C RID: 8220
		private const string CountName = "Count";

		// Token: 0x0400201D RID: 8221
		private const string ItemsName = "Items";

		// Token: 0x0400201E RID: 8222
		private const string VersionName = "Version";

		// Token: 0x0400201F RID: 8223
		private const string TreeName = "Tree";

		// Token: 0x04002020 RID: 8224
		private const string NodeValueName = "Item";

		// Token: 0x04002021 RID: 8225
		private const string EnumStartName = "EnumStarted";

		// Token: 0x04002022 RID: 8226
		private const string ReverseName = "Reverse";

		// Token: 0x04002023 RID: 8227
		private const string EnumVersionName = "EnumVersion";

		// Token: 0x04002024 RID: 8228
		private const string minName = "Min";

		// Token: 0x04002025 RID: 8229
		private const string maxName = "Max";

		// Token: 0x04002026 RID: 8230
		private const string lBoundActiveName = "lBoundActive";

		// Token: 0x04002027 RID: 8231
		private const string uBoundActiveName = "uBoundActive";

		// Token: 0x04002028 RID: 8232
		private SerializationInfo siInfo;

		// Token: 0x04002029 RID: 8233
		internal const int StackAllocThreshold = 100;

		// Token: 0x020007FE RID: 2046
		[Serializable]
		internal sealed class TreeSubSet : SortedSet<T>, ISerializable, IDeserializationCallback
		{
			// Token: 0x06004480 RID: 17536 RVA: 0x0011E924 File Offset: 0x0011CB24
			public TreeSubSet(SortedSet<T> Underlying, T Min, T Max, bool lowerBoundActive, bool upperBoundActive) : base(Underlying.Comparer)
			{
				this.underlying = Underlying;
				this.min = Min;
				this.max = Max;
				this.lBoundActive = lowerBoundActive;
				this.uBoundActive = upperBoundActive;
				this.root = this.underlying.FindRange(this.min, this.max, this.lBoundActive, this.uBoundActive);
				this.count = 0;
				this.version = -1;
				this.VersionCheckImpl();
			}

			// Token: 0x06004481 RID: 17537 RVA: 0x0011E99F File Offset: 0x0011CB9F
			private TreeSubSet()
			{
				this.comparer = null;
			}

			// Token: 0x06004482 RID: 17538 RVA: 0x0011E9AE File Offset: 0x0011CBAE
			private TreeSubSet(SerializationInfo info, StreamingContext context)
			{
				this.siInfo = info;
				this.OnDeserializationImpl(info);
			}

			// Token: 0x06004483 RID: 17539 RVA: 0x0011E9C4 File Offset: 0x0011CBC4
			internal override bool AddIfNotPresent(T item)
			{
				if (!this.IsWithinRange(item))
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.collection);
				}
				bool result = this.underlying.AddIfNotPresent(item);
				this.VersionCheck();
				return result;
			}

			// Token: 0x06004484 RID: 17540 RVA: 0x0011E9F4 File Offset: 0x0011CBF4
			public override bool Contains(T item)
			{
				this.VersionCheck();
				return base.Contains(item);
			}

			// Token: 0x06004485 RID: 17541 RVA: 0x0011EA04 File Offset: 0x0011CC04
			internal override bool DoRemove(T item)
			{
				if (!this.IsWithinRange(item))
				{
					return false;
				}
				bool result = this.underlying.Remove(item);
				this.VersionCheck();
				return result;
			}

			// Token: 0x06004486 RID: 17542 RVA: 0x0011EA30 File Offset: 0x0011CC30
			public override void Clear()
			{
				if (this.count == 0)
				{
					return;
				}
				List<T> toRemove = new List<T>();
				this.BreadthFirstTreeWalk(delegate(SortedSet<T>.Node n)
				{
					toRemove.Add(n.Item);
					return true;
				});
				while (toRemove.Count != 0)
				{
					this.underlying.Remove(toRemove[toRemove.Count - 1]);
					toRemove.RemoveAt(toRemove.Count - 1);
				}
				this.root = null;
				this.count = 0;
				this.version = this.underlying.version;
			}

			// Token: 0x06004487 RID: 17543 RVA: 0x0011EAD4 File Offset: 0x0011CCD4
			internal override bool IsWithinRange(T item)
			{
				int num = this.lBoundActive ? base.Comparer.Compare(this.min, item) : -1;
				if (num > 0)
				{
					return false;
				}
				num = (this.uBoundActive ? base.Comparer.Compare(this.max, item) : 1);
				return num >= 0;
			}

			// Token: 0x06004488 RID: 17544 RVA: 0x0011EB2C File Offset: 0x0011CD2C
			internal override bool InOrderTreeWalk(TreeWalkPredicate<T> action, bool reverse)
			{
				this.VersionCheck();
				if (this.root == null)
				{
					return true;
				}
				Stack<SortedSet<T>.Node> stack = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(this.count + 1));
				SortedSet<T>.Node node = this.root;
				while (node != null)
				{
					if (this.IsWithinRange(node.Item))
					{
						stack.Push(node);
						node = (reverse ? node.Right : node.Left);
					}
					else if (this.lBoundActive && base.Comparer.Compare(this.min, node.Item) > 0)
					{
						node = node.Right;
					}
					else
					{
						node = node.Left;
					}
				}
				while (stack.Count != 0)
				{
					node = stack.Pop();
					if (!action(node))
					{
						return false;
					}
					SortedSet<T>.Node node2 = reverse ? node.Left : node.Right;
					while (node2 != null)
					{
						if (this.IsWithinRange(node2.Item))
						{
							stack.Push(node2);
							node2 = (reverse ? node2.Right : node2.Left);
						}
						else if (this.lBoundActive && base.Comparer.Compare(this.min, node2.Item) > 0)
						{
							node2 = node2.Right;
						}
						else
						{
							node2 = node2.Left;
						}
					}
				}
				return true;
			}

			// Token: 0x06004489 RID: 17545 RVA: 0x0011EC5C File Offset: 0x0011CE5C
			internal override bool BreadthFirstTreeWalk(TreeWalkPredicate<T> action)
			{
				this.VersionCheck();
				if (this.root == null)
				{
					return true;
				}
				List<SortedSet<T>.Node> list = new List<SortedSet<T>.Node>();
				list.Add(this.root);
				while (list.Count != 0)
				{
					SortedSet<T>.Node node = list[0];
					list.RemoveAt(0);
					if (this.IsWithinRange(node.Item) && !action(node))
					{
						return false;
					}
					if (node.Left != null && (!this.lBoundActive || base.Comparer.Compare(this.min, node.Item) < 0))
					{
						list.Add(node.Left);
					}
					if (node.Right != null && (!this.uBoundActive || base.Comparer.Compare(this.max, node.Item) > 0))
					{
						list.Add(node.Right);
					}
				}
				return true;
			}

			// Token: 0x0600448A RID: 17546 RVA: 0x0011ED30 File Offset: 0x0011CF30
			internal override SortedSet<T>.Node FindNode(T item)
			{
				if (!this.IsWithinRange(item))
				{
					return null;
				}
				this.VersionCheck();
				return base.FindNode(item);
			}

			// Token: 0x0600448B RID: 17547 RVA: 0x0011ED4C File Offset: 0x0011CF4C
			internal override int InternalIndexOf(T item)
			{
				int num = -1;
				foreach (T y in this)
				{
					num++;
					if (base.Comparer.Compare(item, y) == 0)
					{
						return num;
					}
				}
				return -1;
			}

			// Token: 0x0600448C RID: 17548 RVA: 0x0011EDB0 File Offset: 0x0011CFB0
			internal override void VersionCheck()
			{
				this.VersionCheckImpl();
			}

			// Token: 0x0600448D RID: 17549 RVA: 0x0011EDB8 File Offset: 0x0011CFB8
			private void VersionCheckImpl()
			{
				if (this.version != this.underlying.version)
				{
					this.root = this.underlying.FindRange(this.min, this.max, this.lBoundActive, this.uBoundActive);
					this.version = this.underlying.version;
					this.count = 0;
					base.InOrderTreeWalk(delegate(SortedSet<T>.Node n)
					{
						this.count++;
						return true;
					});
				}
			}

			// Token: 0x0600448E RID: 17550 RVA: 0x0011EE2C File Offset: 0x0011D02C
			public override SortedSet<T> GetViewBetween(T lowerValue, T upperValue)
			{
				if (this.lBoundActive && base.Comparer.Compare(this.min, lowerValue) > 0)
				{
					throw new ArgumentOutOfRangeException("lowerValue");
				}
				if (this.uBoundActive && base.Comparer.Compare(this.max, upperValue) < 0)
				{
					throw new ArgumentOutOfRangeException("upperValue");
				}
				return (SortedSet<T>.TreeSubSet)this.underlying.GetViewBetween(lowerValue, upperValue);
			}

			// Token: 0x0600448F RID: 17551 RVA: 0x0011EEA0 File Offset: 0x0011D0A0
			internal override void IntersectWithEnumerable(IEnumerable<T> other)
			{
				List<T> list = new List<T>(base.Count);
				foreach (T item in other)
				{
					if (this.Contains(item))
					{
						list.Add(item);
						base.Remove(item);
					}
				}
				this.Clear();
				base.AddAllElements(list);
			}

			// Token: 0x06004490 RID: 17552 RVA: 0x0011EF14 File Offset: 0x0011D114
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				this.GetObjectData(info, context);
			}

			// Token: 0x06004491 RID: 17553 RVA: 0x0011EF20 File Offset: 0x0011D120
			protected override void GetObjectData(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.info);
				}
				info.AddValue("Max", this.max, typeof(T));
				info.AddValue("Min", this.min, typeof(T));
				info.AddValue("lBoundActive", this.lBoundActive);
				info.AddValue("uBoundActive", this.uBoundActive);
				base.GetObjectData(info, context);
			}

			// Token: 0x06004492 RID: 17554 RVA: 0x0011EFA0 File Offset: 0x0011D1A0
			void IDeserializationCallback.OnDeserialization(object sender)
			{
			}

			// Token: 0x06004493 RID: 17555 RVA: 0x0011EFA2 File Offset: 0x0011D1A2
			protected override void OnDeserialization(object sender)
			{
				this.OnDeserializationImpl(sender);
			}

			// Token: 0x06004494 RID: 17556 RVA: 0x0011EFAC File Offset: 0x0011D1AC
			private void OnDeserializationImpl(object sender)
			{
				if (this.siInfo == null)
				{
					ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_InvalidOnDeser);
				}
				this.comparer = (IComparer<T>)this.siInfo.GetValue("Comparer", typeof(IComparer<T>));
				int @int = this.siInfo.GetInt32("Count");
				this.max = (T)((object)this.siInfo.GetValue("Max", typeof(T)));
				this.min = (T)((object)this.siInfo.GetValue("Min", typeof(T)));
				this.lBoundActive = this.siInfo.GetBoolean("lBoundActive");
				this.uBoundActive = this.siInfo.GetBoolean("uBoundActive");
				this.underlying = new SortedSet<T>();
				if (@int != 0)
				{
					T[] array = (T[])this.siInfo.GetValue("Items", typeof(T[]));
					if (array == null)
					{
						ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_MissingValues);
					}
					for (int i = 0; i < array.Length; i++)
					{
						this.underlying.Add(array[i]);
					}
				}
				this.underlying.version = this.siInfo.GetInt32("Version");
				this.count = this.underlying.count;
				this.version = this.underlying.version - 1;
				this.VersionCheck();
				if (this.count != @int)
				{
					ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_MismatchedCount);
				}
				this.siInfo = null;
			}

			// Token: 0x04003520 RID: 13600
			private SortedSet<T> underlying;

			// Token: 0x04003521 RID: 13601
			private T min;

			// Token: 0x04003522 RID: 13602
			private T max;

			// Token: 0x04003523 RID: 13603
			private bool lBoundActive;

			// Token: 0x04003524 RID: 13604
			private bool uBoundActive;
		}

		// Token: 0x020007FF RID: 2047
		internal class Node
		{
			// Token: 0x06004496 RID: 17558 RVA: 0x0011F137 File Offset: 0x0011D337
			public Node(T item)
			{
				this.Item = item;
				this.IsRed = true;
			}

			// Token: 0x06004497 RID: 17559 RVA: 0x0011F14D File Offset: 0x0011D34D
			public Node(T item, bool isRed)
			{
				this.Item = item;
				this.IsRed = isRed;
			}

			// Token: 0x04003525 RID: 13605
			public bool IsRed;

			// Token: 0x04003526 RID: 13606
			public T Item;

			// Token: 0x04003527 RID: 13607
			public SortedSet<T>.Node Left;

			// Token: 0x04003528 RID: 13608
			public SortedSet<T>.Node Right;
		}

		// Token: 0x02000800 RID: 2048
		[__DynamicallyInvokable]
		[Serializable]
		public struct Enumerator : IEnumerator<!0>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
		{
			// Token: 0x06004498 RID: 17560 RVA: 0x0011F164 File Offset: 0x0011D364
			internal Enumerator(SortedSet<T> set)
			{
				this.tree = set;
				this.tree.VersionCheck();
				this.version = this.tree.version;
				this.stack = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(set.Count + 1));
				this.current = null;
				this.reverse = false;
				this.siInfo = null;
				this.Intialize();
			}

			// Token: 0x06004499 RID: 17561 RVA: 0x0011F1CC File Offset: 0x0011D3CC
			internal Enumerator(SortedSet<T> set, bool reverse)
			{
				this.tree = set;
				this.tree.VersionCheck();
				this.version = this.tree.version;
				this.stack = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(set.Count + 1));
				this.current = null;
				this.reverse = reverse;
				this.siInfo = null;
				this.Intialize();
			}

			// Token: 0x0600449A RID: 17562 RVA: 0x0011F231 File Offset: 0x0011D431
			private Enumerator(SerializationInfo info, StreamingContext context)
			{
				this.tree = null;
				this.version = -1;
				this.current = null;
				this.reverse = false;
				this.stack = null;
				this.siInfo = info;
			}

			// Token: 0x0600449B RID: 17563 RVA: 0x0011F25D File Offset: 0x0011D45D
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				this.GetObjectData(info, context);
			}

			// Token: 0x0600449C RID: 17564 RVA: 0x0011F268 File Offset: 0x0011D468
			private void GetObjectData(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.info);
				}
				info.AddValue("Tree", this.tree, typeof(SortedSet<T>));
				info.AddValue("EnumVersion", this.version);
				info.AddValue("Reverse", this.reverse);
				info.AddValue("EnumStarted", !this.NotStartedOrEnded);
				info.AddValue("Item", (this.current == null) ? SortedSet<T>.Enumerator.dummyNode.Item : this.current.Item, typeof(T));
			}

			// Token: 0x0600449D RID: 17565 RVA: 0x0011F308 File Offset: 0x0011D508
			void IDeserializationCallback.OnDeserialization(object sender)
			{
				this.OnDeserialization(sender);
			}

			// Token: 0x0600449E RID: 17566 RVA: 0x0011F314 File Offset: 0x0011D514
			private void OnDeserialization(object sender)
			{
				if (this.siInfo == null)
				{
					ThrowHelper.ThrowSerializationException(ExceptionResource.Serialization_InvalidOnDeser);
				}
				this.tree = (SortedSet<T>)this.siInfo.GetValue("Tree", typeof(SortedSet<T>));
				this.version = this.siInfo.GetInt32("EnumVersion");
				this.reverse = this.siInfo.GetBoolean("Reverse");
				bool boolean = this.siInfo.GetBoolean("EnumStarted");
				this.stack = new Stack<SortedSet<T>.Node>(2 * SortedSet<T>.log2(this.tree.Count + 1));
				this.current = null;
				if (boolean)
				{
					T y = (T)((object)this.siInfo.GetValue("Item", typeof(T)));
					this.Intialize();
					while (this.MoveNext() && this.tree.Comparer.Compare(this.Current, y) != 0)
					{
					}
				}
			}

			// Token: 0x0600449F RID: 17567 RVA: 0x0011F404 File Offset: 0x0011D604
			private void Intialize()
			{
				this.current = null;
				SortedSet<T>.Node node = this.tree.root;
				while (node != null)
				{
					SortedSet<T>.Node node2 = this.reverse ? node.Right : node.Left;
					SortedSet<T>.Node node3 = this.reverse ? node.Left : node.Right;
					if (this.tree.IsWithinRange(node.Item))
					{
						this.stack.Push(node);
						node = node2;
					}
					else if (node2 == null || !this.tree.IsWithinRange(node2.Item))
					{
						node = node3;
					}
					else
					{
						node = node2;
					}
				}
			}

			// Token: 0x060044A0 RID: 17568 RVA: 0x0011F49C File Offset: 0x0011D69C
			[__DynamicallyInvokable]
			public bool MoveNext()
			{
				this.tree.VersionCheck();
				if (this.version != this.tree.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.stack.Count == 0)
				{
					this.current = null;
					return false;
				}
				this.current = this.stack.Pop();
				SortedSet<T>.Node node = this.reverse ? this.current.Left : this.current.Right;
				while (node != null)
				{
					SortedSet<T>.Node node2 = this.reverse ? node.Right : node.Left;
					SortedSet<T>.Node node3 = this.reverse ? node.Left : node.Right;
					if (this.tree.IsWithinRange(node.Item))
					{
						this.stack.Push(node);
						node = node2;
					}
					else if (node3 == null || !this.tree.IsWithinRange(node3.Item))
					{
						node = node2;
					}
					else
					{
						node = node3;
					}
				}
				return true;
			}

			// Token: 0x060044A1 RID: 17569 RVA: 0x0011F58D File Offset: 0x0011D78D
			[__DynamicallyInvokable]
			public void Dispose()
			{
			}

			// Token: 0x17000F91 RID: 3985
			// (get) Token: 0x060044A2 RID: 17570 RVA: 0x0011F590 File Offset: 0x0011D790
			[__DynamicallyInvokable]
			public T Current
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.current != null)
					{
						return this.current.Item;
					}
					return default(T);
				}
			}

			// Token: 0x17000F92 RID: 3986
			// (get) Token: 0x060044A3 RID: 17571 RVA: 0x0011F5BA File Offset: 0x0011D7BA
			[__DynamicallyInvokable]
			object IEnumerator.Current
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.current == null)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.current.Item;
				}
			}

			// Token: 0x17000F93 RID: 3987
			// (get) Token: 0x060044A4 RID: 17572 RVA: 0x0011F5DB File Offset: 0x0011D7DB
			internal bool NotStartedOrEnded
			{
				get
				{
					return this.current == null;
				}
			}

			// Token: 0x060044A5 RID: 17573 RVA: 0x0011F5E6 File Offset: 0x0011D7E6
			internal void Reset()
			{
				if (this.version != this.tree.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.stack.Clear();
				this.Intialize();
			}

			// Token: 0x060044A6 RID: 17574 RVA: 0x0011F613 File Offset: 0x0011D813
			[__DynamicallyInvokable]
			void IEnumerator.Reset()
			{
				this.Reset();
			}

			// Token: 0x04003529 RID: 13609
			private SortedSet<T> tree;

			// Token: 0x0400352A RID: 13610
			private int version;

			// Token: 0x0400352B RID: 13611
			private Stack<SortedSet<T>.Node> stack;

			// Token: 0x0400352C RID: 13612
			private SortedSet<T>.Node current;

			// Token: 0x0400352D RID: 13613
			private static SortedSet<T>.Node dummyNode = new SortedSet<T>.Node(default(T));

			// Token: 0x0400352E RID: 13614
			private bool reverse;

			// Token: 0x0400352F RID: 13615
			private SerializationInfo siInfo;
		}

		// Token: 0x02000801 RID: 2049
		internal struct ElementCount
		{
			// Token: 0x04003530 RID: 13616
			internal int uniqueCount;

			// Token: 0x04003531 RID: 13617
			internal int unfoundCount;
		}
	}
}

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections.Generic
{
	// Token: 0x020003C1 RID: 961
	[ComVisible(false)]
	[DebuggerTypeProxy(typeof(System_CollectionDebugView<>))]
	[DebuggerDisplay("Count = {Count}")]
	[__DynamicallyInvokable]
	[Serializable]
	public class LinkedList<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
	{
		// Token: 0x06002411 RID: 9233 RVA: 0x000A8EC0 File Offset: 0x000A70C0
		[__DynamicallyInvokable]
		public LinkedList()
		{
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000A8EC8 File Offset: 0x000A70C8
		[__DynamicallyInvokable]
		public LinkedList(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			foreach (T value in collection)
			{
				this.AddLast(value);
			}
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000A8F28 File Offset: 0x000A7128
		protected LinkedList(SerializationInfo info, StreamingContext context)
		{
			this.siInfo = info;
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x000A8F37 File Offset: 0x000A7137
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x000A8F3F File Offset: 0x000A713F
		[__DynamicallyInvokable]
		public LinkedListNode<T> First
		{
			[__DynamicallyInvokable]
			get
			{
				return this.head;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x000A8F47 File Offset: 0x000A7147
		[__DynamicallyInvokable]
		public LinkedListNode<T> Last
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.head != null)
				{
					return this.head.prev;
				}
				return null;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x000A8F5E File Offset: 0x000A715E
		[__DynamicallyInvokable]
		bool ICollection<!0>.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000A8F61 File Offset: 0x000A7161
		[__DynamicallyInvokable]
		void ICollection<!0>.Add(T value)
		{
			this.AddLast(value);
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000A8F6C File Offset: 0x000A716C
		[__DynamicallyInvokable]
		public LinkedListNode<T> AddAfter(LinkedListNode<T> node, T value)
		{
			this.ValidateNode(node);
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(node.list, value);
			this.InternalInsertNodeBefore(node.next, linkedListNode);
			return linkedListNode;
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000A8F9B File Offset: 0x000A719B
		[__DynamicallyInvokable]
		public void AddAfter(LinkedListNode<T> node, LinkedListNode<T> newNode)
		{
			this.ValidateNode(node);
			this.ValidateNewNode(newNode);
			this.InternalInsertNodeBefore(node.next, newNode);
			newNode.list = this;
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000A8FC0 File Offset: 0x000A71C0
		[__DynamicallyInvokable]
		public LinkedListNode<T> AddBefore(LinkedListNode<T> node, T value)
		{
			this.ValidateNode(node);
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(node.list, value);
			this.InternalInsertNodeBefore(node, linkedListNode);
			if (node == this.head)
			{
				this.head = linkedListNode;
			}
			return linkedListNode;
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x000A8FFA File Offset: 0x000A71FA
		[__DynamicallyInvokable]
		public void AddBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
		{
			this.ValidateNode(node);
			this.ValidateNewNode(newNode);
			this.InternalInsertNodeBefore(node, newNode);
			newNode.list = this;
			if (node == this.head)
			{
				this.head = newNode;
			}
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x000A902C File Offset: 0x000A722C
		[__DynamicallyInvokable]
		public LinkedListNode<T> AddFirst(T value)
		{
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(this, value);
			if (this.head == null)
			{
				this.InternalInsertNodeToEmptyList(linkedListNode);
			}
			else
			{
				this.InternalInsertNodeBefore(this.head, linkedListNode);
				this.head = linkedListNode;
			}
			return linkedListNode;
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x000A9067 File Offset: 0x000A7267
		[__DynamicallyInvokable]
		public void AddFirst(LinkedListNode<T> node)
		{
			this.ValidateNewNode(node);
			if (this.head == null)
			{
				this.InternalInsertNodeToEmptyList(node);
			}
			else
			{
				this.InternalInsertNodeBefore(this.head, node);
				this.head = node;
			}
			node.list = this;
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000A909C File Offset: 0x000A729C
		[__DynamicallyInvokable]
		public LinkedListNode<T> AddLast(T value)
		{
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(this, value);
			if (this.head == null)
			{
				this.InternalInsertNodeToEmptyList(linkedListNode);
			}
			else
			{
				this.InternalInsertNodeBefore(this.head, linkedListNode);
			}
			return linkedListNode;
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x000A90D0 File Offset: 0x000A72D0
		[__DynamicallyInvokable]
		public void AddLast(LinkedListNode<T> node)
		{
			this.ValidateNewNode(node);
			if (this.head == null)
			{
				this.InternalInsertNodeToEmptyList(node);
			}
			else
			{
				this.InternalInsertNodeBefore(this.head, node);
			}
			node.list = this;
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x000A9100 File Offset: 0x000A7300
		[__DynamicallyInvokable]
		public void Clear()
		{
			LinkedListNode<T> next = this.head;
			while (next != null)
			{
				LinkedListNode<T> linkedListNode = next;
				next = next.Next;
				linkedListNode.Invalidate();
			}
			this.head = null;
			this.count = 0;
			this.version++;
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x000A9144 File Offset: 0x000A7344
		[__DynamicallyInvokable]
		public bool Contains(T value)
		{
			return this.Find(value) != null;
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x000A9150 File Offset: 0x000A7350
		[__DynamicallyInvokable]
		public void CopyTo(T[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index > array.Length)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("IndexOutOfRange", new object[]
				{
					index
				}));
			}
			if (array.Length - index < this.Count)
			{
				throw new ArgumentException(SR.GetString("Arg_InsufficientSpace"));
			}
			LinkedListNode<T> next = this.head;
			if (next != null)
			{
				do
				{
					array[index++] = next.item;
					next = next.next;
				}
				while (next != this.head);
			}
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x000A91E4 File Offset: 0x000A73E4
		[__DynamicallyInvokable]
		public LinkedListNode<T> Find(T value)
		{
			LinkedListNode<T> next = this.head;
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			if (next != null)
			{
				if (value != null)
				{
					while (!@default.Equals(next.item, value))
					{
						next = next.next;
						if (next == this.head)
						{
							goto IL_5A;
						}
					}
					return next;
				}
				while (next.item != null)
				{
					next = next.next;
					if (next == this.head)
					{
						goto IL_5A;
					}
				}
				return next;
			}
			IL_5A:
			return null;
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x000A924C File Offset: 0x000A744C
		[__DynamicallyInvokable]
		public LinkedListNode<T> FindLast(T value)
		{
			if (this.head == null)
			{
				return null;
			}
			LinkedListNode<T> prev = this.head.prev;
			LinkedListNode<T> linkedListNode = prev;
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			if (linkedListNode != null)
			{
				if (value != null)
				{
					while (!@default.Equals(linkedListNode.item, value))
					{
						linkedListNode = linkedListNode.prev;
						if (linkedListNode == prev)
						{
							goto IL_61;
						}
					}
					return linkedListNode;
				}
				while (linkedListNode.item != null)
				{
					linkedListNode = linkedListNode.prev;
					if (linkedListNode == prev)
					{
						goto IL_61;
					}
				}
				return linkedListNode;
			}
			IL_61:
			return null;
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x000A92BB File Offset: 0x000A74BB
		[__DynamicallyInvokable]
		public LinkedList<T>.Enumerator GetEnumerator()
		{
			return new LinkedList<T>.Enumerator(this);
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x000A92C3 File Offset: 0x000A74C3
		[__DynamicallyInvokable]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x000A92D0 File Offset: 0x000A74D0
		[__DynamicallyInvokable]
		public bool Remove(T value)
		{
			LinkedListNode<T> linkedListNode = this.Find(value);
			if (linkedListNode != null)
			{
				this.InternalRemoveNode(linkedListNode);
				return true;
			}
			return false;
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000A92F2 File Offset: 0x000A74F2
		[__DynamicallyInvokable]
		public void Remove(LinkedListNode<T> node)
		{
			this.ValidateNode(node);
			this.InternalRemoveNode(node);
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000A9302 File Offset: 0x000A7502
		[__DynamicallyInvokable]
		public void RemoveFirst()
		{
			if (this.head == null)
			{
				throw new InvalidOperationException(SR.GetString("LinkedListEmpty"));
			}
			this.InternalRemoveNode(this.head);
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000A9328 File Offset: 0x000A7528
		[__DynamicallyInvokable]
		public void RemoveLast()
		{
			if (this.head == null)
			{
				throw new InvalidOperationException(SR.GetString("LinkedListEmpty"));
			}
			this.InternalRemoveNode(this.head.prev);
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000A9354 File Offset: 0x000A7554
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("Version", this.version);
			info.AddValue("Count", this.count);
			if (this.count != 0)
			{
				T[] array = new T[this.Count];
				this.CopyTo(array, 0);
				info.AddValue("Data", array, typeof(T[]));
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000A93C4 File Offset: 0x000A75C4
		public virtual void OnDeserialization(object sender)
		{
			if (this.siInfo == null)
			{
				return;
			}
			int @int = this.siInfo.GetInt32("Version");
			int int2 = this.siInfo.GetInt32("Count");
			if (int2 != 0)
			{
				T[] array = (T[])this.siInfo.GetValue("Data", typeof(T[]));
				if (array == null)
				{
					throw new SerializationException(SR.GetString("Serialization_MissingValues"));
				}
				for (int i = 0; i < array.Length; i++)
				{
					this.AddLast(array[i]);
				}
			}
			else
			{
				this.head = null;
			}
			this.version = @int;
			this.siInfo = null;
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x000A9468 File Offset: 0x000A7668
		private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
		{
			newNode.next = node;
			newNode.prev = node.prev;
			node.prev.next = newNode;
			node.prev = newNode;
			this.version++;
			this.count++;
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000A94B7 File Offset: 0x000A76B7
		private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode)
		{
			newNode.next = newNode;
			newNode.prev = newNode;
			this.head = newNode;
			this.version++;
			this.count++;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000A94EC File Offset: 0x000A76EC
		internal void InternalRemoveNode(LinkedListNode<T> node)
		{
			if (node.next == node)
			{
				this.head = null;
			}
			else
			{
				node.next.prev = node.prev;
				node.prev.next = node.next;
				if (this.head == node)
				{
					this.head = node.next;
				}
			}
			node.Invalidate();
			this.count--;
			this.version++;
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000A9564 File Offset: 0x000A7764
		internal void ValidateNewNode(LinkedListNode<T> node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.list != null)
			{
				throw new InvalidOperationException(SR.GetString("LinkedListNodeIsAttached"));
			}
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000A958C File Offset: 0x000A778C
		internal void ValidateNode(LinkedListNode<T> node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.list != this)
			{
				throw new InvalidOperationException(SR.GetString("ExternalLinkedListNode"));
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x000A95B5 File Offset: 0x000A77B5
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x000A95B8 File Offset: 0x000A77B8
		[__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[__DynamicallyInvokable]
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x000A95DC File Offset: 0x000A77DC
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_MultiRank"));
			}
			if (array.GetLowerBound(0) != 0)
			{
				throw new ArgumentException(SR.GetString("Arg_NonZeroLowerBound"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("IndexOutOfRange", new object[]
				{
					index
				}));
			}
			if (array.Length - index < this.Count)
			{
				throw new ArgumentException(SR.GetString("Arg_InsufficientSpace"));
			}
			T[] array2 = array as T[];
			if (array2 != null)
			{
				this.CopyTo(array2, index);
				return;
			}
			Type elementType = array.GetType().GetElementType();
			Type typeFromHandle = typeof(T);
			if (!elementType.IsAssignableFrom(typeFromHandle) && !typeFromHandle.IsAssignableFrom(elementType))
			{
				throw new ArgumentException(SR.GetString("Invalid_Array_Type"));
			}
			object[] array3 = array as object[];
			if (array3 == null)
			{
				throw new ArgumentException(SR.GetString("Invalid_Array_Type"));
			}
			LinkedListNode<T> next = this.head;
			try
			{
				if (next != null)
				{
					do
					{
						array3[index++] = next.item;
						next = next.next;
					}
					while (next != this.head);
				}
			}
			catch (ArrayTypeMismatchException)
			{
				throw new ArgumentException(SR.GetString("Invalid_Array_Type"));
			}
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x000A9730 File Offset: 0x000A7930
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001FE5 RID: 8165
		internal LinkedListNode<T> head;

		// Token: 0x04001FE6 RID: 8166
		internal int count;

		// Token: 0x04001FE7 RID: 8167
		internal int version;

		// Token: 0x04001FE8 RID: 8168
		private object _syncRoot;

		// Token: 0x04001FE9 RID: 8169
		private SerializationInfo siInfo;

		// Token: 0x04001FEA RID: 8170
		private const string VersionName = "Version";

		// Token: 0x04001FEB RID: 8171
		private const string CountName = "Count";

		// Token: 0x04001FEC RID: 8172
		private const string ValuesName = "Data";

		// Token: 0x020007F0 RID: 2032
		[__DynamicallyInvokable]
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
		{
			// Token: 0x06004405 RID: 17413 RVA: 0x0011D58F File Offset: 0x0011B78F
			internal Enumerator(LinkedList<T> list)
			{
				this.list = list;
				this.version = list.version;
				this.node = list.head;
				this.current = default(T);
				this.index = 0;
				this.siInfo = null;
			}

			// Token: 0x06004406 RID: 17414 RVA: 0x0011D5CA File Offset: 0x0011B7CA
			internal Enumerator(SerializationInfo info, StreamingContext context)
			{
				this.siInfo = info;
				this.list = null;
				this.version = 0;
				this.node = null;
				this.current = default(T);
				this.index = 0;
			}

			// Token: 0x17000F6A RID: 3946
			// (get) Token: 0x06004407 RID: 17415 RVA: 0x0011D5FB File Offset: 0x0011B7FB
			[__DynamicallyInvokable]
			public T Current
			{
				[__DynamicallyInvokable]
				get
				{
					return this.current;
				}
			}

			// Token: 0x17000F6B RID: 3947
			// (get) Token: 0x06004408 RID: 17416 RVA: 0x0011D603 File Offset: 0x0011B803
			[__DynamicallyInvokable]
			object IEnumerator.Current
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.index == 0 || this.index == this.list.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.current;
				}
			}

			// Token: 0x06004409 RID: 17417 RVA: 0x0011D634 File Offset: 0x0011B834
			[__DynamicallyInvokable]
			public bool MoveNext()
			{
				if (this.version != this.list.version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				if (this.node == null)
				{
					this.index = this.list.Count + 1;
					return false;
				}
				this.index++;
				this.current = this.node.item;
				this.node = this.node.next;
				if (this.node == this.list.head)
				{
					this.node = null;
				}
				return true;
			}

			// Token: 0x0600440A RID: 17418 RVA: 0x0011D6CC File Offset: 0x0011B8CC
			[__DynamicallyInvokable]
			void IEnumerator.Reset()
			{
				if (this.version != this.list.version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				this.current = default(T);
				this.node = this.list.head;
				this.index = 0;
			}

			// Token: 0x0600440B RID: 17419 RVA: 0x0011D720 File Offset: 0x0011B920
			[__DynamicallyInvokable]
			public void Dispose()
			{
			}

			// Token: 0x0600440C RID: 17420 RVA: 0x0011D724 File Offset: 0x0011B924
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				info.AddValue("LinkedList", this.list);
				info.AddValue("Version", this.version);
				info.AddValue("Current", this.current);
				info.AddValue("Index", this.index);
			}

			// Token: 0x0600440D RID: 17421 RVA: 0x0011D788 File Offset: 0x0011B988
			void IDeserializationCallback.OnDeserialization(object sender)
			{
				if (this.list != null)
				{
					return;
				}
				if (this.siInfo == null)
				{
					throw new SerializationException(SR.GetString("Serialization_InvalidOnDeser"));
				}
				this.list = (LinkedList<T>)this.siInfo.GetValue("LinkedList", typeof(LinkedList<T>));
				this.version = this.siInfo.GetInt32("Version");
				this.current = (T)((object)this.siInfo.GetValue("Current", typeof(T)));
				this.index = this.siInfo.GetInt32("Index");
				if (this.list.siInfo != null)
				{
					this.list.OnDeserialization(sender);
				}
				if (this.index == this.list.Count + 1)
				{
					this.node = null;
				}
				else
				{
					this.node = this.list.First;
					if (this.node != null && this.index != 0)
					{
						for (int i = 0; i < this.index; i++)
						{
							this.node = this.node.next;
						}
						if (this.node == this.list.First)
						{
							this.node = null;
						}
					}
				}
				this.siInfo = null;
			}

			// Token: 0x040034F1 RID: 13553
			private LinkedList<T> list;

			// Token: 0x040034F2 RID: 13554
			private LinkedListNode<T> node;

			// Token: 0x040034F3 RID: 13555
			private int version;

			// Token: 0x040034F4 RID: 13556
			private T current;

			// Token: 0x040034F5 RID: 13557
			private int index;

			// Token: 0x040034F6 RID: 13558
			private SerializationInfo siInfo;

			// Token: 0x040034F7 RID: 13559
			private const string LinkedListName = "LinkedList";

			// Token: 0x040034F8 RID: 13560
			private const string CurrentValueName = "Current";

			// Token: 0x040034F9 RID: 13561
			private const string VersionName = "Version";

			// Token: 0x040034FA RID: 13562
			private const string IndexName = "Index";
		}
	}
}

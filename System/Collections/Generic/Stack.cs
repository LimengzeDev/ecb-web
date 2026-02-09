using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Collections.Generic
{
	// Token: 0x020003C5 RID: 965
	[DebuggerTypeProxy(typeof(System_StackDebugView<>))]
	[DebuggerDisplay("Count = {Count}")]
	[ComVisible(false)]
	[__DynamicallyInvokable]
	[Serializable]
	public class Stack<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		// Token: 0x0600248D RID: 9357 RVA: 0x000AA8DB File Offset: 0x000A8ADB
		[__DynamicallyInvokable]
		public Stack()
		{
			this._array = Stack<T>._emptyArray;
			this._size = 0;
			this._version = 0;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000AA8FC File Offset: 0x000A8AFC
		[__DynamicallyInvokable]
		public Stack(int capacity)
		{
			if (capacity < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.capacity, ExceptionResource.ArgumentOutOfRange_NeedNonNegNumRequired);
			}
			this._array = new T[capacity];
			this._size = 0;
			this._version = 0;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000AA92C File Offset: 0x000A8B2C
		[__DynamicallyInvokable]
		public Stack(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			ICollection<T> collection2 = collection as ICollection<!0>;
			if (collection2 != null)
			{
				int count = collection2.Count;
				this._array = new T[count];
				collection2.CopyTo(this._array, 0);
				this._size = count;
				return;
			}
			this._size = 0;
			this._array = new T[4];
			foreach (T item in collection)
			{
				this.Push(item);
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06002490 RID: 9360 RVA: 0x000AA9C8 File Offset: 0x000A8BC8
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x000AA9D0 File Offset: 0x000A8BD0
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06002492 RID: 9362 RVA: 0x000AA9D3 File Offset: 0x000A8BD3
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

		// Token: 0x06002493 RID: 9363 RVA: 0x000AA9F5 File Offset: 0x000A8BF5
		[__DynamicallyInvokable]
		public void Clear()
		{
			Array.Clear(this._array, 0, this._size);
			this._size = 0;
			this._version++;
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000AAA20 File Offset: 0x000A8C20
		[__DynamicallyInvokable]
		public bool Contains(T item)
		{
			int size = this._size;
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			while (size-- > 0)
			{
				if (item == null)
				{
					if (this._array[size] == null)
					{
						return true;
					}
				}
				else if (this._array[size] != null && @default.Equals(this._array[size], item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000AAA8C File Offset: 0x000A8C8C
		[__DynamicallyInvokable]
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - arrayIndex < this._size)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
			}
			Array.Copy(this._array, 0, array, arrayIndex, this._size);
			Array.Reverse(array, arrayIndex, this._size);
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000AAAEC File Offset: 0x000A8CEC
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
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
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - arrayIndex < this._size)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
			}
			try
			{
				Array.Copy(this._array, 0, array, arrayIndex, this._size);
				Array.Reverse(array, arrayIndex, this._size);
			}
			catch (ArrayTypeMismatchException)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000AAB8C File Offset: 0x000A8D8C
		[__DynamicallyInvokable]
		public Stack<T>.Enumerator GetEnumerator()
		{
			return new Stack<T>.Enumerator(this);
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000AAB94 File Offset: 0x000A8D94
		[__DynamicallyInvokable]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new Stack<T>.Enumerator(this);
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000AABA1 File Offset: 0x000A8DA1
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Stack<T>.Enumerator(this);
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000AABB0 File Offset: 0x000A8DB0
		[__DynamicallyInvokable]
		public void TrimExcess()
		{
			int num = (int)((double)this._array.Length * 0.9);
			if (this._size < num)
			{
				T[] array = new T[this._size];
				Array.Copy(this._array, 0, array, 0, this._size);
				this._array = array;
				this._version++;
			}
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000AAC10 File Offset: 0x000A8E10
		[__DynamicallyInvokable]
		public T Peek()
		{
			if (this._size == 0)
			{
				ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EmptyStack);
			}
			return this._array[this._size - 1];
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000AAC34 File Offset: 0x000A8E34
		[__DynamicallyInvokable]
		public T Pop()
		{
			if (this._size == 0)
			{
				ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EmptyStack);
			}
			this._version++;
			T[] array = this._array;
			int num = this._size - 1;
			this._size = num;
			T result = array[num];
			this._array[this._size] = default(T);
			return result;
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x000AAC98 File Offset: 0x000A8E98
		[__DynamicallyInvokable]
		public void Push(T item)
		{
			if (this._size == this._array.Length)
			{
				T[] array = new T[(this._array.Length == 0) ? 4 : (2 * this._array.Length)];
				Array.Copy(this._array, 0, array, 0, this._size);
				this._array = array;
			}
			T[] array2 = this._array;
			int size = this._size;
			this._size = size + 1;
			array2[size] = item;
			this._version++;
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x000AAD18 File Offset: 0x000A8F18
		[__DynamicallyInvokable]
		public T[] ToArray()
		{
			T[] array = new T[this._size];
			for (int i = 0; i < this._size; i++)
			{
				array[i] = this._array[this._size - i - 1];
			}
			return array;
		}

		// Token: 0x04002008 RID: 8200
		private T[] _array;

		// Token: 0x04002009 RID: 8201
		private int _size;

		// Token: 0x0400200A RID: 8202
		private int _version;

		// Token: 0x0400200B RID: 8203
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x0400200C RID: 8204
		private const int _defaultCapacity = 4;

		// Token: 0x0400200D RID: 8205
		private static T[] _emptyArray = new T[0];

		// Token: 0x020007F7 RID: 2039
		[__DynamicallyInvokable]
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x0600444D RID: 17485 RVA: 0x0011E178 File Offset: 0x0011C378
			internal Enumerator(Stack<T> stack)
			{
				this._stack = stack;
				this._version = this._stack._version;
				this._index = -2;
				this.currentElement = default(T);
			}

			// Token: 0x0600444E RID: 17486 RVA: 0x0011E1A6 File Offset: 0x0011C3A6
			[__DynamicallyInvokable]
			public void Dispose()
			{
				this._index = -1;
			}

			// Token: 0x0600444F RID: 17487 RVA: 0x0011E1B0 File Offset: 0x0011C3B0
			[__DynamicallyInvokable]
			public bool MoveNext()
			{
				if (this._version != this._stack._version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				bool flag;
				if (this._index == -2)
				{
					this._index = this._stack._size - 1;
					flag = (this._index >= 0);
					if (flag)
					{
						this.currentElement = this._stack._array[this._index];
					}
					return flag;
				}
				if (this._index == -1)
				{
					return false;
				}
				int num = this._index - 1;
				this._index = num;
				flag = (num >= 0);
				if (flag)
				{
					this.currentElement = this._stack._array[this._index];
				}
				else
				{
					this.currentElement = default(T);
				}
				return flag;
			}

			// Token: 0x17000F81 RID: 3969
			// (get) Token: 0x06004450 RID: 17488 RVA: 0x0011E273 File Offset: 0x0011C473
			[__DynamicallyInvokable]
			public T Current
			{
				[__DynamicallyInvokable]
				get
				{
					if (this._index == -2)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumNotStarted);
					}
					if (this._index == -1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumEnded);
					}
					return this.currentElement;
				}
			}

			// Token: 0x17000F82 RID: 3970
			// (get) Token: 0x06004451 RID: 17489 RVA: 0x0011E29C File Offset: 0x0011C49C
			[__DynamicallyInvokable]
			object IEnumerator.Current
			{
				[__DynamicallyInvokable]
				get
				{
					if (this._index == -2)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumNotStarted);
					}
					if (this._index == -1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumEnded);
					}
					return this.currentElement;
				}
			}

			// Token: 0x06004452 RID: 17490 RVA: 0x0011E2CA File Offset: 0x0011C4CA
			[__DynamicallyInvokable]
			void IEnumerator.Reset()
			{
				if (this._version != this._stack._version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this._index = -2;
				this.currentElement = default(T);
			}

			// Token: 0x04003511 RID: 13585
			private Stack<T> _stack;

			// Token: 0x04003512 RID: 13586
			private int _index;

			// Token: 0x04003513 RID: 13587
			private int _version;

			// Token: 0x04003514 RID: 13588
			private T currentElement;
		}
	}
}

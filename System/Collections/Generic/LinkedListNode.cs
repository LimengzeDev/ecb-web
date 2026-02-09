using System;
using System.Runtime.InteropServices;

namespace System.Collections.Generic
{
	// Token: 0x020003C2 RID: 962
	[ComVisible(false)]
	[__DynamicallyInvokable]
	public sealed class LinkedListNode<T>
	{
		// Token: 0x06002437 RID: 9271 RVA: 0x000A973D File Offset: 0x000A793D
		[__DynamicallyInvokable]
		public LinkedListNode(T value)
		{
			this.item = value;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000A974C File Offset: 0x000A794C
		internal LinkedListNode(LinkedList<T> list, T value)
		{
			this.list = list;
			this.item = value;
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x000A9762 File Offset: 0x000A7962
		[__DynamicallyInvokable]
		public LinkedList<T> List
		{
			[__DynamicallyInvokable]
			get
			{
				return this.list;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x000A976A File Offset: 0x000A796A
		[__DynamicallyInvokable]
		public LinkedListNode<T> Next
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.next != null && this.next != this.list.head)
				{
					return this.next;
				}
				return null;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x000A978F File Offset: 0x000A798F
		[__DynamicallyInvokable]
		public LinkedListNode<T> Previous
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.prev != null && this != this.list.head)
				{
					return this.prev;
				}
				return null;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x0600243C RID: 9276 RVA: 0x000A97AF File Offset: 0x000A79AF
		// (set) Token: 0x0600243D RID: 9277 RVA: 0x000A97B7 File Offset: 0x000A79B7
		[__DynamicallyInvokable]
		public T Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this.item;
			}
			[__DynamicallyInvokable]
			set
			{
				this.item = value;
			}
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000A97C0 File Offset: 0x000A79C0
		internal void Invalidate()
		{
			this.list = null;
			this.next = null;
			this.prev = null;
		}

		// Token: 0x04001FED RID: 8173
		internal LinkedList<T> list;

		// Token: 0x04001FEE RID: 8174
		internal LinkedListNode<T> next;

		// Token: 0x04001FEF RID: 8175
		internal LinkedListNode<T> prev;

		// Token: 0x04001FF0 RID: 8176
		internal T item;
	}
}

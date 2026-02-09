using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x0200010E RID: 270
	public sealed class ThreadContextStack : IFixingRequired
	{
		// Token: 0x0600081F RID: 2079 RVA: 0x0001FE7A File Offset: 0x0001EE7A
		internal ThreadContextStack()
		{
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0001FE90 File Offset: 0x0001EE90
		public int Count
		{
			get
			{
				return this.m_stack.Count;
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0001FEAD File Offset: 0x0001EEAD
		public void Clear()
		{
			this.m_stack.Clear();
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001FEBC File Offset: 0x0001EEBC
		public string Pop()
		{
			Stack stack = this.m_stack;
			string result;
			if (stack.Count > 0)
			{
				result = ((ThreadContextStack.StackFrame)stack.Pop()).Message;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001FF00 File Offset: 0x0001EF00
		public IDisposable Push(string message)
		{
			Stack stack = this.m_stack;
			stack.Push(new ThreadContextStack.StackFrame(message, (stack.Count > 0) ? ((ThreadContextStack.StackFrame)stack.Peek()) : null));
			return new ThreadContextStack.AutoPopStackFrame(stack, stack.Count - 1);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0001FF54 File Offset: 0x0001EF54
		internal string GetFullMessage()
		{
			Stack stack = this.m_stack;
			string result;
			if (stack.Count > 0)
			{
				result = ((ThreadContextStack.StackFrame)stack.Peek()).FullMessage;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0001FF94 File Offset: 0x0001EF94
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x0001FFAC File Offset: 0x0001EFAC
		internal Stack InternalStack
		{
			get
			{
				return this.m_stack;
			}
			set
			{
				this.m_stack = value;
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001FFB8 File Offset: 0x0001EFB8
		public override string ToString()
		{
			return this.GetFullMessage();
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001FFD0 File Offset: 0x0001EFD0
		object IFixingRequired.GetFixedObject()
		{
			return this.GetFullMessage();
		}

		// Token: 0x040002F3 RID: 755
		private Stack m_stack = new Stack();

		// Token: 0x0200010F RID: 271
		private sealed class StackFrame
		{
			// Token: 0x06000829 RID: 2089 RVA: 0x0001FFE8 File Offset: 0x0001EFE8
			internal StackFrame(string message, ThreadContextStack.StackFrame parent)
			{
				this.m_message = message;
				this.m_parent = parent;
				if (parent == null)
				{
					this.m_fullMessage = message;
				}
			}

			// Token: 0x170001BC RID: 444
			// (get) Token: 0x0600082A RID: 2090 RVA: 0x00020028 File Offset: 0x0001F028
			internal string Message
			{
				get
				{
					return this.m_message;
				}
			}

			// Token: 0x170001BD RID: 445
			// (get) Token: 0x0600082B RID: 2091 RVA: 0x00020040 File Offset: 0x0001F040
			internal string FullMessage
			{
				get
				{
					if (this.m_fullMessage == null && this.m_parent != null)
					{
						this.m_fullMessage = this.m_parent.FullMessage + " " + this.m_message;
					}
					return this.m_fullMessage;
				}
			}

			// Token: 0x040002F4 RID: 756
			private readonly string m_message;

			// Token: 0x040002F5 RID: 757
			private readonly ThreadContextStack.StackFrame m_parent;

			// Token: 0x040002F6 RID: 758
			private string m_fullMessage = null;
		}

		// Token: 0x02000110 RID: 272
		private struct AutoPopStackFrame : IDisposable
		{
			// Token: 0x0600082C RID: 2092 RVA: 0x00020094 File Offset: 0x0001F094
			internal AutoPopStackFrame(Stack frameStack, int frameDepth)
			{
				this.m_frameStack = frameStack;
				this.m_frameDepth = frameDepth;
			}

			// Token: 0x0600082D RID: 2093 RVA: 0x000200A8 File Offset: 0x0001F0A8
			public void Dispose()
			{
				if (this.m_frameDepth >= 0 && this.m_frameStack != null)
				{
					while (this.m_frameStack.Count > this.m_frameDepth)
					{
						this.m_frameStack.Pop();
					}
				}
			}

			// Token: 0x040002F7 RID: 759
			private Stack m_frameStack;

			// Token: 0x040002F8 RID: 760
			private int m_frameDepth;
		}
	}
}

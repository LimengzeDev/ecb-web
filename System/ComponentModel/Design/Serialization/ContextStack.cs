using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000602 RID: 1538
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class ContextStack
	{
		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x000F0E69 File Offset: 0x000EF069
		public object Current
		{
			get
			{
				if (this.contextStack != null && this.contextStack.Count > 0)
				{
					return this.contextStack[this.contextStack.Count - 1];
				}
				return null;
			}
		}

		// Token: 0x17000D80 RID: 3456
		public object this[int level]
		{
			get
			{
				if (level < 0)
				{
					throw new ArgumentOutOfRangeException("level");
				}
				if (this.contextStack != null && level < this.contextStack.Count)
				{
					return this.contextStack[this.contextStack.Count - 1 - level];
				}
				return null;
			}
		}

		// Token: 0x17000D81 RID: 3457
		public object this[Type type]
		{
			get
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				if (this.contextStack != null)
				{
					int i = this.contextStack.Count;
					while (i > 0)
					{
						object obj = this.contextStack[--i];
						if (type.IsInstanceOfType(obj))
						{
							return obj;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x000F0F44 File Offset: 0x000EF144
		public void Append(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (this.contextStack == null)
			{
				this.contextStack = new ArrayList();
			}
			this.contextStack.Insert(0, context);
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x000F0F74 File Offset: 0x000EF174
		public object Pop()
		{
			object result = null;
			if (this.contextStack != null && this.contextStack.Count > 0)
			{
				int index = this.contextStack.Count - 1;
				result = this.contextStack[index];
				this.contextStack.RemoveAt(index);
			}
			return result;
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x000F0FC1 File Offset: 0x000EF1C1
		public void Push(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (this.contextStack == null)
			{
				this.contextStack = new ArrayList();
			}
			this.contextStack.Add(context);
		}

		// Token: 0x04002B50 RID: 11088
		private ArrayList contextStack;
	}
}

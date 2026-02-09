using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;

namespace System.Diagnostics
{
	// Token: 0x02000493 RID: 1171
	public class CorrelationManager
	{
		// Token: 0x06002B52 RID: 11090 RVA: 0x000C49F2 File Offset: 0x000C2BF2
		internal CorrelationManager()
		{
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06002B53 RID: 11091 RVA: 0x000C49FC File Offset: 0x000C2BFC
		// (set) Token: 0x06002B54 RID: 11092 RVA: 0x000C4A23 File Offset: 0x000C2C23
		public Guid ActivityId
		{
			get
			{
				object obj = CallContext.LogicalGetData("E2ETrace.ActivityID");
				if (obj != null)
				{
					return (Guid)obj;
				}
				return Guid.Empty;
			}
			set
			{
				CallContext.LogicalSetData("E2ETrace.ActivityID", value);
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002B55 RID: 11093 RVA: 0x000C4A35 File Offset: 0x000C2C35
		public Stack LogicalOperationStack
		{
			get
			{
				return this.GetLogicalOperationStack();
			}
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x000C4A40 File Offset: 0x000C2C40
		public void StartLogicalOperation(object operationId)
		{
			if (operationId == null)
			{
				throw new ArgumentNullException("operationId");
			}
			Stack logicalOperationStack = this.GetLogicalOperationStack();
			logicalOperationStack.Push(operationId);
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x000C4A69 File Offset: 0x000C2C69
		public void StartLogicalOperation()
		{
			this.StartLogicalOperation(Guid.NewGuid());
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x000C4A7C File Offset: 0x000C2C7C
		public void StopLogicalOperation()
		{
			Stack logicalOperationStack = this.GetLogicalOperationStack();
			logicalOperationStack.Pop();
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x000C4A98 File Offset: 0x000C2C98
		private Stack GetLogicalOperationStack()
		{
			Stack stack = CallContext.LogicalGetData("System.Diagnostics.Trace.CorrelationManagerSlot") as Stack;
			if (stack == null)
			{
				stack = new Stack();
				CallContext.LogicalSetData("System.Diagnostics.Trace.CorrelationManagerSlot", stack);
			}
			return stack;
		}

		// Token: 0x04002666 RID: 9830
		private const string transactionSlotName = "System.Diagnostics.Trace.CorrelationManagerSlot";

		// Token: 0x04002667 RID: 9831
		private const string activityIdSlotName = "E2ETrace.ActivityID";
	}
}

using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020003DA RID: 986
	[AttributeUsage(AttributeTargets.Parameter)]
	[__DynamicallyInvokable]
	public sealed class DefaultParameterValueAttribute : Attribute
	{
		// Token: 0x060025EC RID: 9708 RVA: 0x000B0060 File Offset: 0x000AE260
		[__DynamicallyInvokable]
		public DefaultParameterValueAttribute(object value)
		{
			this.value = value;
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x000B006F File Offset: 0x000AE26F
		[__DynamicallyInvokable]
		public object Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this.value;
			}
		}

		// Token: 0x04002065 RID: 8293
		private object value;
	}
}

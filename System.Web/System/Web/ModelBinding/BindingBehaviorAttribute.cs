using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062E RID: 1582
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public class BindingBehaviorAttribute : Attribute
	{
		// Token: 0x06004EDF RID: 20191 RVA: 0x001124C0 File Offset: 0x001106C0
		public BindingBehaviorAttribute(BindingBehavior behavior)
		{
			this.Behavior = behavior;
		}

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06004EE0 RID: 20192 RVA: 0x001124CF File Offset: 0x001106CF
		// (set) Token: 0x06004EE1 RID: 20193 RVA: 0x001124D7 File Offset: 0x001106D7
		public BindingBehavior Behavior { get; private set; }

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06004EE2 RID: 20194 RVA: 0x001124E0 File Offset: 0x001106E0
		public override object TypeId
		{
			get
			{
				return BindingBehaviorAttribute._typeId;
			}
		}

		// Token: 0x04002A54 RID: 10836
		private static readonly object _typeId = new object();
	}
}

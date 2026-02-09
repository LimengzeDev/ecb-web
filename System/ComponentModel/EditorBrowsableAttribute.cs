using System;

namespace System.ComponentModel
{
	// Token: 0x0200054A RID: 1354
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate)]
	[__DynamicallyInvokable]
	public sealed class EditorBrowsableAttribute : Attribute
	{
		// Token: 0x060032E4 RID: 13028 RVA: 0x000E22AF File Offset: 0x000E04AF
		[__DynamicallyInvokable]
		public EditorBrowsableAttribute(EditorBrowsableState state)
		{
			this.browsableState = state;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x000E22BE File Offset: 0x000E04BE
		public EditorBrowsableAttribute() : this(EditorBrowsableState.Always)
		{
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060032E6 RID: 13030 RVA: 0x000E22C7 File Offset: 0x000E04C7
		[__DynamicallyInvokable]
		public EditorBrowsableState State
		{
			[__DynamicallyInvokable]
			get
			{
				return this.browsableState;
			}
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x000E22D0 File Offset: 0x000E04D0
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			EditorBrowsableAttribute editorBrowsableAttribute = obj as EditorBrowsableAttribute;
			return editorBrowsableAttribute != null && editorBrowsableAttribute.browsableState == this.browsableState;
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x000E22FD File Offset: 0x000E04FD
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04002986 RID: 10630
		private EditorBrowsableState browsableState;
	}
}

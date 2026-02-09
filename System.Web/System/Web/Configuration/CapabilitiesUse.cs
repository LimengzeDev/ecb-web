using System;

namespace System.Web.Configuration
{
	// Token: 0x020006B5 RID: 1717
	internal class CapabilitiesUse : CapabilitiesRule
	{
		// Token: 0x06005329 RID: 21289 RVA: 0x00124729 File Offset: 0x00122929
		internal CapabilitiesUse(string var, string asParam)
		{
			this._var = var;
			this._as = asParam;
		}

		// Token: 0x0600532A RID: 21290 RVA: 0x0012473F File Offset: 0x0012293F
		internal override void Evaluate(CapabilitiesState state)
		{
			state.SetVariable(this._as, state.ResolveServerVariable(this._var));
			state.Exit = false;
		}

		// Token: 0x04002B9E RID: 11166
		internal string _var;

		// Token: 0x04002B9F RID: 11167
		internal string _as;
	}
}

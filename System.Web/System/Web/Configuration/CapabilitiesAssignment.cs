using System;

namespace System.Web.Configuration
{
	// Token: 0x020006B0 RID: 1712
	internal class CapabilitiesAssignment : CapabilitiesRule
	{
		// Token: 0x06005311 RID: 21265 RVA: 0x00124170 File Offset: 0x00122370
		internal CapabilitiesAssignment(string var, CapabilitiesPattern pat)
		{
			this._type = 1;
			this._var = var;
			this._pat = pat;
		}

		// Token: 0x06005312 RID: 21266 RVA: 0x0012418D File Offset: 0x0012238D
		internal override void Evaluate(CapabilitiesState state)
		{
			state.SetVariable(this._var, this._pat.Expand(state));
			state.Exit = false;
		}

		// Token: 0x04002B84 RID: 11140
		internal string _var;

		// Token: 0x04002B85 RID: 11141
		internal CapabilitiesPattern _pat;
	}
}

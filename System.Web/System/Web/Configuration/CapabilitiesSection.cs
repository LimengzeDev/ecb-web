using System;
using System.Collections;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006B3 RID: 1715
	internal class CapabilitiesSection : CapabilitiesRule
	{
		// Token: 0x0600531A RID: 21274 RVA: 0x0012446F File Offset: 0x0012266F
		internal CapabilitiesSection(int type, DelayedRegex regex, CapabilitiesPattern expr, ArrayList rulelist)
		{
			this._type = type;
			this._regex = regex;
			this._expr = expr;
			this._rules = (CapabilitiesRule[])rulelist.ToArray(typeof(CapabilitiesRule));
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x001244A8 File Offset: 0x001226A8
		internal override void Evaluate(CapabilitiesState state)
		{
			state.Exit = false;
			if (this._regex != null)
			{
				Match match = this._regex.Match(this._expr.Expand(state));
				if (!match.Success)
				{
					return;
				}
				state.AddMatch(this._regex, match);
			}
			for (int i = 0; i < this._rules.Length; i++)
			{
				this._rules[i].Evaluate(state);
				if (state.Exit)
				{
					break;
				}
			}
			if (this._regex != null)
			{
				state.PopMatch();
			}
			state.Exit = (this.Type == 3);
		}

		// Token: 0x04002B95 RID: 11157
		internal CapabilitiesPattern _expr;

		// Token: 0x04002B96 RID: 11158
		internal DelayedRegex _regex;

		// Token: 0x04002B97 RID: 11159
		internal CapabilitiesRule[] _rules;
	}
}

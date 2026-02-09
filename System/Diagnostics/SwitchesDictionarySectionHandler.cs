using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004C5 RID: 1221
	internal class SwitchesDictionarySectionHandler : DictionarySectionHandler
	{
		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002D96 RID: 11670 RVA: 0x000CD120 File Offset: 0x000CB320
		protected override string KeyAttributeName
		{
			get
			{
				return "name";
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002D97 RID: 11671 RVA: 0x000CD127 File Offset: 0x000CB327
		internal override bool ValueRequired
		{
			get
			{
				return true;
			}
		}
	}
}

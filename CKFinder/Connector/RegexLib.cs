using System;
using System.Text.RegularExpressions;

namespace CKFinder.Connector
{
	// Token: 0x0200002D RID: 45
	internal static class RegexLib
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00007EBC File Offset: 0x00006EBC
		public static Regex ConfigServerPlaceholders
		{
			get
			{
				if (RegexLib._ConfigServerPlaceholders == null)
				{
					RegexLib._ConfigServerPlaceholders = new Regex("%SERVER\\(\\s*([^)]+?)\\s*\\)%", RegexOptions.Compiled | RegexOptions.Singleline);
				}
				return RegexLib._ConfigServerPlaceholders;
			}
		}

		// Token: 0x0400008D RID: 141
		private static Regex _ConfigServerPlaceholders;
	}
}

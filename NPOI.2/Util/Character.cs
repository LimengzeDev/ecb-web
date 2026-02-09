using System;

namespace NPOI.Util
{
	// Token: 0x02000313 RID: 787
	public class Character
	{
		// Token: 0x06001D18 RID: 7448 RVA: 0x000531E2 File Offset: 0x000513E2
		public static int GetNumericValue(char src)
		{
			if (src >= '0' && src <= '9')
			{
				return (int)src;
			}
			if (src >= 'A' && src <= 'Z')
			{
				return (int)(src - '7');
			}
			if (src >= 'a' && src <= 'z')
			{
				return (int)(src - 'W');
			}
			return -1;
		}
	}
}

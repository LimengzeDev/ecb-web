using System;

namespace NPOI.Util
{
	// Token: 0x0200057A RID: 1402
	public class Character
	{
		// Token: 0x06002F7E RID: 12158 RVA: 0x0009A3E4 File Offset: 0x000985E4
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

using System;

namespace System.Net.Http
{
	// Token: 0x0200000F RID: 15
	internal static class CloneableExtensions
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00004121 File Offset: 0x00002321
		internal static T Clone<T>(this T value) where T : ICloneable
		{
			return (T)((object)value.Clone());
		}
	}
}

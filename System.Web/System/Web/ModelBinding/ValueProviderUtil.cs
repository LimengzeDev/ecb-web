using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000629 RID: 1577
	internal static class ValueProviderUtil
	{
		// Token: 0x06004ED7 RID: 20183 RVA: 0x00112366 File Offset: 0x00110566
		public static string CreateSubPropertyName(string prefix, string propertyName)
		{
			if (string.IsNullOrEmpty(prefix))
			{
				return propertyName;
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				return prefix;
			}
			return prefix + "." + propertyName;
		}
	}
}

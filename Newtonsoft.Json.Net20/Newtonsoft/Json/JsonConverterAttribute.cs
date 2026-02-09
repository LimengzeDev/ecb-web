using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000021 RID: 33
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class JsonConverterAttribute : Attribute
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000735C File Offset: 0x0000555C
		public Type ConverterType
		{
			get
			{
				return this._converterType;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007364 File Offset: 0x00005564
		public JsonConverterAttribute(Type converterType)
		{
			if (converterType == null)
			{
				throw new ArgumentNullException("converterType");
			}
			this._converterType = converterType;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007384 File Offset: 0x00005584
		internal static JsonConverter CreateJsonConverterInstance(Type converterType)
		{
			JsonConverter result;
			try
			{
				result = (JsonConverter)Activator.CreateInstance(converterType);
			}
			catch (Exception innerException)
			{
				throw new Exception("Error creating {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					converterType
				}), innerException);
			}
			return result;
		}

		// Token: 0x0400005C RID: 92
		private readonly Type _converterType;
	}
}

using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200004D RID: 77
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false)]
	public sealed class JsonConverterAttribute : Attribute
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000B23D File Offset: 0x0000943D
		public Type ConverterType
		{
			get
			{
				return this._converterType;
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000B245 File Offset: 0x00009445
		public JsonConverterAttribute(Type converterType)
		{
			if (converterType == null)
			{
				throw new ArgumentNullException("converterType");
			}
			this._converterType = converterType;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000B268 File Offset: 0x00009468
		internal static JsonConverter CreateJsonConverterInstance(Type converterType)
		{
			JsonConverter result;
			try
			{
				result = (JsonConverter)Activator.CreateInstance(converterType);
			}
			catch (Exception innerException)
			{
				throw new JsonException("Error creating {0}".FormatWith(CultureInfo.InvariantCulture, converterType), innerException);
			}
			return result;
		}

		// Token: 0x040000F7 RID: 247
		private readonly Type _converterType;
	}
}

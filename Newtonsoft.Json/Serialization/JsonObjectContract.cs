using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A0 RID: 160
	public class JsonObjectContract : JsonContainerContract
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0001B0F0 File Offset: 0x000192F0
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x0001B0F8 File Offset: 0x000192F8
		public MemberSerialization MemberSerialization { get; set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0001B101 File Offset: 0x00019301
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x0001B109 File Offset: 0x00019309
		public Required? ItemRequired { get; set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0001B112 File Offset: 0x00019312
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0001B11A File Offset: 0x0001931A
		public JsonPropertyCollection Properties { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0001B123 File Offset: 0x00019323
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0001B12B File Offset: 0x0001932B
		public JsonPropertyCollection ConstructorParameters { get; private set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0001B134 File Offset: 0x00019334
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0001B13C File Offset: 0x0001933C
		public ConstructorInfo OverrideConstructor { get; set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x0001B145 File Offset: 0x00019345
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x0001B14D File Offset: 0x0001934D
		public ConstructorInfo ParametrizedConstructor { get; set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0001B158 File Offset: 0x00019358
		internal bool HasRequiredOrDefaultValueProperties
		{
			get
			{
				if (this._hasRequiredOrDefaultValueProperties == null)
				{
					this._hasRequiredOrDefaultValueProperties = new bool?(false);
					if (this.ItemRequired.GetValueOrDefault(Required.Default) != Required.Default)
					{
						this._hasRequiredOrDefaultValueProperties = new bool?(true);
					}
					else
					{
						foreach (JsonProperty jsonProperty in this.Properties)
						{
							if (jsonProperty.Required != Required.Default || ((jsonProperty.DefaultValueHandling & DefaultValueHandling.Populate) == DefaultValueHandling.Populate && jsonProperty.Writable))
							{
								this._hasRequiredOrDefaultValueProperties = new bool?(true);
								break;
							}
						}
					}
				}
				return this._hasRequiredOrDefaultValueProperties.Value;
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001B248 File Offset: 0x00019448
		public JsonObjectContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Object;
			this.Properties = new JsonPropertyCollection(base.UnderlyingType);
			this.ConstructorParameters = new JsonPropertyCollection(base.UnderlyingType);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0001B27A File Offset: 0x0001947A
		[SecuritySafeCritical]
		internal object GetUninitializedObject()
		{
			if (!JsonTypeReflector.FullyTrusted)
			{
				throw new JsonException("Insufficient permissions. Creating an uninitialized '{0}' type requires full trust.".FormatWith(CultureInfo.InvariantCulture, this.NonNullableUnderlyingType));
			}
			return FormatterServices.GetUninitializedObject(this.NonNullableUnderlyingType);
		}

		// Token: 0x040002A3 RID: 675
		private bool? _hasRequiredOrDefaultValueProperties;
	}
}

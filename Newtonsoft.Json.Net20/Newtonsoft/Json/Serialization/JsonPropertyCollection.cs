using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000059 RID: 89
	public class JsonPropertyCollection : KeyedCollection<string, JsonProperty>
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x000116C8 File Offset: 0x0000F8C8
		public JsonPropertyCollection(JsonObjectContract contract)
		{
			ValidationUtils.ArgumentNotNull(contract, "contract");
			this._contract = contract;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000116E4 File Offset: 0x0000F8E4
		protected override string GetKeyForItem(JsonProperty item)
		{
			return item.PropertyName;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000116EC File Offset: 0x0000F8EC
		public void AddProperty(JsonProperty property)
		{
			if (base.Contains(property.PropertyName))
			{
				if (property.Ignored)
				{
					return;
				}
				JsonProperty jsonProperty = base[property.PropertyName];
				if (!jsonProperty.Ignored)
				{
					throw new JsonSerializationException("A member with the name '{0}' already exists on '{1}'. Use the JsonPropertyAttribute to specify another name.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						property.PropertyName,
						this._contract.UnderlyingType
					}));
				}
				base.Remove(jsonProperty);
			}
			base.Add(property);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00011780 File Offset: 0x0000F980
		public JsonProperty GetClosestMatchProperty(string propertyName)
		{
			JsonProperty property = this.GetProperty(propertyName, StringComparison.Ordinal);
			if (property == null)
			{
				property = this.GetProperty(propertyName, StringComparison.OrdinalIgnoreCase);
			}
			return property;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x000117AC File Offset: 0x0000F9AC
		public JsonProperty GetProperty(string propertyName, StringComparison comparisonType)
		{
			foreach (JsonProperty jsonProperty in this)
			{
				if (string.Equals(propertyName, jsonProperty.PropertyName, comparisonType))
				{
					return jsonProperty;
				}
			}
			return null;
		}

		// Token: 0x0400013E RID: 318
		private readonly JsonObjectContract _contract;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000094 RID: 148
	public class JsonDictionaryContract : JsonContainerContract
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00018EC6 File Offset: 0x000170C6
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00018ECE File Offset: 0x000170CE
		public Func<string, string> PropertyNameResolver { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00018ED7 File Offset: 0x000170D7
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x00018EDF File Offset: 0x000170DF
		public Type DictionaryKeyType { get; private set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00018EE8 File Offset: 0x000170E8
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00018EF0 File Offset: 0x000170F0
		public Type DictionaryValueType { get; private set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00018EF9 File Offset: 0x000170F9
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00018F01 File Offset: 0x00017101
		internal JsonContract KeyContract { get; set; }

		// Token: 0x06000740 RID: 1856 RVA: 0x00018F0C File Offset: 0x0001710C
		public JsonDictionaryContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Dictionary;
			Type type;
			Type type2;
			if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(IDictionary<, >), out this._genericCollectionDefinitionType))
			{
				type = this._genericCollectionDefinitionType.GetGenericArguments()[0];
				type2 = this._genericCollectionDefinitionType.GetGenericArguments()[1];
			}
			else
			{
				ReflectionUtils.GetDictionaryKeyValueTypes(base.UnderlyingType, out type, out type2);
			}
			this.DictionaryKeyType = type;
			this.DictionaryValueType = type2;
			if (this.DictionaryValueType != null)
			{
				this._isDictionaryValueTypeNullableType = ReflectionUtils.IsNullableType(this.DictionaryValueType);
			}
			if (this.IsTypeGenericDictionaryInterface(base.UnderlyingType))
			{
				base.CreatedType = ReflectionUtils.MakeGenericType(typeof(Dictionary<, >), new Type[]
				{
					type,
					type2
				});
				return;
			}
			if (base.UnderlyingType == typeof(IDictionary))
			{
				base.CreatedType = typeof(Dictionary<object, object>);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00018FF4 File Offset: 0x000171F4
		internal IWrappedDictionary CreateWrapper(object dictionary)
		{
			if (dictionary is IDictionary && (this.DictionaryValueType == null || !this._isDictionaryValueTypeNullableType))
			{
				return new DictionaryWrapper<object, object>((IDictionary)dictionary);
			}
			if (this._genericWrapperCreator == null)
			{
				this._genericWrapperType = ReflectionUtils.MakeGenericType(typeof(DictionaryWrapper<, >), new Type[]
				{
					this.DictionaryKeyType,
					this.DictionaryValueType
				});
				ConstructorInfo constructor = this._genericWrapperType.GetConstructor(new Type[]
				{
					this._genericCollectionDefinitionType
				});
				this._genericWrapperCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(constructor);
			}
			return (IWrappedDictionary)this._genericWrapperCreator(null, new object[]
			{
				dictionary
			});
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000190B0 File Offset: 0x000172B0
		private bool IsTypeGenericDictionaryInterface(Type type)
		{
			if (!type.IsGenericType())
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IDictionary<, >);
		}

		// Token: 0x0400021C RID: 540
		private readonly bool _isDictionaryValueTypeNullableType;

		// Token: 0x0400021D RID: 541
		private readonly Type _genericCollectionDefinitionType;

		// Token: 0x0400021E RID: 542
		private Type _genericWrapperType;

		// Token: 0x0400021F RID: 543
		private MethodCall<object, object> _genericWrapperCreator;
	}
}

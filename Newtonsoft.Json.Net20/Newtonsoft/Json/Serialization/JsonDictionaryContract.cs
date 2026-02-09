using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000055 RID: 85
	public class JsonDictionaryContract : JsonContract
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x000113A0 File Offset: 0x0000F5A0
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x000113A8 File Offset: 0x0000F5A8
		internal Type DictionaryKeyType { get; private set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000113B4 File Offset: 0x0000F5B4
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x000113BC File Offset: 0x0000F5BC
		internal Type DictionaryValueType { get; private set; }

		// Token: 0x06000463 RID: 1123 RVA: 0x000113C8 File Offset: 0x0000F5C8
		public JsonDictionaryContract(Type underlyingType) : base(underlyingType)
		{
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
			if (this.IsTypeGenericDictionaryInterface(base.UnderlyingType))
			{
				base.CreatedType = ReflectionUtils.MakeGenericType(typeof(Dictionary<, >), new Type[]
				{
					type,
					type2
				});
				return;
			}
			base.CreatedType = underlyingType;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00011488 File Offset: 0x0000F688
		internal IWrappedDictionary CreateWrapper(object dictionary)
		{
			if (dictionary is IDictionary)
			{
				return new DictionaryWrapper<object, object>((IDictionary)dictionary);
			}
			if (this._genericWrapperType == null)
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
				this._genericWrapperCreator = LateBoundDelegateFactory.CreateMethodHandler(constructor);
			}
			return (IWrappedDictionary)this._genericWrapperCreator(null, new object[]
			{
				dictionary
			});
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00011540 File Offset: 0x0000F740
		private bool IsTypeGenericDictionaryInterface(Type type)
		{
			if (!type.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IDictionary<, >);
		}

		// Token: 0x0400012A RID: 298
		private readonly Type _genericCollectionDefinitionType;

		// Token: 0x0400012B RID: 299
		private Type _genericWrapperType;

		// Token: 0x0400012C RID: 300
		private MemberHandler<object> _genericWrapperCreator;
	}
}

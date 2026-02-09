using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000092 RID: 146
	public class JsonArrayContract : JsonContainerContract
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00018B41 File Offset: 0x00016D41
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00018B49 File Offset: 0x00016D49
		public Type CollectionItemType { get; private set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00018B52 File Offset: 0x00016D52
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00018B5A File Offset: 0x00016D5A
		public bool IsMultidimensionalArray { get; private set; }

		// Token: 0x06000733 RID: 1843 RVA: 0x00018B64 File Offset: 0x00016D64
		public JsonArrayContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Array;
			if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(ICollection<>), out this._genericCollectionDefinitionType))
			{
				this.CollectionItemType = this._genericCollectionDefinitionType.GetGenericArguments()[0];
			}
			else if (underlyingType.IsGenericType() && underlyingType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			{
				this._genericCollectionDefinitionType = typeof(IEnumerable<>);
				this.CollectionItemType = underlyingType.GetGenericArguments()[0];
			}
			else
			{
				this.CollectionItemType = ReflectionUtils.GetCollectionItemType(base.UnderlyingType);
			}
			if (this.CollectionItemType != null)
			{
				this._isCollectionItemTypeNullableType = ReflectionUtils.IsNullableType(this.CollectionItemType);
			}
			if (this.IsTypeGenericCollectionInterface(base.UnderlyingType))
			{
				base.CreatedType = ReflectionUtils.MakeGenericType(typeof(List<>), new Type[]
				{
					this.CollectionItemType
				});
			}
			else if (this.IsTypeGenericSetnterface(base.UnderlyingType))
			{
				base.CreatedType = ReflectionUtils.MakeGenericType(typeof(HashSet<>), new Type[]
				{
					this.CollectionItemType
				});
			}
			this.IsMultidimensionalArray = (base.UnderlyingType.IsArray && base.UnderlyingType.GetArrayRank() > 1);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00018CAC File Offset: 0x00016EAC
		internal IWrappedCollection CreateWrapper(object list)
		{
			if ((list is IList && (this.CollectionItemType == null || !this._isCollectionItemTypeNullableType)) || base.UnderlyingType.IsArray)
			{
				return new CollectionWrapper<object>((IList)list);
			}
			if (this._genericCollectionDefinitionType != null)
			{
				this.EnsureGenericWrapperCreator();
				return (IWrappedCollection)this._genericWrapperCreator(null, new object[]
				{
					list
				});
			}
			IList list2 = ((IEnumerable)list).Cast<object>().ToList<object>();
			if (this.CollectionItemType != null)
			{
				Array array = Array.CreateInstance(this.CollectionItemType, list2.Count);
				for (int i = 0; i < list2.Count; i++)
				{
					array.SetValue(list2[i], i);
				}
				list2 = array;
			}
			return new CollectionWrapper<object>(list2);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00018D7C File Offset: 0x00016F7C
		private void EnsureGenericWrapperCreator()
		{
			if (this._genericWrapperCreator == null)
			{
				this._genericWrapperType = ReflectionUtils.MakeGenericType(typeof(CollectionWrapper<>), new Type[]
				{
					this.CollectionItemType
				});
				Type type;
				if (ReflectionUtils.InheritsGenericDefinition(this._genericCollectionDefinitionType, typeof(List<>)) || this._genericCollectionDefinitionType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
				{
					type = ReflectionUtils.MakeGenericType(typeof(ICollection<>), new Type[]
					{
						this.CollectionItemType
					});
				}
				else
				{
					type = this._genericCollectionDefinitionType;
				}
				ConstructorInfo constructor = this._genericWrapperType.GetConstructor(new Type[]
				{
					type
				});
				this._genericWrapperCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(constructor);
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00018E44 File Offset: 0x00017044
		private bool IsTypeGenericCollectionInterface(Type type)
		{
			if (!type.IsGenericType())
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00018E98 File Offset: 0x00017098
		private bool IsTypeGenericSetnterface(Type type)
		{
			if (!type.IsGenericType())
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(ISet<>);
		}

		// Token: 0x0400020C RID: 524
		private readonly bool _isCollectionItemTypeNullableType;

		// Token: 0x0400020D RID: 525
		private readonly Type _genericCollectionDefinitionType;

		// Token: 0x0400020E RID: 526
		private Type _genericWrapperType;

		// Token: 0x0400020F RID: 527
		private MethodCall<object, object> _genericWrapperCreator;
	}
}

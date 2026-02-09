using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000054 RID: 84
	public class JsonArrayContract : JsonContract
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x000111B0 File Offset: 0x0000F3B0
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x000111B8 File Offset: 0x0000F3B8
		internal Type CollectionItemType { get; private set; }

		// Token: 0x0600045C RID: 1116 RVA: 0x000111C4 File Offset: 0x0000F3C4
		public JsonArrayContract(Type underlyingType) : base(underlyingType)
		{
			if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(ICollection<>), out this._genericCollectionDefinitionType))
			{
				this.CollectionItemType = this._genericCollectionDefinitionType.GetGenericArguments()[0];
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
				return;
			}
			base.CreatedType = base.UnderlyingType;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00011288 File Offset: 0x0000F488
		internal IWrappedCollection CreateWrapper(object list)
		{
			if (list is IList && (this.CollectionItemType == null || !this._isCollectionItemTypeNullableType))
			{
				return new CollectionWrapper<object>((IList)list);
			}
			if (this._genericWrapperType == null)
			{
				this._genericWrapperType = ReflectionUtils.MakeGenericType(typeof(CollectionWrapper<>), new Type[]
				{
					this.CollectionItemType
				});
				ConstructorInfo constructor = this._genericWrapperType.GetConstructor(new Type[]
				{
					this._genericCollectionDefinitionType
				});
				this._genericWrapperCreator = LateBoundDelegateFactory.CreateMethodHandler(constructor);
			}
			return (IWrappedCollection)this._genericWrapperCreator(null, new object[]
			{
				list
			});
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001134C File Offset: 0x0000F54C
		private bool IsTypeGenericCollectionInterface(Type type)
		{
			if (!type.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x04000125 RID: 293
		private bool _isCollectionItemTypeNullableType;

		// Token: 0x04000126 RID: 294
		private Type _genericCollectionDefinitionType;

		// Token: 0x04000127 RID: 295
		private Type _genericWrapperType;

		// Token: 0x04000128 RID: 296
		private MemberHandler<object> _genericWrapperCreator;
	}
}

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Metadata.Providers
{
	// Token: 0x020000A4 RID: 164
	public abstract class AssociatedMetadataProvider<TModelMetadata> : ModelMetadataProvider where TModelMetadata : ModelMetadata
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x0000ED5A File Offset: 0x0000CF5A
		public sealed override IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType)
		{
			if (containerType == null)
			{
				throw Error.ArgumentNull("containerType");
			}
			return this.GetMetadataForPropertiesImpl(container, containerType);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000F008 File Offset: 0x0000D208
		private IEnumerable<ModelMetadata> GetMetadataForPropertiesImpl(object container, Type containerType)
		{
			AssociatedMetadataProvider<TModelMetadata>.TypeInformation typeInfo = this.GetTypeInformation(containerType);
			foreach (KeyValuePair<string, AssociatedMetadataProvider<TModelMetadata>.PropertyInformation> kvp in typeInfo.Properties)
			{
				KeyValuePair<string, AssociatedMetadataProvider<TModelMetadata>.PropertyInformation> keyValuePair = kvp;
				AssociatedMetadataProvider<TModelMetadata>.PropertyInformation propertyInfo = keyValuePair.Value;
				Func<object> modelAccessor = null;
				if (container != null)
				{
					Func<object, object> propertyGetter = propertyInfo.ValueAccessor;
					modelAccessor = (() => propertyGetter(container));
				}
				yield return this.CreateMetadataFromPrototype(propertyInfo.Prototype, modelAccessor);
			}
			yield break;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000F034 File Offset: 0x0000D234
		public sealed override ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName)
		{
			if (containerType == null)
			{
				throw Error.ArgumentNull("containerType");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw Error.ArgumentNullOrEmpty("propertyName");
			}
			AssociatedMetadataProvider<TModelMetadata>.TypeInformation typeInformation = this.GetTypeInformation(containerType);
			AssociatedMetadataProvider<TModelMetadata>.PropertyInformation propertyInformation;
			if (!typeInformation.Properties.TryGetValue(propertyName, out propertyInformation))
			{
				throw Error.Argument("propertyName", SRResources.Common_PropertyNotFound, new object[]
				{
					containerType,
					propertyName
				});
			}
			return this.CreateMetadataFromPrototype(propertyInformation.Prototype, modelAccessor);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000F0B4 File Offset: 0x0000D2B4
		public sealed override ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			TModelMetadata prototype = this.GetTypeInformation(modelType).Prototype;
			return this.CreateMetadataFromPrototype(prototype, modelAccessor);
		}

		// Token: 0x060003AB RID: 939
		protected abstract TModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName);

		// Token: 0x060003AC RID: 940
		protected abstract TModelMetadata CreateMetadataFromPrototype(TModelMetadata prototype, Func<object> modelAccessor);

		// Token: 0x060003AD RID: 941 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
		private AssociatedMetadataProvider<TModelMetadata>.TypeInformation GetTypeInformation(Type type)
		{
			AssociatedMetadataProvider<TModelMetadata>.TypeInformation typeInformation;
			if (!this._typeInfoCache.TryGetValue(type, out typeInformation))
			{
				typeInformation = this.CreateTypeInformation(type);
				this._typeInfoCache.TryAdd(type, typeInformation);
			}
			return typeInformation;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000F124 File Offset: 0x0000D324
		private AssociatedMetadataProvider<TModelMetadata>.TypeInformation CreateTypeInformation(Type type)
		{
			AssociatedMetadataProvider<TModelMetadata>.TypeInformation typeInformation = new AssociatedMetadataProvider<TModelMetadata>.TypeInformation();
			ICustomTypeDescriptor customTypeDescriptor = TypeDescriptorHelper.Get(type);
			typeInformation.TypeDescriptor = customTypeDescriptor;
			AssociatedMetadataProvider<TModelMetadata>.TypeInformation typeInformation2 = typeInformation;
			Type containerType = null;
			string propertyName = null;
			typeInformation2.Prototype = this.CreateMetadataPrototype(AssociatedMetadataProvider<TModelMetadata>.AsAttributes(customTypeDescriptor.GetAttributes()), containerType, type, propertyName);
			Dictionary<string, AssociatedMetadataProvider<TModelMetadata>.PropertyInformation> dictionary = new Dictionary<string, AssociatedMetadataProvider<TModelMetadata>.PropertyInformation>();
			foreach (object obj in customTypeDescriptor.GetProperties())
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				dictionary.Add(propertyDescriptor.Name, this.CreatePropertyInformation(type, propertyDescriptor));
			}
			typeInformation.Properties = dictionary;
			return typeInformation;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		private AssociatedMetadataProvider<TModelMetadata>.PropertyInformation CreatePropertyInformation(Type containerType, PropertyDescriptor property)
		{
			return new AssociatedMetadataProvider<TModelMetadata>.PropertyInformation
			{
				ValueAccessor = AssociatedMetadataProvider<TModelMetadata>.CreatePropertyValueAccessor(property),
				Prototype = this.CreateMetadataPrototype(AssociatedMetadataProvider<TModelMetadata>.AsAttributes(property.Attributes), containerType, property.PropertyType, property.Name)
			};
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		private static IEnumerable<Attribute> AsAttributes(IEnumerable attributes)
		{
			foreach (object attribute in attributes)
			{
				yield return attribute as Attribute;
			}
			yield break;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		private static Func<object, object> CreatePropertyValueAccessor(PropertyDescriptor property)
		{
			Type componentType = property.ComponentType;
			if (componentType.IsVisible)
			{
				string name = property.Name;
				PropertyInfo property2 = componentType.GetProperty(name, property.PropertyType);
				if (property2 != null && property2.CanRead)
				{
					MethodInfo getMethod = property2.GetGetMethod();
					if (getMethod != null)
					{
						return AssociatedMetadataProvider<TModelMetadata>.CreateDynamicValueAccessor(getMethod, componentType, name);
					}
				}
			}
			return (object container) => property.GetValue(container);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000F480 File Offset: 0x0000D680
		private static Func<object, object> CreateDynamicValueAccessor(MethodInfo getMethodInfo, Type declaringType, string propertyName)
		{
			Type returnType = getMethodInfo.ReturnType;
			DynamicMethod dynamicMethod = new DynamicMethod("Get" + propertyName + "From" + declaringType.Name, typeof(object), new Type[]
			{
				typeof(object)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ldarg_0);
			if (declaringType.IsValueType)
			{
				ilgenerator.Emit(OpCodes.Unbox, declaringType);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Castclass, declaringType);
			}
			if (declaringType.IsValueType || !getMethodInfo.IsVirtual || getMethodInfo.IsFinal)
			{
				ilgenerator.Emit(OpCodes.Call, getMethodInfo);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Callvirt, getMethodInfo);
			}
			if (returnType.IsValueType)
			{
				ilgenerator.Emit(OpCodes.Box, returnType);
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (Func<object, object>)dynamicMethod.CreateDelegate(typeof(Func<object, object>));
		}

		// Token: 0x04000119 RID: 281
		private ConcurrentDictionary<Type, AssociatedMetadataProvider<TModelMetadata>.TypeInformation> _typeInfoCache = new ConcurrentDictionary<Type, AssociatedMetadataProvider<TModelMetadata>.TypeInformation>();

		// Token: 0x020000A5 RID: 165
		private class TypeInformation
		{
			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000F57C File Offset: 0x0000D77C
			// (set) Token: 0x060003B5 RID: 949 RVA: 0x0000F584 File Offset: 0x0000D784
			public ICustomTypeDescriptor TypeDescriptor { get; set; }

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000F58D File Offset: 0x0000D78D
			// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000F595 File Offset: 0x0000D795
			public TModelMetadata Prototype { get; set; }

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000F59E File Offset: 0x0000D79E
			// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000F5A6 File Offset: 0x0000D7A6
			public Dictionary<string, AssociatedMetadataProvider<TModelMetadata>.PropertyInformation> Properties { get; set; }
		}

		// Token: 0x020000A6 RID: 166
		private class PropertyInformation
		{
			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060003BB RID: 955 RVA: 0x0000F5B7 File Offset: 0x0000D7B7
			// (set) Token: 0x060003BC RID: 956 RVA: 0x0000F5BF File Offset: 0x0000D7BF
			public Func<object, object> ValueAccessor { get; set; }

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060003BD RID: 957 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
			// (set) Token: 0x060003BE RID: 958 RVA: 0x0000F5D0 File Offset: 0x0000D7D0
			public TModelMetadata Prototype { get; set; }
		}
	}
}

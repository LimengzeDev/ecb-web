using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x02000309 RID: 777
	internal static class TargetFrameworkUtil
	{
		// Token: 0x060023D4 RID: 9172 RVA: 0x00074FC4 File Offset: 0x000731C4
		private static TargetFrameworkUtil.MemberCache GetMemberCache(Type type)
		{
			TargetFrameworkUtil.MemberCache memberCache = null;
			if (!TargetFrameworkUtil.s_memberCache.TryGetValue(type, out memberCache))
			{
				memberCache = new TargetFrameworkUtil.MemberCache();
				TargetFrameworkUtil.s_memberCache.TryAdd(type, memberCache);
			}
			return memberCache;
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00074FF6 File Offset: 0x000731F6
		private static Tuple<string, int> MakeTuple(string name, BindingFlags bindingAttr)
		{
			return new Tuple<string, int>(name, (int)bindingAttr);
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x00075000 File Offset: 0x00073200
		private static TypeDescriptionProviderService TypeDescriptionProviderService
		{
			get
			{
				if (TargetFrameworkUtil.DesignerHost == null)
				{
					return null;
				}
				return TargetFrameworkUtil.DesignerHost.GetService(typeof(TypeDescriptionProviderService)) as TypeDescriptionProviderService;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x00075031 File Offset: 0x00073231
		// (set) Token: 0x060023D8 RID: 9176 RVA: 0x00075038 File Offset: 0x00073238
		internal static IDesignerHost DesignerHost { get; set; }

		// Token: 0x17000A02 RID: 2562
		// (set) Token: 0x060023D9 RID: 9177 RVA: 0x00075040 File Offset: 0x00073240
		internal static ClientBuildManagerTypeDescriptionProviderBridge CBMTypeDescriptionProviderBridge
		{
			set
			{
				TargetFrameworkUtil.s_cbmTdpBridge = value;
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x00075048 File Offset: 0x00073248
		private static TypeDescriptionProvider GetTargetFrameworkProvider(object obj)
		{
			TypeDescriptionProviderService typeDescriptionProviderService = TargetFrameworkUtil.TypeDescriptionProviderService;
			if (typeDescriptionProviderService != null)
			{
				return typeDescriptionProviderService.GetProvider(obj);
			}
			return null;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x00075068 File Offset: 0x00073268
		private static TypeDescriptionProvider GetTargetFrameworkProvider(Type type)
		{
			TypeDescriptionProviderService typeDescriptionProviderService = TargetFrameworkUtil.TypeDescriptionProviderService;
			if (typeDescriptionProviderService != null)
			{
				return typeDescriptionProviderService.GetProvider(type);
			}
			return null;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x00075088 File Offset: 0x00073288
		private static ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			TypeDescriptionProvider targetFrameworkProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(type);
			if (targetFrameworkProvider != null)
			{
				ICustomTypeDescriptor typeDescriptor = targetFrameworkProvider.GetTypeDescriptor(type);
				if (typeDescriptor != null)
				{
					return typeDescriptor;
				}
			}
			return null;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x000750B0 File Offset: 0x000732B0
		private static ICustomTypeDescriptor GetTypeDescriptor(object obj)
		{
			TypeDescriptionProvider targetFrameworkProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(obj);
			if (targetFrameworkProvider != null)
			{
				ICustomTypeDescriptor typeDescriptor = targetFrameworkProvider.GetTypeDescriptor(obj);
				if (typeDescriptor != null)
				{
					return typeDescriptor;
				}
			}
			return null;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x000750D8 File Offset: 0x000732D8
		private static Type GetReflectionType(Type type)
		{
			if (type == null)
			{
				return null;
			}
			TypeDescriptionProvider targetFrameworkProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(type);
			if (targetFrameworkProvider != null)
			{
				return targetFrameworkProvider.GetReflectionType(type);
			}
			return type;
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x00075104 File Offset: 0x00073304
		private static Type[] GetReflectionTypes(Type[] types)
		{
			if (types == null)
			{
				return null;
			}
			IEnumerable<Type> source = from t in types
			select TargetFrameworkUtil.GetReflectionType(t);
			return source.ToArray<Type>();
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x00075144 File Offset: 0x00073344
		internal static PropertyInfo GetProperty(Type type, string name, BindingFlags bindingAttr, Type returnType = null, Type[] types = null, bool throwAmbiguousMatchException = false)
		{
			if (types == null)
			{
				types = Type.EmptyTypes;
			}
			if (TargetFrameworkUtil.SkipCache || returnType != null || types != Type.EmptyTypes)
			{
				return TargetFrameworkUtil.GetPropertyHelper(type, name, bindingAttr, returnType, types, throwAmbiguousMatchException);
			}
			PropertyInfo propertyInfo = null;
			TargetFrameworkUtil.MemberCache memberCache = TargetFrameworkUtil.GetMemberCache(type);
			Tuple<string, int> key = TargetFrameworkUtil.MakeTuple(name, bindingAttr);
			if (!memberCache.Properties.TryGetValue(key, out propertyInfo))
			{
				propertyInfo = TargetFrameworkUtil.GetPropertyHelper(type, name, bindingAttr, returnType, types, throwAmbiguousMatchException);
				memberCache.Properties.TryAdd(key, propertyInfo);
			}
			return propertyInfo;
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x000751C4 File Offset: 0x000733C4
		private static PropertyInfo GetPropertyHelper(Type type, string name, BindingFlags bindingAttr, Type returnType, Type[] types, bool throwAmbiguousMatchException)
		{
			try
			{
				bool flag;
				if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
				{
					Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
					flag = TargetFrameworkUtil.s_cbmTdpBridge.HasProperty(typeToUseForCBMBridge, name, bindingAttr, returnType, types);
				}
				else
				{
					Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
					Type reflectionType2 = TargetFrameworkUtil.GetReflectionType(returnType);
					Type[] reflectionTypes = TargetFrameworkUtil.GetReflectionTypes(types);
					PropertyInfo property = reflectionType.GetProperty(name, bindingAttr, null, reflectionType2, reflectionTypes, null);
					flag = (property != null);
				}
				if (flag)
				{
					return type.GetProperty(name, bindingAttr, null, returnType, types, null);
				}
			}
			catch (AmbiguousMatchException)
			{
				if (throwAmbiguousMatchException)
				{
					throw;
				}
				return TargetFrameworkUtil.GetMostSpecificProperty(type, name, bindingAttr, returnType, types);
			}
			return null;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0007526C File Offset: 0x0007346C
		internal static FieldInfo GetField(Type type, string name, BindingFlags bindingAttr)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetFieldInfo(type, name, bindingAttr);
			}
			FieldInfo fieldInfo = null;
			TargetFrameworkUtil.MemberCache memberCache = TargetFrameworkUtil.GetMemberCache(type);
			Tuple<string, int> key = TargetFrameworkUtil.MakeTuple(name, bindingAttr);
			if (!memberCache.Fields.TryGetValue(key, out fieldInfo))
			{
				fieldInfo = TargetFrameworkUtil.GetFieldInfo(type, name, bindingAttr);
				memberCache.Fields.TryAdd(key, fieldInfo);
			}
			return fieldInfo;
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000752C4 File Offset: 0x000734C4
		private static FieldInfo GetFieldInfo(Type type, string name, BindingFlags bindingAttr)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
				bool flag = TargetFrameworkUtil.s_cbmTdpBridge.HasField(typeToUseForCBMBridge, name, bindingAttr);
				if (flag)
				{
					return type.GetField(name, bindingAttr);
				}
				return null;
			}
			else
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				FieldInfo field = reflectionType.GetField(name, bindingAttr);
				if (field != null)
				{
					return type.GetField(name, bindingAttr);
				}
				return null;
			}
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x00075328 File Offset: 0x00073528
		internal static EventInfo GetEvent(Type type, string name)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetEventInfo(type, name);
			}
			EventInfo eventInfo = null;
			TargetFrameworkUtil.MemberCache memberCache = TargetFrameworkUtil.GetMemberCache(type);
			if (!memberCache.Events.TryGetValue(name, out eventInfo))
			{
				eventInfo = TargetFrameworkUtil.GetEventInfo(type, name);
				memberCache.Events.TryAdd(name, eventInfo);
			}
			return eventInfo;
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x00075374 File Offset: 0x00073574
		private static EventInfo GetEventInfo(Type type, string name)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
				bool flag = TargetFrameworkUtil.s_cbmTdpBridge.HasEvent(typeToUseForCBMBridge, name);
				if (flag)
				{
					return type.GetEvent(name);
				}
				return null;
			}
			else
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				EventInfo @event = reflectionType.GetEvent(name);
				if (@event != null)
				{
					return type.GetEvent(name);
				}
				return null;
			}
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000753D4 File Offset: 0x000735D4
		internal static PropertyDescriptorCollection GetProperties(Type type)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetPropertyDescriptorCollection(type);
			}
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			if (!TargetFrameworkUtil.s_typePropertyDescriptorCollectionDict.TryGetValue(type, out propertyDescriptorCollection))
			{
				propertyDescriptorCollection = TargetFrameworkUtil.GetPropertyDescriptorCollection(type);
				TargetFrameworkUtil.s_typePropertyDescriptorCollectionDict.TryAdd(type, propertyDescriptorCollection);
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00075418 File Offset: 0x00073618
		private static PropertyDescriptorCollection GetPropertyDescriptorCollection(Type type)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				return TargetFrameworkUtil.GetFilteredPropertyDescriptorCollection(type, null);
			}
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(type);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetProperties();
			}
			return TypeDescriptor.GetProperties(type);
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x00075454 File Offset: 0x00073654
		internal static PropertyDescriptorCollection GetProperties(object obj)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetPropertyDescriptorCollection(obj);
			}
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			if (!TargetFrameworkUtil.s_objectPropertyDescriptorCollectionDict.TryGetValue(obj, out propertyDescriptorCollection))
			{
				propertyDescriptorCollection = TargetFrameworkUtil.GetPropertyDescriptorCollection(obj);
				TargetFrameworkUtil.s_objectPropertyDescriptorCollectionDict.TryAdd(obj, propertyDescriptorCollection);
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00075498 File Offset: 0x00073698
		private static PropertyDescriptorCollection GetPropertyDescriptorCollection(object obj)
		{
			Type type = obj.GetType();
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				return TargetFrameworkUtil.GetFilteredPropertyDescriptorCollection(type, obj);
			}
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(obj);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetProperties();
			}
			return TypeDescriptor.GetProperties(obj);
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000754DC File Offset: 0x000736DC
		private static PropertyDescriptorCollection GetFilteredPropertyDescriptorCollection(Type objectType, object instance)
		{
			PropertyDescriptorCollection propertyDescriptors = null;
			if (instance != null)
			{
				propertyDescriptors = TypeDescriptor.GetProperties(instance);
			}
			else
			{
				if (!(objectType != null))
				{
					throw new ArgumentException("At least one argument should be non-null");
				}
				propertyDescriptors = TypeDescriptor.GetProperties(objectType);
			}
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(objectType);
			string[] filteredProperties = TargetFrameworkUtil.s_cbmTdpBridge.GetFilteredProperties(typeToUseForCBMBridge, bindingFlags);
			IEnumerable<PropertyDescriptor> source = from p in filteredProperties
			let d = propertyDescriptors[p]
			where d != null
			select d;
			return new PropertyDescriptorCollection(source.ToArray<PropertyDescriptor>());
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000755A8 File Offset: 0x000737A8
		internal static EventDescriptorCollection GetEvents(Type type)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetEventDescriptorCollection(type);
			}
			EventDescriptorCollection eventDescriptorCollection = null;
			if (!TargetFrameworkUtil.s_eventDescriptorCollectionDict.TryGetValue(type, out eventDescriptorCollection))
			{
				eventDescriptorCollection = TargetFrameworkUtil.GetEventDescriptorCollection(type);
				TargetFrameworkUtil.s_eventDescriptorCollectionDict.TryAdd(type, eventDescriptorCollection);
			}
			return eventDescriptorCollection;
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000755EC File Offset: 0x000737EC
		private static EventDescriptorCollection GetEventDescriptorCollection(Type type)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				return TargetFrameworkUtil.GetFilteredEventDescriptorCollection(type, null);
			}
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(type);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetEvents();
			}
			return TypeDescriptor.GetEvents(type);
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x00075628 File Offset: 0x00073828
		private static EventDescriptorCollection GetFilteredEventDescriptorCollection(Type objectType, object instance)
		{
			EventDescriptorCollection eventDescriptors = null;
			if (instance != null)
			{
				eventDescriptors = TypeDescriptor.GetEvents(instance);
			}
			else
			{
				if (!(objectType != null))
				{
					throw new ArgumentException("At least one argument should be non-null");
				}
				eventDescriptors = TypeDescriptor.GetEvents(objectType);
			}
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(objectType);
			string[] filteredEvents = TargetFrameworkUtil.s_cbmTdpBridge.GetFilteredEvents(typeToUseForCBMBridge, bindingFlags);
			IEnumerable<EventDescriptor> source = from e in filteredEvents
			let d = eventDescriptors[e]
			where d != null
			select d;
			return new EventDescriptorCollection(source.ToArray<EventDescriptor>());
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000756F4 File Offset: 0x000738F4
		internal static AttributeCollection GetAttributes(Type type)
		{
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(type);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetAttributes();
			}
			return TypeDescriptor.GetAttributes(type);
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x00075718 File Offset: 0x00073918
		internal static object[] GetCustomAttributes(Type type, Type attributeType, bool inherit)
		{
			Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
			return reflectionType.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x00075734 File Offset: 0x00073934
		internal static string TypeNameConverter(Type type)
		{
			string result = null;
			if (type != null)
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				if (reflectionType != null)
				{
					result = reflectionType.AssemblyQualifiedName;
				}
			}
			return result;
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x00075764 File Offset: 0x00073964
		private static bool IsFrameworkType(Type type)
		{
			bool flag;
			if (!TargetFrameworkUtil.s_isFrameworkType.TryGetValue(type, out flag))
			{
				Assembly assembly = type.Assembly;
				string text;
				ReferenceAssemblyType pathToReferenceAssembly = AssemblyResolver.GetPathToReferenceAssembly(assembly, out text);
				flag = (pathToReferenceAssembly != ReferenceAssemblyType.NonFrameworkAssembly);
				TargetFrameworkUtil.s_isFrameworkType.TryAdd(type, flag);
			}
			return flag;
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000757A8 File Offset: 0x000739A8
		private static PropertyInfo GetMostSpecificProperty(Type type, string name, BindingFlags additionalFlags, Type returnType, Type[] types)
		{
			BindingFlags bindingFlags = BindingFlags.DeclaredOnly;
			bindingFlags |= additionalFlags;
			Type type2 = type;
			while (type2 != null)
			{
				PropertyInfo property = TargetFrameworkUtil.GetProperty(type2, name, bindingFlags, returnType, types, true);
				if (property != null)
				{
					return property;
				}
				type2 = type2.BaseType;
			}
			return null;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x000757E8 File Offset: 0x000739E8
		private static Type GetTypeToUseForCBMBridge(Type type)
		{
			if (!type.IsGenericType)
			{
				return type;
			}
			return type.GetGenericTypeDefinition();
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000757FC File Offset: 0x000739FC
		internal static bool HasMethod(Type type, string name, BindingFlags bindingAttr)
		{
			bool result;
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
				result = TargetFrameworkUtil.s_cbmTdpBridge.HasMethod(typeToUseForCBMBridge, name, bindingAttr);
			}
			else
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				MethodInfo method = reflectionType.GetMethod(name, bindingAttr);
				result = (method != null);
			}
			return result;
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x0007584A File Offset: 0x00073A4A
		private static bool SkipCache
		{
			get
			{
				return TargetFrameworkUtil.s_cbmTdpBridge == null;
			}
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x00075854 File Offset: 0x00073A54
		internal static bool IsSupportedType(Type type)
		{
			TypeDescriptionProvider typeDescriptionProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(type);
			if (typeDescriptionProvider == null)
			{
				typeDescriptionProvider = TypeDescriptor.GetProvider(type);
			}
			return typeDescriptionProvider.IsSupportedType(type);
		}

		// Token: 0x04001CD5 RID: 7381
		private static ConcurrentDictionary<Type, TargetFrameworkUtil.MemberCache> s_memberCache = new ConcurrentDictionary<Type, TargetFrameworkUtil.MemberCache>();

		// Token: 0x04001CD6 RID: 7382
		private static ClientBuildManagerTypeDescriptionProviderBridge s_cbmTdpBridge;

		// Token: 0x04001CD7 RID: 7383
		private static ConcurrentDictionary<Type, PropertyDescriptorCollection> s_typePropertyDescriptorCollectionDict = new ConcurrentDictionary<Type, PropertyDescriptorCollection>();

		// Token: 0x04001CD8 RID: 7384
		private static ConcurrentDictionary<object, PropertyDescriptorCollection> s_objectPropertyDescriptorCollectionDict = new ConcurrentDictionary<object, PropertyDescriptorCollection>();

		// Token: 0x04001CD9 RID: 7385
		private static ConcurrentDictionary<Type, EventDescriptorCollection> s_eventDescriptorCollectionDict = new ConcurrentDictionary<Type, EventDescriptorCollection>();

		// Token: 0x04001CDA RID: 7386
		private static ConcurrentDictionary<Type, bool> s_isFrameworkType = new ConcurrentDictionary<Type, bool>();

		// Token: 0x02000988 RID: 2440
		private class MemberCache
		{
			// Token: 0x06006A50 RID: 27216 RVA: 0x000031C1 File Offset: 0x000013C1
			internal MemberCache()
			{
			}

			// Token: 0x17001D3A RID: 7482
			// (get) Token: 0x06006A51 RID: 27217 RVA: 0x0017B8B2 File Offset: 0x00179AB2
			internal ConcurrentDictionary<string, EventInfo> Events
			{
				get
				{
					if (this._events == null)
					{
						this._events = new ConcurrentDictionary<string, EventInfo>();
					}
					return this._events;
				}
			}

			// Token: 0x17001D3B RID: 7483
			// (get) Token: 0x06006A52 RID: 27218 RVA: 0x0017B8CD File Offset: 0x00179ACD
			internal ConcurrentDictionary<Tuple<string, int>, FieldInfo> Fields
			{
				get
				{
					if (this._fields == null)
					{
						this._fields = new ConcurrentDictionary<Tuple<string, int>, FieldInfo>();
					}
					return this._fields;
				}
			}

			// Token: 0x17001D3C RID: 7484
			// (get) Token: 0x06006A53 RID: 27219 RVA: 0x0017B8E8 File Offset: 0x00179AE8
			internal ConcurrentDictionary<Tuple<string, int>, PropertyInfo> Properties
			{
				get
				{
					if (this._properties == null)
					{
						this._properties = new ConcurrentDictionary<Tuple<string, int>, PropertyInfo>();
					}
					return this._properties;
				}
			}

			// Token: 0x040038BD RID: 14525
			private ConcurrentDictionary<string, EventInfo> _events;

			// Token: 0x040038BE RID: 14526
			private ConcurrentDictionary<Tuple<string, int>, FieldInfo> _fields;

			// Token: 0x040038BF RID: 14527
			private ConcurrentDictionary<Tuple<string, int>, PropertyInfo> _properties;
		}
	}
}

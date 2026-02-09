using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200017F RID: 383
	internal class TypeScope
	{
		// Token: 0x06001975 RID: 6517 RVA: 0x000716D8 File Offset: 0x0006F8D8
		static TypeScope()
		{
			TypeScope.AddPrimitive(typeof(string), "string", "String", (TypeFlags)2106);
			TypeScope.AddPrimitive(typeof(int), "int", "Int32", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(bool), "boolean", "Boolean", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(short), "short", "Int16", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(long), "long", "Int64", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(float), "float", "Single", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(double), "double", "Double", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(decimal), "decimal", "Decimal", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(DateTime), "dateTime", "DateTime", (TypeFlags)4200);
			TypeScope.AddPrimitive(typeof(XmlQualifiedName), "QName", "XmlQualifiedName", (TypeFlags)5226);
			TypeScope.AddPrimitive(typeof(byte), "unsignedByte", "Byte", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(sbyte), "byte", "SByte", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(ushort), "unsignedShort", "UInt16", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(uint), "unsignedInt", "UInt32", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(ulong), "unsignedLong", "UInt64", (TypeFlags)4136);
			TypeScope.AddPrimitive(typeof(DateTime), "date", "Date", (TypeFlags)4328);
			TypeScope.AddPrimitive(typeof(DateTime), "time", "Time", (TypeFlags)4328);
			TypeScope.AddPrimitive(typeof(string), "Name", "XmlName", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(string), "NCName", "XmlNCName", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(string), "NMTOKEN", "XmlNmToken", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(string), "NMTOKENS", "XmlNmTokens", (TypeFlags)234);
			TypeScope.AddPrimitive(typeof(byte[]), "base64Binary", "ByteArrayBase64", (TypeFlags)6890);
			TypeScope.AddPrimitive(typeof(byte[]), "hexBinary", "ByteArrayHex", (TypeFlags)6890);
			XmlSchemaPatternFacet xmlSchemaPatternFacet = new XmlSchemaPatternFacet();
			xmlSchemaPatternFacet.Value = "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";
			TypeScope.AddNonXsdPrimitive(typeof(Guid), "guid", "http://microsoft.com/wsdl/types/", "Guid", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), new XmlSchemaFacet[]
			{
				xmlSchemaPatternFacet
			}, (TypeFlags)4648);
			TypeScope.AddNonXsdPrimitive(typeof(char), "char", "http://microsoft.com/wsdl/types/", "Char", new XmlQualifiedName("unsignedShort", "http://www.w3.org/2001/XMLSchema"), new XmlSchemaFacet[0], (TypeFlags)616);
			if (LocalAppContextSwitches.EnableTimeSpanSerialization)
			{
				TypeScope.AddNonXsdPrimitive(typeof(TimeSpan), "TimeSpan", "http://microsoft.com/wsdl/types/", "TimeSpan", new XmlQualifiedName("duration", "http://www.w3.org/2001/XMLSchema"), new XmlSchemaFacet[0], (TypeFlags)4136);
			}
			TypeScope.AddSoapEncodedTypes("http://schemas.xmlsoap.org/soap/encoding/");
			TypeScope.AddPrimitive(typeof(string), "normalizedString", "String", (TypeFlags)2234);
			for (int i = 0; i < TypeScope.unsupportedTypes.Length; i++)
			{
				TypeScope.AddPrimitive(typeof(string), TypeScope.unsupportedTypes[i], "String", (TypeFlags)32954);
			}
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x00071B8C File Offset: 0x0006FD8C
		internal static bool IsKnownType(Type type)
		{
			if (type == typeof(object))
			{
				return true;
			}
			if (type.IsEnum)
			{
				return false;
			}
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Boolean:
				return true;
			case TypeCode.Char:
				return true;
			case TypeCode.SByte:
				return true;
			case TypeCode.Byte:
				return true;
			case TypeCode.Int16:
				return true;
			case TypeCode.UInt16:
				return true;
			case TypeCode.Int32:
				return true;
			case TypeCode.UInt32:
				return true;
			case TypeCode.Int64:
				return true;
			case TypeCode.UInt64:
				return true;
			case TypeCode.Single:
				return true;
			case TypeCode.Double:
				return true;
			case TypeCode.Decimal:
				return true;
			case TypeCode.DateTime:
				return true;
			case TypeCode.String:
				return true;
			}
			return type == typeof(XmlQualifiedName) || type == typeof(byte[]) || type == typeof(Guid) || (LocalAppContextSwitches.EnableTimeSpanSerialization && type == typeof(TimeSpan)) || type == typeof(XmlNode[]);
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00071C94 File Offset: 0x0006FE94
		private static void AddSoapEncodedTypes(string ns)
		{
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "normalizedString", ns, "String", new XmlQualifiedName("normalizedString", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)2218);
			for (int i = 0; i < TypeScope.unsupportedTypes.Length; i++)
			{
				TypeScope.AddSoapEncodedPrimitive(typeof(string), TypeScope.unsupportedTypes[i], ns, "String", new XmlQualifiedName(TypeScope.unsupportedTypes[i], "http://www.w3.org/2001/XMLSchema"), (TypeFlags)32938);
			}
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "string", ns, "String", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)58);
			TypeScope.AddSoapEncodedPrimitive(typeof(int), "int", ns, "Int32", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(bool), "boolean", ns, "Boolean", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(short), "short", ns, "Int16", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(long), "long", ns, "Int64", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(float), "float", ns, "Single", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(double), "double", ns, "Double", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(decimal), "decimal", ns, "Decimal", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(DateTime), "dateTime", ns, "DateTime", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4200);
			TypeScope.AddSoapEncodedPrimitive(typeof(XmlQualifiedName), "QName", ns, "XmlQualifiedName", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)5226);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte), "unsignedByte", ns, "Byte", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(sbyte), "byte", ns, "SByte", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(ushort), "unsignedShort", ns, "UInt16", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(uint), "unsignedInt", ns, "UInt32", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(ulong), "unsignedLong", ns, "UInt64", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4136);
			TypeScope.AddSoapEncodedPrimitive(typeof(DateTime), "date", ns, "Date", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4328);
			TypeScope.AddSoapEncodedPrimitive(typeof(DateTime), "time", ns, "Time", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4328);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "Name", ns, "XmlName", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "NCName", ns, "XmlNCName", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "NMTOKEN", ns, "XmlNmToken", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "NMTOKENS", ns, "XmlNmTokens", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)234);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte[]), "base64Binary", ns, "ByteArrayBase64", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4842);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte[]), "hexBinary", ns, "ByteArrayHex", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)4842);
			TypeScope.AddSoapEncodedPrimitive(typeof(string), "arrayCoordinate", ns, "String", new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)40);
			TypeScope.AddSoapEncodedPrimitive(typeof(byte[]), "base64", ns, "ByteArrayBase64", new XmlQualifiedName("base64Binary", "http://www.w3.org/2001/XMLSchema"), (TypeFlags)554);
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x0007218C File Offset: 0x0007038C
		private static void AddPrimitive(Type type, string dataTypeName, string formatterName, TypeFlags flags)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
			xmlSchemaSimpleType.Name = dataTypeName;
			TypeDesc value = new TypeDesc(type, true, xmlSchemaSimpleType, formatterName, flags);
			if (TypeScope.primitiveTypes[type] == null)
			{
				TypeScope.primitiveTypes.Add(type, value);
			}
			TypeScope.primitiveDataTypes.Add(xmlSchemaSimpleType, value);
			TypeScope.primitiveNames.Add(dataTypeName, "http://www.w3.org/2001/XMLSchema", value);
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x000721E8 File Offset: 0x000703E8
		private static void AddNonXsdPrimitive(Type type, string dataTypeName, string ns, string formatterName, XmlQualifiedName baseTypeName, XmlSchemaFacet[] facets, TypeFlags flags)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
			xmlSchemaSimpleType.Name = dataTypeName;
			XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = new XmlSchemaSimpleTypeRestriction();
			xmlSchemaSimpleTypeRestriction.BaseTypeName = baseTypeName;
			foreach (XmlSchemaFacet item in facets)
			{
				xmlSchemaSimpleTypeRestriction.Facets.Add(item);
			}
			xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeRestriction;
			TypeDesc value = new TypeDesc(type, false, xmlSchemaSimpleType, formatterName, flags);
			if (TypeScope.primitiveTypes[type] == null)
			{
				TypeScope.primitiveTypes.Add(type, value);
			}
			TypeScope.primitiveDataTypes.Add(xmlSchemaSimpleType, value);
			TypeScope.primitiveNames.Add(dataTypeName, ns, value);
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x0007227E File Offset: 0x0007047E
		private static void AddSoapEncodedPrimitive(Type type, string dataTypeName, string ns, string formatterName, XmlQualifiedName baseTypeName, TypeFlags flags)
		{
			TypeScope.AddNonXsdPrimitive(type, dataTypeName, ns, formatterName, baseTypeName, new XmlSchemaFacet[0], flags);
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x00072293 File Offset: 0x00070493
		internal TypeDesc GetTypeDesc(string name, string ns)
		{
			return this.GetTypeDesc(name, ns, (TypeFlags)56);
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x000722A0 File Offset: 0x000704A0
		internal TypeDesc GetTypeDesc(string name, string ns, TypeFlags flags)
		{
			TypeDesc typeDesc = (TypeDesc)TypeScope.primitiveNames[name, ns];
			if (typeDesc != null && (typeDesc.Flags & flags) != TypeFlags.None)
			{
				return typeDesc;
			}
			return null;
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x000722CF File Offset: 0x000704CF
		internal TypeDesc GetTypeDesc(XmlSchemaSimpleType dataType)
		{
			return (TypeDesc)TypeScope.primitiveDataTypes[dataType];
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000722E1 File Offset: 0x000704E1
		internal TypeDesc GetTypeDesc(Type type)
		{
			return this.GetTypeDesc(type, null, true, true);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000722ED File Offset: 0x000704ED
		internal TypeDesc GetTypeDesc(Type type, MemberInfo source)
		{
			return this.GetTypeDesc(type, source, true, true);
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x000722F9 File Offset: 0x000704F9
		internal TypeDesc GetTypeDesc(Type type, MemberInfo source, bool directReference)
		{
			return this.GetTypeDesc(type, source, directReference, true);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00072308 File Offset: 0x00070508
		internal TypeDesc GetTypeDesc(Type type, MemberInfo source, bool directReference, bool throwOnError)
		{
			if (type.ContainsGenericParameters)
			{
				throw new InvalidOperationException(Res.GetString("XmlUnsupportedOpenGenericType", new object[]
				{
					type.ToString()
				}));
			}
			TypeDesc typeDesc = (TypeDesc)TypeScope.primitiveTypes[type];
			if (typeDesc == null)
			{
				typeDesc = (TypeDesc)this.typeDescs[type];
				if (typeDesc == null)
				{
					typeDesc = this.ImportTypeDesc(type, source, directReference);
				}
			}
			if (throwOnError)
			{
				typeDesc.CheckSupported();
			}
			return typeDesc;
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0007237C File Offset: 0x0007057C
		internal TypeDesc GetArrayTypeDesc(Type type)
		{
			TypeDesc typeDesc = (TypeDesc)this.arrayTypeDescs[type];
			if (typeDesc == null)
			{
				typeDesc = this.GetTypeDesc(type);
				if (!typeDesc.IsArrayLike)
				{
					typeDesc = this.ImportTypeDesc(type, null, false);
				}
				typeDesc.CheckSupported();
				this.arrayTypeDescs.Add(type, typeDesc);
			}
			return typeDesc;
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x000723CC File Offset: 0x000705CC
		internal TypeMapping GetTypeMappingFromTypeDesc(TypeDesc typeDesc)
		{
			foreach (object obj in this.TypeMappings)
			{
				TypeMapping typeMapping = (TypeMapping)obj;
				if (typeMapping.TypeDesc == typeDesc)
				{
					return typeMapping;
				}
			}
			return null;
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00072430 File Offset: 0x00070630
		internal Type GetTypeFromTypeDesc(TypeDesc typeDesc)
		{
			if (typeDesc.Type != null)
			{
				return typeDesc.Type;
			}
			foreach (object obj in this.typeDescs)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (dictionaryEntry.Value == typeDesc)
				{
					return dictionaryEntry.Key as Type;
				}
			}
			return null;
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x000724B4 File Offset: 0x000706B4
		private TypeDesc ImportTypeDesc(Type type, MemberInfo memberInfo, bool directReference)
		{
			Type type2 = null;
			Type type3 = null;
			TypeFlags typeFlags = TypeFlags.None;
			Exception ex = null;
			if (!type.IsPublic && !type.IsNestedPublic)
			{
				typeFlags |= TypeFlags.Unsupported;
				ex = new InvalidOperationException(Res.GetString("XmlTypeInaccessible", new object[]
				{
					type.FullName
				}));
			}
			else if (directReference && type.IsAbstract && type.IsSealed)
			{
				typeFlags |= TypeFlags.Unsupported;
				ex = new InvalidOperationException(Res.GetString("XmlTypeStatic", new object[]
				{
					type.FullName
				}));
			}
			if (DynamicAssemblies.IsTypeDynamic(type))
			{
				typeFlags |= TypeFlags.UseReflection;
			}
			if (!type.IsValueType)
			{
				typeFlags |= TypeFlags.Reference;
			}
			TypeKind typeKind;
			if (type == typeof(object))
			{
				typeKind = TypeKind.Root;
				typeFlags |= TypeFlags.HasDefaultConstructor;
			}
			else if (type == typeof(ValueType))
			{
				typeKind = TypeKind.Enum;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					ex = new NotSupportedException(Res.GetString("XmlSerializerUnsupportedType", new object[]
					{
						type.FullName
					}));
				}
			}
			else if (type == typeof(void))
			{
				typeKind = TypeKind.Void;
			}
			else if (typeof(IXmlSerializable).IsAssignableFrom(type))
			{
				typeKind = TypeKind.Serializable;
				typeFlags |= (TypeFlags)36;
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			else if (type.IsArray)
			{
				typeKind = TypeKind.Array;
				if (type.GetArrayRank() > 1)
				{
					typeFlags |= TypeFlags.Unsupported;
					if (ex == null)
					{
						ex = new NotSupportedException(Res.GetString("XmlUnsupportedRank", new object[]
						{
							type.FullName
						}));
					}
				}
				type2 = type.GetElementType();
				typeFlags |= TypeFlags.HasDefaultConstructor;
			}
			else if (typeof(ICollection).IsAssignableFrom(type) && !TypeScope.IsArraySegment(type))
			{
				typeKind = TypeKind.Collection;
				type2 = TypeScope.GetCollectionElementType(type, (memberInfo == null) ? null : (memberInfo.DeclaringType.FullName + "." + memberInfo.Name));
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			else if (type == typeof(XmlQualifiedName))
			{
				typeKind = TypeKind.Primitive;
			}
			else if (type.IsPrimitive)
			{
				typeKind = TypeKind.Primitive;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					ex = new NotSupportedException(Res.GetString("XmlSerializerUnsupportedType", new object[]
					{
						type.FullName
					}));
				}
			}
			else if (type.IsEnum)
			{
				typeKind = TypeKind.Enum;
			}
			else if (type.IsValueType)
			{
				typeKind = TypeKind.Struct;
				if (TypeScope.IsOptionalValue(type))
				{
					type3 = type.GetGenericArguments()[0];
					typeFlags |= TypeFlags.OptionalValue;
				}
				else
				{
					type3 = type.BaseType;
				}
				if (type.IsAbstract)
				{
					typeFlags |= TypeFlags.Abstract;
				}
			}
			else if (type.IsClass)
			{
				if (type == typeof(XmlAttribute))
				{
					typeKind = TypeKind.Attribute;
					typeFlags |= (TypeFlags)12;
				}
				else if (typeof(XmlNode).IsAssignableFrom(type))
				{
					typeKind = TypeKind.Node;
					type3 = type.BaseType;
					typeFlags |= (TypeFlags)52;
					if (typeof(XmlText).IsAssignableFrom(type))
					{
						typeFlags &= (TypeFlags)(-33);
					}
					else if (typeof(XmlElement).IsAssignableFrom(type))
					{
						typeFlags &= (TypeFlags)(-17);
					}
					else if (type.IsAssignableFrom(typeof(XmlAttribute)))
					{
						typeFlags |= TypeFlags.CanBeAttributeValue;
					}
				}
				else
				{
					typeKind = TypeKind.Class;
					type3 = type.BaseType;
					if (type.IsAbstract)
					{
						typeFlags |= TypeFlags.Abstract;
					}
				}
			}
			else if (type.IsInterface)
			{
				typeKind = TypeKind.Void;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					if (memberInfo == null)
					{
						ex = new NotSupportedException(Res.GetString("XmlUnsupportedInterface", new object[]
						{
							type.FullName
						}));
					}
					else
					{
						ex = new NotSupportedException(Res.GetString("XmlUnsupportedInterfaceDetails", new object[]
						{
							memberInfo.DeclaringType.FullName + "." + memberInfo.Name,
							type.FullName
						}));
					}
				}
			}
			else
			{
				typeKind = TypeKind.Void;
				typeFlags |= TypeFlags.Unsupported;
				if (ex == null)
				{
					ex = new NotSupportedException(Res.GetString("XmlSerializerUnsupportedType", new object[]
					{
						type.FullName
					}));
				}
			}
			if (typeKind == TypeKind.Class && !type.IsAbstract)
			{
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			if ((typeKind == TypeKind.Struct || typeKind == TypeKind.Class) && typeof(IEnumerable).IsAssignableFrom(type) && !TypeScope.IsArraySegment(type))
			{
				type2 = TypeScope.GetEnumeratorElementType(type, ref typeFlags);
				typeKind = TypeKind.Enumerable;
				typeFlags |= TypeScope.GetConstructorFlags(type, ref ex);
			}
			TypeDesc typeDesc = new TypeDesc(type, CodeIdentifier.MakeValid(TypeScope.TypeName(type)), type.ToString(), typeKind, null, typeFlags, null);
			typeDesc.Exception = ex;
			if (directReference && (typeDesc.IsClass || typeKind == TypeKind.Serializable))
			{
				typeDesc.CheckNeedConstructor();
			}
			if (typeDesc.IsUnsupported)
			{
				return typeDesc;
			}
			this.typeDescs.Add(type, typeDesc);
			if (type2 != null)
			{
				TypeDesc typeDesc2 = this.GetTypeDesc(type2, memberInfo, true, false);
				if (directReference && (typeDesc2.IsCollection || typeDesc2.IsEnumerable) && !typeDesc2.IsPrimitive)
				{
					typeDesc2.CheckNeedConstructor();
				}
				typeDesc.ArrayElementTypeDesc = typeDesc2;
			}
			if (type3 != null && type3 != typeof(object) && type3 != typeof(ValueType))
			{
				typeDesc.BaseTypeDesc = this.GetTypeDesc(type3, memberInfo, false, false);
			}
			if (type.IsNestedPublic)
			{
				Type declaringType = type.DeclaringType;
				while (declaringType != null && !declaringType.ContainsGenericParameters && (!declaringType.IsAbstract || !declaringType.IsSealed))
				{
					this.GetTypeDesc(declaringType, null, false);
					declaringType = declaringType.DeclaringType;
				}
			}
			return typeDesc;
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x00072A69 File Offset: 0x00070C69
		private static bool IsArraySegment(Type t)
		{
			return t.IsGenericType && t.GetGenericTypeDefinition() == typeof(ArraySegment<>);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x00072A8A File Offset: 0x00070C8A
		internal static bool IsOptionalValue(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>).GetGenericTypeDefinition();
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x00072AB4 File Offset: 0x00070CB4
		internal static string TypeName(Type t)
		{
			if (t.IsArray)
			{
				return "ArrayOf" + TypeScope.TypeName(t.GetElementType());
			}
			if (t.IsGenericType)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				string text = t.Name;
				int num = text.IndexOf("`", StringComparison.Ordinal);
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				stringBuilder.Append(text);
				stringBuilder.Append("Of");
				Type[] genericArguments = t.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					stringBuilder.Append(TypeScope.TypeName(genericArguments[i]));
					stringBuilder2.Append(genericArguments[i].Namespace);
				}
				return stringBuilder.ToString();
			}
			return t.Name;
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x00072B78 File Offset: 0x00070D78
		internal static Type GetArrayElementType(Type type, string memberInfo)
		{
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			if (TypeScope.IsArraySegment(type))
			{
				return null;
			}
			if (typeof(ICollection).IsAssignableFrom(type))
			{
				return TypeScope.GetCollectionElementType(type, memberInfo);
			}
			if (typeof(IEnumerable).IsAssignableFrom(type))
			{
				TypeFlags typeFlags = TypeFlags.None;
				return TypeScope.GetEnumeratorElementType(type, ref typeFlags);
			}
			return null;
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x00072BD8 File Offset: 0x00070DD8
		internal static MemberMapping[] GetAllMembers(StructMapping mapping)
		{
			if (mapping.BaseMapping == null)
			{
				return mapping.Members;
			}
			ArrayList arrayList = new ArrayList();
			TypeScope.GetAllMembers(mapping, arrayList);
			return (MemberMapping[])arrayList.ToArray(typeof(MemberMapping));
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00072C18 File Offset: 0x00070E18
		internal static void GetAllMembers(StructMapping mapping, ArrayList list)
		{
			if (mapping.BaseMapping != null)
			{
				TypeScope.GetAllMembers(mapping.BaseMapping, list);
			}
			for (int i = 0; i < mapping.Members.Length; i++)
			{
				list.Add(mapping.Members[i]);
			}
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x00072C5C File Offset: 0x00070E5C
		internal static MemberMapping[] GetAllMembers(StructMapping mapping, Dictionary<string, MemberInfo> memberInfos)
		{
			MemberMapping[] allMembers = TypeScope.GetAllMembers(mapping);
			TypeScope.PopulateMemberInfos(mapping, allMembers, memberInfos);
			return allMembers;
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x00072C7C File Offset: 0x00070E7C
		internal static MemberMapping[] GetSettableMembers(StructMapping structMapping)
		{
			ArrayList arrayList = new ArrayList();
			TypeScope.GetSettableMembers(structMapping, arrayList);
			return (MemberMapping[])arrayList.ToArray(typeof(MemberMapping));
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x00072CAC File Offset: 0x00070EAC
		private static void GetSettableMembers(StructMapping mapping, ArrayList list)
		{
			if (mapping.BaseMapping != null)
			{
				TypeScope.GetSettableMembers(mapping.BaseMapping, list);
			}
			if (mapping.Members != null)
			{
				foreach (MemberMapping memberMapping in mapping.Members)
				{
					MemberInfo memberInfo = memberMapping.MemberInfo;
					if (memberInfo != null && memberInfo.MemberType == MemberTypes.Property)
					{
						PropertyInfo propertyInfo = memberInfo as PropertyInfo;
						if (propertyInfo != null && !TypeScope.CanWriteProperty(propertyInfo, memberMapping.TypeDesc))
						{
							throw new InvalidOperationException(Res.GetString("XmlReadOnlyPropertyError", new object[]
							{
								propertyInfo.DeclaringType,
								propertyInfo.Name
							}));
						}
					}
					list.Add(memberMapping);
				}
			}
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x00072D5E File Offset: 0x00070F5E
		private static bool CanWriteProperty(PropertyInfo propertyInfo, TypeDesc typeDesc)
		{
			return typeDesc.Kind == TypeKind.Collection || typeDesc.Kind == TypeKind.Enumerable || (propertyInfo.SetMethod != null && propertyInfo.SetMethod.IsPublic);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00072D90 File Offset: 0x00070F90
		internal static MemberMapping[] GetSettableMembers(StructMapping mapping, Dictionary<string, MemberInfo> memberInfos)
		{
			MemberMapping[] settableMembers = TypeScope.GetSettableMembers(mapping);
			TypeScope.PopulateMemberInfos(mapping, settableMembers, memberInfos);
			return settableMembers;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00072DB0 File Offset: 0x00070FB0
		private static void PopulateMemberInfos(StructMapping structMapping, MemberMapping[] mappings, Dictionary<string, MemberInfo> memberInfos)
		{
			memberInfos.Clear();
			for (int i = 0; i < mappings.Length; i++)
			{
				memberInfos[mappings[i].Name] = mappings[i].MemberInfo;
				if (mappings[i].ChoiceIdentifier != null)
				{
					memberInfos[mappings[i].ChoiceIdentifier.MemberName] = mappings[i].ChoiceIdentifier.MemberInfo;
				}
				if (mappings[i].CheckSpecifiedMemberInfo != null)
				{
					memberInfos[mappings[i].Name + "Specified"] = mappings[i].CheckSpecifiedMemberInfo;
				}
			}
			Dictionary<string, MemberInfo> dictionary = null;
			MemberInfo value = null;
			foreach (KeyValuePair<string, MemberInfo> keyValuePair in memberInfos)
			{
				if (TypeScope.ShouldBeReplaced(keyValuePair.Value, structMapping.TypeDesc.Type, out value))
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<string, MemberInfo>();
					}
					dictionary.Add(keyValuePair.Key, value);
				}
			}
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, MemberInfo> keyValuePair2 in dictionary)
				{
					memberInfos[keyValuePair2.Key] = keyValuePair2.Value;
				}
				for (int j = 0; j < mappings.Length; j++)
				{
					MemberInfo memberInfo;
					if (dictionary.TryGetValue(mappings[j].Name, out memberInfo))
					{
						MemberMapping memberMapping = mappings[j].Clone();
						memberMapping.MemberInfo = memberInfo;
						mappings[j] = memberMapping;
					}
				}
			}
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00072F40 File Offset: 0x00071140
		private static bool ShouldBeReplaced(MemberInfo memberInfoToBeReplaced, Type derivedType, out MemberInfo replacedInfo)
		{
			replacedInfo = memberInfoToBeReplaced;
			Type type = derivedType;
			Type declaringType = memberInfoToBeReplaced.DeclaringType;
			if (declaringType.IsAssignableFrom(type))
			{
				while (type != declaringType)
				{
					TypeInfo typeInfo = type.GetTypeInfo();
					foreach (PropertyInfo propertyInfo in typeInfo.DeclaredProperties)
					{
						if (propertyInfo.Name == memberInfoToBeReplaced.Name)
						{
							replacedInfo = propertyInfo;
							if (replacedInfo != memberInfoToBeReplaced)
							{
								return true;
							}
						}
					}
					foreach (FieldInfo fieldInfo in typeInfo.DeclaredFields)
					{
						if (fieldInfo.Name == memberInfoToBeReplaced.Name)
						{
							replacedInfo = fieldInfo;
							if (replacedInfo != memberInfoToBeReplaced)
							{
								return true;
							}
						}
					}
					type = type.BaseType;
				}
			}
			return false;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0007304C File Offset: 0x0007124C
		private static TypeFlags GetConstructorFlags(Type type, ref Exception exception)
		{
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			if (constructor != null)
			{
				TypeFlags typeFlags = TypeFlags.HasDefaultConstructor;
				if (!constructor.IsPublic)
				{
					typeFlags |= TypeFlags.CtorInaccessible;
				}
				else
				{
					object[] customAttributes = constructor.GetCustomAttributes(typeof(ObsoleteAttribute), false);
					if (customAttributes != null && customAttributes.Length != 0)
					{
						ObsoleteAttribute obsoleteAttribute = (ObsoleteAttribute)customAttributes[0];
						if (obsoleteAttribute.IsError)
						{
							typeFlags |= TypeFlags.CtorInaccessible;
						}
					}
				}
				return typeFlags;
			}
			return TypeFlags.None;
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x000730C0 File Offset: 0x000712C0
		private static Type GetEnumeratorElementType(Type type, ref TypeFlags flags)
		{
			if (!typeof(IEnumerable).IsAssignableFrom(type))
			{
				return null;
			}
			MethodInfo methodInfo = type.GetMethod("GetEnumerator", new Type[0]);
			if (methodInfo == null || !typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
			{
				methodInfo = null;
				foreach (MemberInfo memberInfo in type.GetMember("System.Collections.Generic.IEnumerable<*", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
				{
					methodInfo = (memberInfo as MethodInfo);
					if (methodInfo != null && typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
					{
						flags |= TypeFlags.GenericInterface;
						break;
					}
					methodInfo = null;
				}
				if (methodInfo == null)
				{
					flags |= TypeFlags.UsePrivateImplementation;
					methodInfo = type.GetMethod("System.Collections.IEnumerable.GetEnumerator", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
				}
			}
			if (methodInfo == null || !typeof(IEnumerator).IsAssignableFrom(methodInfo.ReturnType))
			{
				return null;
			}
			XmlAttributes xmlAttributes = new XmlAttributes(methodInfo);
			if (xmlAttributes.XmlIgnore)
			{
				return null;
			}
			PropertyInfo property = methodInfo.ReturnType.GetProperty("Current");
			Type type2 = (property == null) ? typeof(object) : property.PropertyType;
			MethodInfo method = type.GetMethod("Add", new Type[]
			{
				type2
			});
			if (method == null && type2 != typeof(object))
			{
				type2 = typeof(object);
				method = type.GetMethod("Add", new Type[]
				{
					type2
				});
			}
			if (method == null)
			{
				throw new InvalidOperationException(Res.GetString("XmlNoAddMethod", new object[]
				{
					type.FullName,
					type2,
					"IEnumerable"
				}));
			}
			return type2;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00073290 File Offset: 0x00071490
		internal static PropertyInfo GetDefaultIndexer(Type type, string memberInfo)
		{
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				if (memberInfo == null)
				{
					throw new NotSupportedException(Res.GetString("XmlUnsupportedIDictionary", new object[]
					{
						type.FullName
					}));
				}
				throw new NotSupportedException(Res.GetString("XmlUnsupportedIDictionaryDetails", new object[]
				{
					memberInfo,
					type.FullName
				}));
			}
			else
			{
				MemberInfo[] defaultMembers = type.GetDefaultMembers();
				PropertyInfo propertyInfo = null;
				if (defaultMembers != null && defaultMembers.Length != 0)
				{
					Type type2 = type;
					while (type2 != null)
					{
						for (int i = 0; i < defaultMembers.Length; i++)
						{
							if (defaultMembers[i] is PropertyInfo)
							{
								PropertyInfo propertyInfo2 = (PropertyInfo)defaultMembers[i];
								if (!(propertyInfo2.DeclaringType != type2) && propertyInfo2.CanRead)
								{
									MethodInfo getMethod = propertyInfo2.GetGetMethod();
									ParameterInfo[] parameters = getMethod.GetParameters();
									if (parameters.Length == 1 && parameters[0].ParameterType == typeof(int))
									{
										propertyInfo = propertyInfo2;
										break;
									}
								}
							}
						}
						if (propertyInfo != null)
						{
							break;
						}
						type2 = type2.BaseType;
					}
				}
				if (propertyInfo == null)
				{
					throw new InvalidOperationException(Res.GetString("XmlNoDefaultAccessors", new object[]
					{
						type.FullName
					}));
				}
				MethodInfo method = type.GetMethod("Add", new Type[]
				{
					propertyInfo.PropertyType
				});
				if (method == null)
				{
					throw new InvalidOperationException(Res.GetString("XmlNoAddMethod", new object[]
					{
						type.FullName,
						propertyInfo.PropertyType,
						"ICollection"
					}));
				}
				return propertyInfo;
			}
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x00073422 File Offset: 0x00071622
		private static Type GetCollectionElementType(Type type, string memberInfo)
		{
			return TypeScope.GetDefaultIndexer(type, memberInfo).PropertyType;
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x00073430 File Offset: 0x00071630
		internal static XmlQualifiedName ParseWsdlArrayType(string type, out string dims, XmlSchemaObject parent)
		{
			int num = type.LastIndexOf(':');
			string text;
			if (num <= 0)
			{
				text = "";
			}
			else
			{
				text = type.Substring(0, num);
			}
			int num2 = type.IndexOf('[', num + 1);
			if (num2 <= num)
			{
				throw new InvalidOperationException(Res.GetString("XmlInvalidArrayTypeSyntax", new object[]
				{
					type
				}));
			}
			string name = type.Substring(num + 1, num2 - num - 1);
			dims = type.Substring(num2);
			while (parent != null)
			{
				if (parent.Namespaces != null)
				{
					string text2 = (string)parent.Namespaces.Namespaces[text];
					if (text2 != null)
					{
						text = text2;
						break;
					}
				}
				parent = parent.Parent;
			}
			return new XmlQualifiedName(name, text);
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x000734DA File Offset: 0x000716DA
		internal ICollection Types
		{
			get
			{
				return this.typeDescs.Keys;
			}
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x000734E7 File Offset: 0x000716E7
		internal void AddTypeMapping(TypeMapping typeMapping)
		{
			this.typeMappings.Add(typeMapping);
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x000734F6 File Offset: 0x000716F6
		internal ICollection TypeMappings
		{
			get
			{
				return this.typeMappings;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x000734FE File Offset: 0x000716FE
		internal static Hashtable PrimtiveTypes
		{
			get
			{
				return TypeScope.primitiveTypes;
			}
		}

		// Token: 0x04000BA0 RID: 2976
		private Hashtable typeDescs = new Hashtable();

		// Token: 0x04000BA1 RID: 2977
		private Hashtable arrayTypeDescs = new Hashtable();

		// Token: 0x04000BA2 RID: 2978
		private ArrayList typeMappings = new ArrayList();

		// Token: 0x04000BA3 RID: 2979
		private static Hashtable primitiveTypes = new Hashtable();

		// Token: 0x04000BA4 RID: 2980
		private static Hashtable primitiveDataTypes = new Hashtable();

		// Token: 0x04000BA5 RID: 2981
		private static NameTable primitiveNames = new NameTable();

		// Token: 0x04000BA6 RID: 2982
		private static string[] unsupportedTypes = new string[]
		{
			"anyURI",
			"duration",
			"ENTITY",
			"ENTITIES",
			"gDay",
			"gMonth",
			"gMonthDay",
			"gYear",
			"gYearMonth",
			"ID",
			"IDREF",
			"IDREFS",
			"integer",
			"language",
			"negativeInteger",
			"nonNegativeInteger",
			"nonPositiveInteger",
			"NOTATION",
			"positiveInteger",
			"token"
		};
	}
}

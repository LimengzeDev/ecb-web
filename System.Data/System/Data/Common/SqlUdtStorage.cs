using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000323 RID: 803
	internal sealed class SqlUdtStorage : DataStorage
	{
		// Token: 0x06003295 RID: 12949 RVA: 0x0013B624 File Offset: 0x0013AA24
		public SqlUdtStorage(DataColumn column, Type type) : this(column, type, SqlUdtStorage.GetStaticNullForUdtType(type))
		{
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x0013B640 File Offset: 0x0013AA40
		private SqlUdtStorage(DataColumn column, Type type, object nullValue) : base(column, type, nullValue, nullValue, typeof(ICloneable).IsAssignableFrom(type), DataStorage.GetStorageType(type))
		{
			this.implementsIXmlSerializable = typeof(IXmlSerializable).IsAssignableFrom(type);
			this.implementsIComparable = typeof(IComparable).IsAssignableFrom(type);
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x0013B69C File Offset: 0x0013AA9C
		internal static object GetStaticNullForUdtType(Type type)
		{
			object value;
			if (!SqlUdtStorage.TypeToNull.TryGetValue(type, out value))
			{
				PropertyInfo property = type.GetProperty("Null", BindingFlags.Static | BindingFlags.Public);
				if (property != null)
				{
					value = property.GetValue(null, null);
				}
				else
				{
					FieldInfo field = type.GetField("Null", BindingFlags.Static | BindingFlags.Public);
					if (!(field != null))
					{
						throw ExceptionBuilder.INullableUDTwithoutStaticNull(type.AssemblyQualifiedName);
					}
					value = field.GetValue(null);
				}
				Dictionary<Type, object> typeToNull = SqlUdtStorage.TypeToNull;
				lock (typeToNull)
				{
					SqlUdtStorage.TypeToNull[type] = value;
				}
			}
			return value;
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x0013B754 File Offset: 0x0013AB54
		public override bool IsNull(int record)
		{
			return ((INullable)this.values[record]).IsNull;
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x0013B774 File Offset: 0x0013AB74
		public override object Aggregate(int[] records, AggregateType kind)
		{
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x0013B790 File Offset: 0x0013AB90
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.CompareValueTo(recordNo1, this.values[recordNo2]);
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x0013B7AC File Offset: 0x0013ABAC
		public override int CompareValueTo(int recordNo1, object value)
		{
			if (DBNull.Value == value)
			{
				value = this.NullValue;
			}
			if (this.implementsIComparable)
			{
				IComparable comparable = (IComparable)this.values[recordNo1];
				return comparable.CompareTo(value);
			}
			if (this.NullValue != value)
			{
				throw ExceptionBuilder.IComparableNotImplemented(this.DataType.AssemblyQualifiedName);
			}
			INullable nullable = (INullable)this.values[recordNo1];
			if (!nullable.IsNull)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x0013B81C File Offset: 0x0013AC1C
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x0013B844 File Offset: 0x0013AC44
		public override object Get(int recordNo)
		{
			return this.values[recordNo];
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x0013B85C File Offset: 0x0013AC5C
		public override void Set(int recordNo, object value)
		{
			if (DBNull.Value == value)
			{
				this.values[recordNo] = this.NullValue;
				base.SetNullBit(recordNo, true);
				return;
			}
			if (value == null)
			{
				if (this.IsValueType)
				{
					throw ExceptionBuilder.StorageSetFailed();
				}
				this.values[recordNo] = this.NullValue;
				base.SetNullBit(recordNo, true);
				return;
			}
			else
			{
				if (!this.DataType.IsInstanceOfType(value))
				{
					throw ExceptionBuilder.StorageSetFailed();
				}
				this.values[recordNo] = value;
				base.SetNullBit(recordNo, false);
				return;
			}
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x0013B8D8 File Offset: 0x0013ACD8
		public override void SetCapacity(int capacity)
		{
			object[] destinationArray = new object[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
			base.SetCapacity(capacity);
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x0013B920 File Offset: 0x0013AD20
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override object ConvertXmlToObject(string s)
		{
			if (this.implementsIXmlSerializable)
			{
				object obj = Activator.CreateInstance(this.DataType, true);
				string s2 = "<col>" + s + "</col>";
				StringReader input = new StringReader(s2);
				using (XmlTextReader xmlTextReader = new XmlTextReader(input))
				{
					((IXmlSerializable)obj).ReadXml(xmlTextReader);
				}
				return obj;
			}
			StringReader textReader = new StringReader(s);
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType);
			return xmlSerializer.Deserialize(textReader);
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x0013B9B8 File Offset: 0x0013ADB8
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			if (xmlAttrib == null)
			{
				string text = xmlReader.GetAttribute("InstanceType", "urn:schemas-microsoft-com:xml-msdata");
				if (text == null)
				{
					string attribute = xmlReader.GetAttribute("InstanceType", "http://www.w3.org/2001/XMLSchema-instance");
					if (attribute != null)
					{
						text = XSDSchema.XsdtoClr(attribute).FullName;
					}
				}
				Type type = (text == null) ? this.DataType : Type.GetType(text);
				object obj = Activator.CreateInstance(type, true);
				((IXmlSerializable)obj).ReadXml(xmlReader);
				return obj;
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType, xmlAttrib);
			return xmlSerializer.Deserialize(xmlReader);
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x0013BA3C File Offset: 0x0013AE3C
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			if (this.implementsIXmlSerializable)
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					((IXmlSerializable)value).WriteXml(xmlTextWriter);
					goto IL_47;
				}
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(value.GetType());
			xmlSerializer.Serialize(stringWriter, value);
			IL_47:
			return stringWriter.ToString();
		}

		// Token: 0x060032A3 RID: 12963 RVA: 0x0013BAB4 File Offset: 0x0013AEB4
		public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
			if (xmlAttrib == null)
			{
				((IXmlSerializable)value).WriteXml(xmlWriter);
				return;
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType, xmlAttrib);
			xmlSerializer.Serialize(xmlWriter, value);
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x0013BAE8 File Offset: 0x0013AEE8
		protected override object GetEmptyStorage(int recordCount)
		{
			return new object[recordCount];
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x0013BAFC File Offset: 0x0013AEFC
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			object[] array = (object[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x0013BB2C File Offset: 0x0013AF2C
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (object[])store;
		}

		// Token: 0x04001DB6 RID: 7606
		private object[] values;

		// Token: 0x04001DB7 RID: 7607
		private readonly bool implementsIXmlSerializable;

		// Token: 0x04001DB8 RID: 7608
		private readonly bool implementsIComparable;

		// Token: 0x04001DB9 RID: 7609
		private static readonly Dictionary<Type, object> TypeToNull = new Dictionary<Type, object>();
	}
}

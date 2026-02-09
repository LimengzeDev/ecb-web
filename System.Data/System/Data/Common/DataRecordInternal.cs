using System;
using System.ComponentModel;
using System.Data.ProviderBase;

namespace System.Data.Common
{
	// Token: 0x0200032E RID: 814
	internal sealed class DataRecordInternal : DbDataRecord, ICustomTypeDescriptor
	{
		// Token: 0x06003336 RID: 13110 RVA: 0x0013DA94 File Offset: 0x0013CE94
		internal DataRecordInternal(SchemaInfo[] schemaInfo, object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup)
		{
			this._schemaInfo = schemaInfo;
			this._values = values;
			this._propertyDescriptors = descriptors;
			this._fieldNameLookup = fieldNameLookup;
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x0013DAC4 File Offset: 0x0013CEC4
		internal DataRecordInternal(object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup)
		{
			this._values = values;
			this._propertyDescriptors = descriptors;
			this._fieldNameLookup = fieldNameLookup;
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x0013DAEC File Offset: 0x0013CEEC
		internal void SetSchemaInfo(SchemaInfo[] schemaInfo)
		{
			this._schemaInfo = schemaInfo;
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x0013DB00 File Offset: 0x0013CF00
		public override int FieldCount
		{
			get
			{
				return this._schemaInfo.Length;
			}
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x0013DB18 File Offset: 0x0013CF18
		public override int GetValues(object[] values)
		{
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			int num = (values.Length < this._schemaInfo.Length) ? values.Length : this._schemaInfo.Length;
			for (int i = 0; i < num; i++)
			{
				values[i] = this._values[i];
			}
			return num;
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0013DB68 File Offset: 0x0013CF68
		public override string GetName(int i)
		{
			return this._schemaInfo[i].name;
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x0013DB88 File Offset: 0x0013CF88
		public override object GetValue(int i)
		{
			return this._values[i];
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x0013DBA0 File Offset: 0x0013CFA0
		public override string GetDataTypeName(int i)
		{
			return this._schemaInfo[i].typeName;
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x0013DBC0 File Offset: 0x0013CFC0
		public override Type GetFieldType(int i)
		{
			return this._schemaInfo[i].type;
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x0013DBE0 File Offset: 0x0013CFE0
		public override int GetOrdinal(string name)
		{
			return this._fieldNameLookup.GetOrdinal(name);
		}

		// Token: 0x17000828 RID: 2088
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x17000829 RID: 2089
		public override object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x0013DC2C File Offset: 0x0013D02C
		public override bool GetBoolean(int i)
		{
			return (bool)this._values[i];
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x0013DC48 File Offset: 0x0013D048
		public override byte GetByte(int i)
		{
			return (byte)this._values[i];
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x0013DC64 File Offset: 0x0013D064
		public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			int num = 0;
			byte[] array = (byte[])this._values[i];
			num = array.Length;
			if (dataIndex > 2147483647L)
			{
				throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
			}
			int num2 = (int)dataIndex;
			if (buffer == null)
			{
				return (long)num;
			}
			try
			{
				if (num2 < num)
				{
					if (num2 + length > num)
					{
						num -= num2;
					}
					else
					{
						num = length;
					}
				}
				Array.Copy(array, num2, buffer, bufferIndex, num);
			}
			catch (Exception e)
			{
				if (ADP.IsCatchableExceptionType(e))
				{
					num = array.Length;
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || bufferIndex >= buffer.Length)
					{
						throw ADP.InvalidDestinationBufferIndex(length, bufferIndex, "bufferIndex");
					}
					if (dataIndex < 0L || dataIndex >= (long)num)
					{
						throw ADP.InvalidSourceBufferIndex(length, dataIndex, "dataIndex");
					}
					if (num + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
					}
				}
				throw;
			}
			return (long)num;
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x0013DD48 File Offset: 0x0013D148
		public override char GetChar(int i)
		{
			string text = (string)this._values[i];
			char[] array = text.ToCharArray();
			return array[0];
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0013DD70 File Offset: 0x0013D170
		public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			int num = 0;
			string text = (string)this._values[i];
			char[] array = text.ToCharArray();
			num = array.Length;
			if (dataIndex > 2147483647L)
			{
				throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
			}
			int num2 = (int)dataIndex;
			if (buffer == null)
			{
				return (long)num;
			}
			try
			{
				if (num2 < num)
				{
					if (num2 + length > num)
					{
						num -= num2;
					}
					else
					{
						num = length;
					}
				}
				Array.Copy(array, num2, buffer, bufferIndex, num);
			}
			catch (Exception e)
			{
				if (ADP.IsCatchableExceptionType(e))
				{
					num = array.Length;
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || bufferIndex >= buffer.Length)
					{
						throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
					}
					if (num2 < 0 || num2 >= num)
					{
						throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
					}
					if (num + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
					}
				}
				throw;
			}
			return (long)num;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x0013DE5C File Offset: 0x0013D25C
		public override Guid GetGuid(int i)
		{
			return (Guid)this._values[i];
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x0013DE78 File Offset: 0x0013D278
		public override short GetInt16(int i)
		{
			return (short)this._values[i];
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x0013DE94 File Offset: 0x0013D294
		public override int GetInt32(int i)
		{
			return (int)this._values[i];
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x0013DEB0 File Offset: 0x0013D2B0
		public override long GetInt64(int i)
		{
			return (long)this._values[i];
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0013DECC File Offset: 0x0013D2CC
		public override float GetFloat(int i)
		{
			return (float)this._values[i];
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x0013DEE8 File Offset: 0x0013D2E8
		public override double GetDouble(int i)
		{
			return (double)this._values[i];
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x0013DF04 File Offset: 0x0013D304
		public override string GetString(int i)
		{
			return (string)this._values[i];
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x0013DF20 File Offset: 0x0013D320
		public override decimal GetDecimal(int i)
		{
			return (decimal)this._values[i];
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x0013DF3C File Offset: 0x0013D33C
		public override DateTime GetDateTime(int i)
		{
			return (DateTime)this._values[i];
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x0013DF58 File Offset: 0x0013D358
		public override bool IsDBNull(int i)
		{
			object obj = this._values[i];
			return obj == null || Convert.IsDBNull(obj);
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x0013DF7C File Offset: 0x0013D37C
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x0013DF90 File Offset: 0x0013D390
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x0013DFA0 File Offset: 0x0013D3A0
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x0013DFB0 File Offset: 0x0013D3B0
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x0013DFC0 File Offset: 0x0013D3C0
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x0013DFD0 File Offset: 0x0013D3D0
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x0013DFE0 File Offset: 0x0013D3E0
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x0013DFF0 File Offset: 0x0013D3F0
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0013E004 File Offset: 0x0013D404
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x0013E018 File Offset: 0x0013D418
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x0013E02C File Offset: 0x0013D42C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			if (this._propertyDescriptors == null)
			{
				this._propertyDescriptors = new PropertyDescriptorCollection(null);
			}
			return this._propertyDescriptors;
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x0013E054 File Offset: 0x0013D454
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04001DFA RID: 7674
		private SchemaInfo[] _schemaInfo;

		// Token: 0x04001DFB RID: 7675
		private object[] _values;

		// Token: 0x04001DFC RID: 7676
		private PropertyDescriptorCollection _propertyDescriptors;

		// Token: 0x04001DFD RID: 7677
		private FieldNameLookup _fieldNameLookup;
	}
}

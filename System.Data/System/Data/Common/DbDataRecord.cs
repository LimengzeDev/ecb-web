using System;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x020002F0 RID: 752
	public abstract class DbDataRecord : ICustomTypeDescriptor, IDataRecord
	{
		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06003003 RID: 12291
		public abstract int FieldCount { get; }

		// Token: 0x170007CB RID: 1995
		public abstract object this[int i]
		{
			get;
		}

		// Token: 0x170007CC RID: 1996
		public abstract object this[string name]
		{
			get;
		}

		// Token: 0x06003006 RID: 12294
		public abstract bool GetBoolean(int i);

		// Token: 0x06003007 RID: 12295
		public abstract byte GetByte(int i);

		// Token: 0x06003008 RID: 12296
		public abstract long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length);

		// Token: 0x06003009 RID: 12297
		public abstract char GetChar(int i);

		// Token: 0x0600300A RID: 12298
		public abstract long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length);

		// Token: 0x0600300B RID: 12299 RVA: 0x0012F284 File Offset: 0x0012E684
		public IDataReader GetData(int i)
		{
			return this.GetDbDataReader(i);
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x0012F298 File Offset: 0x0012E698
		protected virtual DbDataReader GetDbDataReader(int i)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x0600300D RID: 12301
		public abstract string GetDataTypeName(int i);

		// Token: 0x0600300E RID: 12302
		public abstract DateTime GetDateTime(int i);

		// Token: 0x0600300F RID: 12303
		public abstract decimal GetDecimal(int i);

		// Token: 0x06003010 RID: 12304
		public abstract double GetDouble(int i);

		// Token: 0x06003011 RID: 12305
		public abstract Type GetFieldType(int i);

		// Token: 0x06003012 RID: 12306
		public abstract float GetFloat(int i);

		// Token: 0x06003013 RID: 12307
		public abstract Guid GetGuid(int i);

		// Token: 0x06003014 RID: 12308
		public abstract short GetInt16(int i);

		// Token: 0x06003015 RID: 12309
		public abstract int GetInt32(int i);

		// Token: 0x06003016 RID: 12310
		public abstract long GetInt64(int i);

		// Token: 0x06003017 RID: 12311
		public abstract string GetName(int i);

		// Token: 0x06003018 RID: 12312
		public abstract int GetOrdinal(string name);

		// Token: 0x06003019 RID: 12313
		public abstract string GetString(int i);

		// Token: 0x0600301A RID: 12314
		public abstract object GetValue(int i);

		// Token: 0x0600301B RID: 12315
		public abstract int GetValues(object[] values);

		// Token: 0x0600301C RID: 12316
		public abstract bool IsDBNull(int i);

		// Token: 0x0600301D RID: 12317 RVA: 0x0012F2AC File Offset: 0x0012E6AC
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x0012F2C0 File Offset: 0x0012E6C0
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x0012F2D0 File Offset: 0x0012E6D0
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x0012F2E0 File Offset: 0x0012E6E0
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x0012F2F0 File Offset: 0x0012E6F0
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x0012F300 File Offset: 0x0012E700
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x0012F310 File Offset: 0x0012E710
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x0012F320 File Offset: 0x0012E720
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x0012F334 File Offset: 0x0012E734
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x0012F348 File Offset: 0x0012E748
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x0012F35C File Offset: 0x0012E75C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return new PropertyDescriptorCollection(null);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x0012F370 File Offset: 0x0012E770
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}

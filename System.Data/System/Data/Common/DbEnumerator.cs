using System;
using System.Collections;
using System.ComponentModel;
using System.Data.ProviderBase;

namespace System.Data.Common
{
	// Token: 0x020002F2 RID: 754
	public class DbEnumerator : IEnumerator
	{
		// Token: 0x0600302B RID: 12331 RVA: 0x0012F394 File Offset: 0x0012E794
		public DbEnumerator(IDataReader reader)
		{
			if (reader == null)
			{
				throw ADP.ArgumentNull("reader");
			}
			this._reader = reader;
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x0012F3BC File Offset: 0x0012E7BC
		public DbEnumerator(IDataReader reader, bool closeReader)
		{
			if (reader == null)
			{
				throw ADP.ArgumentNull("reader");
			}
			this._reader = reader;
			this.closeReader = closeReader;
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x0012F3EC File Offset: 0x0012E7EC
		public DbEnumerator(DbDataReader reader) : this(reader)
		{
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x0012F400 File Offset: 0x0012E800
		public DbEnumerator(DbDataReader reader, bool closeReader) : this(reader, closeReader)
		{
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x0012F418 File Offset: 0x0012E818
		public object Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x0012F42C File Offset: 0x0012E82C
		public bool MoveNext()
		{
			if (this._schemaInfo == null)
			{
				this.BuildSchemaInfo();
			}
			this._current = null;
			if (this._reader.Read())
			{
				object[] values = new object[this._schemaInfo.Length];
				this._reader.GetValues(values);
				this._current = new DataRecordInternal(this._schemaInfo, values, this._descriptors, this._fieldNameLookup);
				return true;
			}
			if (this.closeReader)
			{
				this._reader.Close();
			}
			return false;
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x0012F4AC File Offset: 0x0012E8AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x0012F4C0 File Offset: 0x0012E8C0
		private void BuildSchemaInfo()
		{
			int fieldCount = this._reader.FieldCount;
			string[] array = new string[fieldCount];
			for (int i = 0; i < fieldCount; i++)
			{
				array[i] = this._reader.GetName(i);
			}
			ADP.BuildSchemaTableInfoTableNames(array);
			SchemaInfo[] array2 = new SchemaInfo[fieldCount];
			PropertyDescriptor[] array3 = new PropertyDescriptor[this._reader.FieldCount];
			for (int j = 0; j < array2.Length; j++)
			{
				SchemaInfo schemaInfo = default(SchemaInfo);
				schemaInfo.name = this._reader.GetName(j);
				schemaInfo.type = this._reader.GetFieldType(j);
				schemaInfo.typeName = this._reader.GetDataTypeName(j);
				array3[j] = new DbEnumerator.DbColumnDescriptor(j, array[j], schemaInfo.type);
				array2[j] = schemaInfo;
			}
			this._schemaInfo = array2;
			this._fieldNameLookup = new FieldNameLookup(this._reader, -1);
			this._descriptors = new PropertyDescriptorCollection(array3);
		}

		// Token: 0x04001D25 RID: 7461
		internal IDataReader _reader;

		// Token: 0x04001D26 RID: 7462
		internal DbDataRecord _current;

		// Token: 0x04001D27 RID: 7463
		internal SchemaInfo[] _schemaInfo;

		// Token: 0x04001D28 RID: 7464
		internal PropertyDescriptorCollection _descriptors;

		// Token: 0x04001D29 RID: 7465
		private FieldNameLookup _fieldNameLookup;

		// Token: 0x04001D2A RID: 7466
		private bool closeReader;

		// Token: 0x02000442 RID: 1090
		private sealed class DbColumnDescriptor : PropertyDescriptor
		{
			// Token: 0x06003643 RID: 13891 RVA: 0x0014A9AC File Offset: 0x00149DAC
			internal DbColumnDescriptor(int ordinal, string name, Type type) : base(name, null)
			{
				this._ordinal = ordinal;
				this._type = type;
			}

			// Token: 0x17000879 RID: 2169
			// (get) Token: 0x06003644 RID: 13892 RVA: 0x0014A9D0 File Offset: 0x00149DD0
			public override Type ComponentType
			{
				get
				{
					return typeof(IDataRecord);
				}
			}

			// Token: 0x1700087A RID: 2170
			// (get) Token: 0x06003645 RID: 13893 RVA: 0x0014A9E8 File Offset: 0x00149DE8
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700087B RID: 2171
			// (get) Token: 0x06003646 RID: 13894 RVA: 0x0014A9F8 File Offset: 0x00149DF8
			public override Type PropertyType
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x06003647 RID: 13895 RVA: 0x0014AA0C File Offset: 0x00149E0C
			public override bool CanResetValue(object component)
			{
				return false;
			}

			// Token: 0x06003648 RID: 13896 RVA: 0x0014AA1C File Offset: 0x00149E1C
			public override object GetValue(object component)
			{
				return ((IDataRecord)component)[this._ordinal];
			}

			// Token: 0x06003649 RID: 13897 RVA: 0x0014AA3C File Offset: 0x00149E3C
			public override void ResetValue(object component)
			{
				throw ADP.NotSupported();
			}

			// Token: 0x0600364A RID: 13898 RVA: 0x0014AA50 File Offset: 0x00149E50
			public override void SetValue(object component, object value)
			{
				throw ADP.NotSupported();
			}

			// Token: 0x0600364B RID: 13899 RVA: 0x0014AA64 File Offset: 0x00149E64
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x04002350 RID: 9040
			private int _ordinal;

			// Token: 0x04002351 RID: 9041
			private Type _type;
		}
	}
}

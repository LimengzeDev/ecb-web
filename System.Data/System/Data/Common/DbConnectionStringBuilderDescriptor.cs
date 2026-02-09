using System;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x020002E8 RID: 744
	internal class DbConnectionStringBuilderDescriptor : PropertyDescriptor
	{
		// Token: 0x06002F2C RID: 12076 RVA: 0x0012B820 File Offset: 0x0012AC20
		internal DbConnectionStringBuilderDescriptor(string propertyName, Type componentType, Type propertyType, bool isReadOnly, Attribute[] attributes) : base(propertyName, attributes)
		{
			this._componentType = componentType;
			this._propertyType = propertyType;
			this._isReadOnly = isReadOnly;
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002F2D RID: 12077 RVA: 0x0012B84C File Offset: 0x0012AC4C
		// (set) Token: 0x06002F2E RID: 12078 RVA: 0x0012B860 File Offset: 0x0012AC60
		internal bool RefreshOnChange
		{
			get
			{
				return this._refreshOnChange;
			}
			set
			{
				this._refreshOnChange = value;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002F2F RID: 12079 RVA: 0x0012B874 File Offset: 0x0012AC74
		public override Type ComponentType
		{
			get
			{
				return this._componentType;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x0012B888 File Offset: 0x0012AC88
		public override bool IsReadOnly
		{
			get
			{
				return this._isReadOnly;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002F31 RID: 12081 RVA: 0x0012B89C File Offset: 0x0012AC9C
		public override Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0012B8B0 File Offset: 0x0012ACB0
		public override bool CanResetValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			return dbConnectionStringBuilder != null && dbConnectionStringBuilder.ShouldSerialize(this.DisplayName);
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x0012B8D8 File Offset: 0x0012ACD8
		public override object GetValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			object result;
			if (dbConnectionStringBuilder != null && dbConnectionStringBuilder.TryGetValue(this.DisplayName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x0012B904 File Offset: 0x0012AD04
		public override void ResetValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			if (dbConnectionStringBuilder != null)
			{
				dbConnectionStringBuilder.Remove(this.DisplayName);
				if (this.RefreshOnChange)
				{
					dbConnectionStringBuilder.ClearPropertyDescriptors();
				}
			}
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x0012B938 File Offset: 0x0012AD38
		public override void SetValue(object component, object value)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			if (dbConnectionStringBuilder != null)
			{
				if (typeof(string) == this.PropertyType && string.Empty.Equals(value))
				{
					value = null;
				}
				dbConnectionStringBuilder[this.DisplayName] = value;
				if (this.RefreshOnChange)
				{
					dbConnectionStringBuilder.ClearPropertyDescriptors();
				}
			}
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x0012B994 File Offset: 0x0012AD94
		public override bool ShouldSerializeValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			return dbConnectionStringBuilder != null && dbConnectionStringBuilder.ShouldSerialize(this.DisplayName);
		}

		// Token: 0x04001CD7 RID: 7383
		private Type _componentType;

		// Token: 0x04001CD8 RID: 7384
		private Type _propertyType;

		// Token: 0x04001CD9 RID: 7385
		private bool _isReadOnly;

		// Token: 0x04001CDA RID: 7386
		private bool _refreshOnChange;
	}
}

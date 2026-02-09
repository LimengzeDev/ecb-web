using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200049B RID: 1179
	[DefaultProperty("DefaultValue")]
	public class Parameter : ICloneable, IStateManager
	{
		// Token: 0x06003AA1 RID: 15009 RVA: 0x000031C1 File Offset: 0x000013C1
		public Parameter()
		{
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x000BE3F4 File Offset: 0x000BC5F4
		public Parameter(string name)
		{
			this.Name = name;
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x000BE403 File Offset: 0x000BC603
		public Parameter(string name, DbType dbType)
		{
			this.Name = name;
			this.DbType = dbType;
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x000BE419 File Offset: 0x000BC619
		public Parameter(string name, DbType dbType, string defaultValue)
		{
			this.Name = name;
			this.DbType = dbType;
			this.DefaultValue = defaultValue;
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x000BE436 File Offset: 0x000BC636
		public Parameter(string name, TypeCode type)
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x06003AA6 RID: 15014 RVA: 0x000BE44C File Offset: 0x000BC64C
		public Parameter(string name, TypeCode type, string defaultValue)
		{
			this.Name = name;
			this.Type = type;
			this.DefaultValue = defaultValue;
		}

		// Token: 0x06003AA7 RID: 15015 RVA: 0x000BE46C File Offset: 0x000BC66C
		protected Parameter(Parameter original)
		{
			this.DefaultValue = original.DefaultValue;
			this.Direction = original.Direction;
			this.Name = original.Name;
			this.ConvertEmptyStringToNull = original.ConvertEmptyStringToNull;
			this.Size = original.Size;
			this.Type = original.Type;
			this.DbType = original.DbType;
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06003AA8 RID: 15016 RVA: 0x000BE4D3 File Offset: 0x000BC6D3
		protected bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06003AA9 RID: 15017 RVA: 0x000BE4DC File Offset: 0x000BC6DC
		// (set) Token: 0x06003AAA RID: 15018 RVA: 0x000BE506 File Offset: 0x000BC706
		[DefaultValue(DbType.Object)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_DbType")]
		public DbType DbType
		{
			get
			{
				object obj = this.ViewState["DbType"];
				if (obj == null)
				{
					return DbType.Object;
				}
				return (DbType)obj;
			}
			set
			{
				if (value < DbType.AnsiString || value > DbType.DateTimeOffset)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.DbType != value)
				{
					this.ViewState["DbType"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x000BE544 File Offset: 0x000BC744
		// (set) Token: 0x06003AAC RID: 15020 RVA: 0x000BE568 File Offset: 0x000BC768
		[DefaultValue(null)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_DefaultValue")]
		public string DefaultValue
		{
			get
			{
				object obj = this.ViewState["DefaultValue"];
				return obj as string;
			}
			set
			{
				if (this.DefaultValue != value)
				{
					this.ViewState["DefaultValue"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06003AAD RID: 15021 RVA: 0x000BE590 File Offset: 0x000BC790
		// (set) Token: 0x06003AAE RID: 15022 RVA: 0x000BE5B9 File Offset: 0x000BC7B9
		[DefaultValue(ParameterDirection.Input)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Direction")]
		public ParameterDirection Direction
		{
			get
			{
				object obj = this.ViewState["Direction"];
				if (obj == null)
				{
					return ParameterDirection.Input;
				}
				return (ParameterDirection)obj;
			}
			set
			{
				if (this.Direction != value)
				{
					this.ViewState["Direction"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06003AAF RID: 15023 RVA: 0x000BE5E0 File Offset: 0x000BC7E0
		// (set) Token: 0x06003AB0 RID: 15024 RVA: 0x000BE60D File Offset: 0x000BC80D
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Name")]
		public string Name
		{
			get
			{
				object obj = this.ViewState["Name"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.Name != value)
				{
					this.ViewState["Name"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06003AB1 RID: 15025 RVA: 0x000BE634 File Offset: 0x000BC834
		[Browsable(false)]
		internal object ParameterValue
		{
			get
			{
				return this.GetValue(this.ViewState["ParameterValue"], false);
			}
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x000BE650 File Offset: 0x000BC850
		public DbType GetDatabaseType()
		{
			DbType dbType = this.DbType;
			if (dbType == DbType.Object)
			{
				return Parameter.ConvertTypeCodeToDbType(this.Type);
			}
			if (this.Type != TypeCode.Empty)
			{
				throw new InvalidOperationException(SR.GetString("Parameter_TypeNotSupported", new object[]
				{
					this.Name
				}));
			}
			return dbType;
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x000BE6A0 File Offset: 0x000BC8A0
		internal object GetValue(object value, bool ignoreNullableTypeChanges)
		{
			DbType dbType = this.DbType;
			if (dbType == DbType.Object)
			{
				return Parameter.GetValue(value, this.DefaultValue, this.Type, this.ConvertEmptyStringToNull, ignoreNullableTypeChanges);
			}
			if (this.Type != TypeCode.Empty)
			{
				throw new InvalidOperationException(SR.GetString("Parameter_TypeNotSupported", new object[]
				{
					this.Name
				}));
			}
			return Parameter.GetValue(value, this.DefaultValue, dbType, this.ConvertEmptyStringToNull, ignoreNullableTypeChanges);
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x000BE710 File Offset: 0x000BC910
		internal static object GetValue(object value, string defaultValue, DbType dbType, bool convertEmptyStringToNull, bool ignoreNullableTypeChanges)
		{
			if (dbType != DbType.DateTimeOffset && dbType != DbType.Time && dbType != DbType.Guid)
			{
				TypeCode type = Parameter.ConvertDbTypeToTypeCode(dbType);
				return Parameter.GetValue(value, defaultValue, type, convertEmptyStringToNull, ignoreNullableTypeChanges);
			}
			value = Parameter.HandleNullValue(value, defaultValue, convertEmptyStringToNull);
			if (value == null)
			{
				return null;
			}
			if (ignoreNullableTypeChanges && Parameter.IsNullableType(value.GetType()))
			{
				return value;
			}
			if (dbType == DbType.DateTimeOffset)
			{
				if (value is DateTimeOffset)
				{
					return value;
				}
				return DateTimeOffset.Parse(value.ToString(), CultureInfo.CurrentCulture);
			}
			else if (dbType == DbType.Time)
			{
				if (value is TimeSpan)
				{
					return value;
				}
				return TimeSpan.Parse(value.ToString(), CultureInfo.CurrentCulture);
			}
			else
			{
				if (dbType != DbType.Guid)
				{
					return null;
				}
				if (value is Guid)
				{
					return value;
				}
				return new Guid(value.ToString());
			}
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x000BE7CC File Offset: 0x000BC9CC
		internal static object GetValue(object value, string defaultValue, TypeCode type, bool convertEmptyStringToNull, bool ignoreNullableTypeChanges)
		{
			if (type == TypeCode.DBNull)
			{
				return DBNull.Value;
			}
			value = Parameter.HandleNullValue(value, defaultValue, convertEmptyStringToNull);
			if (value == null)
			{
				return null;
			}
			if (type == TypeCode.Object || type == TypeCode.Empty)
			{
				return value;
			}
			if (ignoreNullableTypeChanges && Parameter.IsNullableType(value.GetType()))
			{
				return value;
			}
			return value = Convert.ChangeType(value, type, CultureInfo.CurrentCulture);
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x000BE820 File Offset: 0x000BCA20
		private static object HandleNullValue(object value, string defaultValue, bool convertEmptyStringToNull)
		{
			if (convertEmptyStringToNull)
			{
				string text = value as string;
				if (text != null && text.Length == 0)
				{
					value = null;
				}
			}
			if (value == null)
			{
				if (convertEmptyStringToNull && string.IsNullOrEmpty(defaultValue))
				{
					defaultValue = null;
				}
				if (defaultValue == null)
				{
					return null;
				}
				value = defaultValue;
			}
			return value;
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x000BE85F File Offset: 0x000BCA5F
		private static bool IsNullableType(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06003AB8 RID: 15032 RVA: 0x000BE880 File Offset: 0x000BCA80
		// (set) Token: 0x06003AB9 RID: 15033 RVA: 0x000BE8A9 File Offset: 0x000BCAA9
		[DefaultValue(0)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Size")]
		public int Size
		{
			get
			{
				object obj = this.ViewState["Size"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				if (this.Size != value)
				{
					this.ViewState["Size"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06003ABA RID: 15034 RVA: 0x000BE8D0 File Offset: 0x000BCAD0
		// (set) Token: 0x06003ABB RID: 15035 RVA: 0x000BE8F9 File Offset: 0x000BCAF9
		[DefaultValue(TypeCode.Empty)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Type")]
		public TypeCode Type
		{
			get
			{
				object obj = this.ViewState["Type"];
				if (obj == null)
				{
					return TypeCode.Empty;
				}
				return (TypeCode)obj;
			}
			set
			{
				if (value < TypeCode.Empty || value > TypeCode.String)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.Type != value)
				{
					this.ViewState["Type"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06003ABC RID: 15036 RVA: 0x000BE934 File Offset: 0x000BCB34
		// (set) Token: 0x06003ABD RID: 15037 RVA: 0x000BE95D File Offset: 0x000BCB5D
		[DefaultValue(true)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_ConvertEmptyStringToNull")]
		public bool ConvertEmptyStringToNull
		{
			get
			{
				object obj = this.ViewState["ConvertEmptyStringToNull"];
				return obj == null || (bool)obj;
			}
			set
			{
				if (this.ConvertEmptyStringToNull != value)
				{
					this.ViewState["ConvertEmptyStringToNull"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06003ABE RID: 15038 RVA: 0x000BE984 File Offset: 0x000BCB84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						this._viewState.TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x000BE9B2 File Offset: 0x000BCBB2
		protected virtual Parameter Clone()
		{
			return new Parameter(this);
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x000BE9BC File Offset: 0x000BCBBC
		public static TypeCode ConvertDbTypeToTypeCode(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
			case DbType.String:
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				return TypeCode.String;
			case DbType.Byte:
				return TypeCode.Byte;
			case DbType.Boolean:
				return TypeCode.Boolean;
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.VarNumeric:
				return TypeCode.Decimal;
			case DbType.Date:
			case DbType.DateTime:
			case DbType.Time:
			case DbType.DateTime2:
				return TypeCode.DateTime;
			case DbType.Double:
				return TypeCode.Double;
			case DbType.Int16:
				return TypeCode.Int16;
			case DbType.Int32:
				return TypeCode.Int32;
			case DbType.Int64:
				return TypeCode.Int64;
			case DbType.SByte:
				return TypeCode.SByte;
			case DbType.Single:
				return TypeCode.Single;
			case DbType.UInt16:
				return TypeCode.UInt16;
			case DbType.UInt32:
				return TypeCode.UInt32;
			case DbType.UInt64:
				return TypeCode.UInt64;
			}
			return TypeCode.Object;
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x000BEA68 File Offset: 0x000BCC68
		public static DbType ConvertTypeCodeToDbType(TypeCode typeCode)
		{
			switch (typeCode)
			{
			case TypeCode.Boolean:
				return DbType.Boolean;
			case TypeCode.Char:
				return DbType.StringFixedLength;
			case TypeCode.SByte:
				return DbType.SByte;
			case TypeCode.Byte:
				return DbType.Byte;
			case TypeCode.Int16:
				return DbType.Int16;
			case TypeCode.UInt16:
				return DbType.UInt16;
			case TypeCode.Int32:
				return DbType.Int32;
			case TypeCode.UInt32:
				return DbType.UInt32;
			case TypeCode.Int64:
				return DbType.Int64;
			case TypeCode.UInt64:
				return DbType.UInt64;
			case TypeCode.Single:
				return DbType.Single;
			case TypeCode.Double:
				return DbType.Double;
			case TypeCode.Decimal:
				return DbType.Decimal;
			case TypeCode.DateTime:
				return DbType.DateTime;
			case TypeCode.String:
				return DbType.String;
			}
			return DbType.Object;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected internal virtual object Evaluate(HttpContext context, Control control)
		{
			return null;
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x000BEAF3 File Offset: 0x000BCCF3
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
			}
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x000BEB04 File Offset: 0x000BCD04
		protected void OnParameterChanged()
		{
			if (this._owner != null)
			{
				this._owner.CallOnParametersChanged();
			}
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x000BEB19 File Offset: 0x000BCD19
		protected virtual object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return this._viewState.SaveViewState();
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000BEB30 File Offset: 0x000BCD30
		protected internal virtual void SetDirty()
		{
			this.ViewState.SetDirty(true);
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x000BEB3E File Offset: 0x000BCD3E
		internal void SetOwner(ParameterCollection owner)
		{
			this._owner = owner;
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x000BEB47 File Offset: 0x000BCD47
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x000BEB4F File Offset: 0x000BCD4F
		protected virtual void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x000BEB6C File Offset: 0x000BCD6C
		internal void UpdateValue(HttpContext context, Control control)
		{
			object obj = this.ViewState["ParameterValue"];
			object obj2 = this.Evaluate(context, control);
			this.ViewState["ParameterValue"] = obj2;
			if ((obj2 == null && obj != null) || (obj2 != null && !obj2.Equals(obj)))
			{
				this.OnParameterChanged();
			}
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x000BEBBC File Offset: 0x000BCDBC
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06003ACC RID: 15052 RVA: 0x000BEBC4 File Offset: 0x000BCDC4
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x000BEBCC File Offset: 0x000BCDCC
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x000BEBD5 File Offset: 0x000BCDD5
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x000BEBDD File Offset: 0x000BCDDD
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400230A RID: 8970
		private ParameterCollection _owner;

		// Token: 0x0400230B RID: 8971
		private bool _tracking;

		// Token: 0x0400230C RID: 8972
		private StateBag _viewState;
	}
}

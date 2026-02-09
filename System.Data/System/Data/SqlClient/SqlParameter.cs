using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x020001EE RID: 494
	[TypeConverter(typeof(SqlParameter.SqlParameterConverter))]
	public sealed class SqlParameter : DbParameter, IDbDataParameter, IDataParameter, ICloneable
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001E66 RID: 7782 RVA: 0x000D6120 File Offset: 0x000D5520
		// (set) Token: 0x06001E67 RID: 7783 RVA: 0x000D6134 File Offset: 0x000D5534
		internal SqlCipherMetadata CipherMetadata
		{
			get
			{
				return this._columnEncryptionCipherMetadata;
			}
			set
			{
				this._columnEncryptionCipherMetadata = value;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x000D6148 File Offset: 0x000D5548
		// (set) Token: 0x06001E69 RID: 7785 RVA: 0x000D615C File Offset: 0x000D555C
		internal bool HasReceivedMetadata { get; set; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x000D6170 File Offset: 0x000D5570
		internal byte NormalizationRuleVersion
		{
			get
			{
				if (this._columnEncryptionCipherMetadata != null)
				{
					return this._columnEncryptionCipherMetadata.NormalizationRuleVersion;
				}
				return 0;
			}
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x000D6194 File Offset: 0x000D5594
		public SqlParameter()
		{
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000D61B8 File Offset: 0x000D55B8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public SqlParameter(string parameterName, SqlDbType dbType, int size, ParameterDirection direction, bool isNullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value) : this()
		{
			this.ParameterName = parameterName;
			this.SqlDbType = dbType;
			this.Size = size;
			this.Direction = direction;
			this.IsNullable = isNullable;
			this.PrecisionInternal = precision;
			this.ScaleInternal = scale;
			this.SourceColumn = sourceColumn;
			this.SourceVersion = sourceVersion;
			this.Value = value;
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000D6218 File Offset: 0x000D5618
		public SqlParameter(string parameterName, SqlDbType dbType, int size, ParameterDirection direction, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, bool sourceColumnNullMapping, object value, string xmlSchemaCollectionDatabase, string xmlSchemaCollectionOwningSchema, string xmlSchemaCollectionName)
		{
			this.ParameterName = parameterName;
			this.SqlDbType = dbType;
			this.Size = size;
			this.Direction = direction;
			this.PrecisionInternal = precision;
			this.ScaleInternal = scale;
			this.SourceColumn = sourceColumn;
			this.SourceVersion = sourceVersion;
			this.SourceColumnNullMapping = sourceColumnNullMapping;
			this.Value = value;
			this._xmlSchemaCollectionDatabase = xmlSchemaCollectionDatabase;
			this._xmlSchemaCollectionOwningSchema = xmlSchemaCollectionOwningSchema;
			this._xmlSchemaCollectionName = xmlSchemaCollectionName;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000D62A0 File Offset: 0x000D56A0
		public SqlParameter(string parameterName, SqlDbType dbType) : this()
		{
			this.ParameterName = parameterName;
			this.SqlDbType = dbType;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000D62C4 File Offset: 0x000D56C4
		public SqlParameter(string parameterName, object value) : this()
		{
			this.ParameterName = parameterName;
			this.Value = value;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000D62E8 File Offset: 0x000D56E8
		public SqlParameter(string parameterName, SqlDbType dbType, int size) : this()
		{
			this.ParameterName = parameterName;
			this.SqlDbType = dbType;
			this.Size = size;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000D6310 File Offset: 0x000D5710
		public SqlParameter(string parameterName, SqlDbType dbType, int size, string sourceColumn) : this()
		{
			this.ParameterName = parameterName;
			this.SqlDbType = dbType;
			this.Size = size;
			this.SourceColumn = sourceColumn;
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x000D6340 File Offset: 0x000D5740
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x000D6354 File Offset: 0x000D5754
		internal SqlCollation Collation
		{
			get
			{
				return this._collation;
			}
			set
			{
				this._collation = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x000D6368 File Offset: 0x000D5768
		// (set) Token: 0x06001E75 RID: 7797 RVA: 0x000D6388 File Offset: 0x000D5788
		[Browsable(false)]
		public SqlCompareOptions CompareInfo
		{
			get
			{
				SqlCollation collation = this._collation;
				if (collation != null)
				{
					return collation.SqlCompareOptions;
				}
				return SqlCompareOptions.None;
			}
			set
			{
				SqlCollation sqlCollation = this._collation;
				if (sqlCollation == null)
				{
					sqlCollation = (this._collation = new SqlCollation());
				}
				if ((value & SqlString.x_iValidSqlCompareOptionMask) != value)
				{
					throw ADP.ArgumentOutOfRange("CompareInfo");
				}
				sqlCollation.SqlCompareOptions = value;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x000D63C8 File Offset: 0x000D57C8
		// (set) Token: 0x06001E77 RID: 7799 RVA: 0x000D63E8 File Offset: 0x000D57E8
		[ResCategory("DataCategory_Xml")]
		[ResDescription("SqlParameter_XmlSchemaCollectionDatabase")]
		public string XmlSchemaCollectionDatabase
		{
			get
			{
				string xmlSchemaCollectionDatabase = this._xmlSchemaCollectionDatabase;
				if (xmlSchemaCollectionDatabase == null)
				{
					return ADP.StrEmpty;
				}
				return xmlSchemaCollectionDatabase;
			}
			set
			{
				this._xmlSchemaCollectionDatabase = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x000D63FC File Offset: 0x000D57FC
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x000D641C File Offset: 0x000D581C
		[ResDescription("SqlParameter_XmlSchemaCollectionOwningSchema")]
		[ResCategory("DataCategory_Xml")]
		public string XmlSchemaCollectionOwningSchema
		{
			get
			{
				string xmlSchemaCollectionOwningSchema = this._xmlSchemaCollectionOwningSchema;
				if (xmlSchemaCollectionOwningSchema == null)
				{
					return ADP.StrEmpty;
				}
				return xmlSchemaCollectionOwningSchema;
			}
			set
			{
				this._xmlSchemaCollectionOwningSchema = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000D6430 File Offset: 0x000D5830
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x000D6450 File Offset: 0x000D5850
		[ResCategory("DataCategory_Xml")]
		[ResDescription("SqlParameter_XmlSchemaCollectionName")]
		public string XmlSchemaCollectionName
		{
			get
			{
				string xmlSchemaCollectionName = this._xmlSchemaCollectionName;
				if (xmlSchemaCollectionName == null)
				{
					return ADP.StrEmpty;
				}
				return xmlSchemaCollectionName;
			}
			set
			{
				this._xmlSchemaCollectionName = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000D6464 File Offset: 0x000D5864
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x000D6478 File Offset: 0x000D5878
		[DefaultValue(false)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("TCE_SqlParameter_ForceColumnEncryption")]
		public bool ForceColumnEncryption { get; set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x000D648C File Offset: 0x000D588C
		// (set) Token: 0x06001E7F RID: 7807 RVA: 0x000D64A4 File Offset: 0x000D58A4
		public override DbType DbType
		{
			get
			{
				return this.GetMetaTypeOnly().DbType;
			}
			set
			{
				MetaType metaType = this._metaType;
				if (metaType == null || metaType.DbType != value || value == DbType.Date || value == DbType.Time)
				{
					this.PropertyTypeChanging();
					this._metaType = MetaType.GetMetaTypeFromDbType(value);
				}
			}
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x000D64E0 File Offset: 0x000D58E0
		public override void ResetDbType()
		{
			this.ResetSqlDbType();
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000D64F4 File Offset: 0x000D58F4
		// (set) Token: 0x06001E82 RID: 7810 RVA: 0x000D6508 File Offset: 0x000D5908
		internal MetaType InternalMetaType
		{
			get
			{
				return this._internalMetaType;
			}
			set
			{
				this._internalMetaType = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x000D651C File Offset: 0x000D591C
		// (set) Token: 0x06001E84 RID: 7812 RVA: 0x000D653C File Offset: 0x000D593C
		[Browsable(false)]
		public int LocaleId
		{
			get
			{
				SqlCollation collation = this._collation;
				if (collation != null)
				{
					return collation.LCID;
				}
				return 0;
			}
			set
			{
				SqlCollation sqlCollation = this._collation;
				if (sqlCollation == null)
				{
					sqlCollation = (this._collation = new SqlCollation());
				}
				if ((long)value != (1048575L & (long)value))
				{
					throw ADP.ArgumentOutOfRange("LocaleId");
				}
				sqlCollation.LCID = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x000D6580 File Offset: 0x000D5980
		private SqlMetaData MetaData
		{
			get
			{
				MetaType metaTypeOnly = this.GetMetaTypeOnly();
				long maxLength;
				if (metaTypeOnly.IsFixed)
				{
					maxLength = (long)metaTypeOnly.FixedLength;
				}
				else if (this.Size > 0 || this.Size < 0)
				{
					maxLength = (long)this.Size;
				}
				else
				{
					maxLength = SmiMetaData.GetDefaultForType(metaTypeOnly.SqlDbType).MaxLength;
				}
				return new SqlMetaData(this.ParameterName, metaTypeOnly.SqlDbType, maxLength, this.GetActualPrecision(), this.GetActualScale(), (long)this.LocaleId, this.CompareInfo, this.XmlSchemaCollectionDatabase, this.XmlSchemaCollectionOwningSchema, this.XmlSchemaCollectionName, metaTypeOnly.IsPlp, this._udtType);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x000D661C File Offset: 0x000D5A1C
		internal bool SizeInferred
		{
			get
			{
				return this._size == 0;
			}
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000D6634 File Offset: 0x000D5A34
		internal SmiParameterMetaData GetMetadataForTypeInfo()
		{
			ParameterPeekAheadValue parameterPeekAheadValue = null;
			if (this._internalMetaType == null)
			{
				this._internalMetaType = this.GetMetaTypeOnly();
			}
			return this.MetaDataForSmi(out parameterPeekAheadValue);
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x000D6660 File Offset: 0x000D5A60
		internal SmiParameterMetaData MetaDataForSmi(out ParameterPeekAheadValue peekAhead)
		{
			peekAhead = null;
			MetaType metaType = this.ValidateTypeLengths(true);
			long num = (long)this.GetActualSize();
			long num2 = (long)this.Size;
			if (!metaType.IsLong)
			{
				if (SqlDbType.NChar == metaType.SqlDbType || SqlDbType.NVarChar == metaType.SqlDbType)
				{
					num /= 2L;
				}
				if (num > num2)
				{
					num2 = num;
				}
			}
			if (num2 == 0L)
			{
				if (SqlDbType.Binary == metaType.SqlDbType || SqlDbType.VarBinary == metaType.SqlDbType)
				{
					num2 = 8000L;
				}
				else if (SqlDbType.Char == metaType.SqlDbType || SqlDbType.VarChar == metaType.SqlDbType)
				{
					num2 = 8000L;
				}
				else if (SqlDbType.NChar == metaType.SqlDbType || SqlDbType.NVarChar == metaType.SqlDbType)
				{
					num2 = 4000L;
				}
			}
			else if ((num2 > 8000L && (SqlDbType.Binary == metaType.SqlDbType || SqlDbType.VarBinary == metaType.SqlDbType)) || (num2 > 8000L && (SqlDbType.Char == metaType.SqlDbType || SqlDbType.VarChar == metaType.SqlDbType)) || (num2 > 4000L && (SqlDbType.NChar == metaType.SqlDbType || SqlDbType.NVarChar == metaType.SqlDbType)))
			{
				num2 = -1L;
			}
			int num3 = this.LocaleId;
			if (num3 == 0 && metaType.IsCharType)
			{
				object coercedValue = this.GetCoercedValue();
				if (coercedValue is SqlString && !((SqlString)coercedValue).IsNull)
				{
					num3 = ((SqlString)coercedValue).LCID;
				}
				else
				{
					num3 = CultureInfo.CurrentCulture.LCID;
				}
			}
			SqlCompareOptions sqlCompareOptions = this.CompareInfo;
			if (sqlCompareOptions == SqlCompareOptions.None && metaType.IsCharType)
			{
				object coercedValue2 = this.GetCoercedValue();
				if (coercedValue2 is SqlString && !((SqlString)coercedValue2).IsNull)
				{
					sqlCompareOptions = ((SqlString)coercedValue2).SqlCompareOptions;
				}
				else
				{
					sqlCompareOptions = SmiMetaData.GetDefaultForType(metaType.SqlDbType).CompareOptions;
				}
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			if (SqlDbType.Xml == metaType.SqlDbType)
			{
				text = this.XmlSchemaCollectionDatabase;
				text2 = this.XmlSchemaCollectionOwningSchema;
				text3 = this.XmlSchemaCollectionName;
			}
			else if (SqlDbType.Udt == metaType.SqlDbType || (SqlDbType.Structured == metaType.SqlDbType && !ADP.IsEmpty(this.TypeName)))
			{
				string[] array;
				if (SqlDbType.Udt == metaType.SqlDbType)
				{
					array = SqlParameter.ParseTypeName(this.UdtTypeName, true);
				}
				else
				{
					array = SqlParameter.ParseTypeName(this.TypeName, false);
				}
				if (1 == array.Length)
				{
					text3 = array[0];
				}
				else if (2 == array.Length)
				{
					text2 = array[0];
					text3 = array[1];
				}
				else
				{
					if (3 != array.Length)
					{
						throw ADP.ArgumentOutOfRange("names");
					}
					text = array[0];
					text2 = array[1];
					text3 = array[2];
				}
				if ((!ADP.IsEmpty(text) && 255 < text.Length) || (!ADP.IsEmpty(text2) && 255 < text2.Length) || (!ADP.IsEmpty(text3) && 255 < text3.Length))
				{
					throw ADP.ArgumentOutOfRange("names");
				}
			}
			byte b = this.GetActualPrecision();
			byte actualScale = this.GetActualScale();
			if (SqlDbType.Decimal == metaType.SqlDbType && b == 0)
			{
				b = 29;
			}
			List<SmiExtendedMetaData> fieldMetaData = null;
			SmiMetaDataPropertyCollection extendedProperties = null;
			if (SqlDbType.Structured == metaType.SqlDbType)
			{
				this.GetActualFieldsAndProperties(out fieldMetaData, out extendedProperties, out peekAhead);
			}
			return new SmiParameterMetaData(metaType.SqlDbType, num2, b, actualScale, (long)num3, sqlCompareOptions, null, SqlDbType.Structured == metaType.SqlDbType, fieldMetaData, extendedProperties, this.ParameterNameFixed, text, text2, text3, this.Direction);
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x000D6998 File Offset: 0x000D5D98
		// (set) Token: 0x06001E8A RID: 7818 RVA: 0x000D69AC File Offset: 0x000D5DAC
		internal bool ParamaterIsSqlType
		{
			get
			{
				return this._isSqlParameterSqlType;
			}
			set
			{
				this._isSqlParameterSqlType = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x000D69C0 File Offset: 0x000D5DC0
		// (set) Token: 0x06001E8C RID: 7820 RVA: 0x000D69E0 File Offset: 0x000D5DE0
		[ResDescription("SqlParameter_ParameterName")]
		[ResCategory("DataCategory_Data")]
		public override string ParameterName
		{
			get
			{
				string parameterName = this._parameterName;
				if (parameterName == null)
				{
					return ADP.StrEmpty;
				}
				return parameterName;
			}
			set
			{
				if (!ADP.IsEmpty(value) && value.Length >= 128 && ('@' != value[0] || value.Length > 128))
				{
					throw SQL.InvalidParameterNameLength(value);
				}
				if (this._parameterName != value)
				{
					this.PropertyChanging();
					this._parameterName = value;
					return;
				}
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001E8D RID: 7821 RVA: 0x000D6A40 File Offset: 0x000D5E40
		internal string ParameterNameFixed
		{
			get
			{
				string text = this.ParameterName;
				if (0 < text.Length && '@' != text[0])
				{
					text = "@" + text;
				}
				return text;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x000D6A78 File Offset: 0x000D5E78
		// (set) Token: 0x06001E8F RID: 7823 RVA: 0x000D6A8C File Offset: 0x000D5E8C
		[ResCategory("DataCategory_Data")]
		[DefaultValue(0)]
		[ResDescription("DbDataParameter_Precision")]
		public new byte Precision
		{
			get
			{
				return this.PrecisionInternal;
			}
			set
			{
				this.PrecisionInternal = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000D6AA0 File Offset: 0x000D5EA0
		// (set) Token: 0x06001E91 RID: 7825 RVA: 0x000D6AD0 File Offset: 0x000D5ED0
		internal byte PrecisionInternal
		{
			get
			{
				byte b = this._precision;
				SqlDbType metaSqlDbTypeOnly = this.GetMetaSqlDbTypeOnly();
				if (b == 0 && SqlDbType.Decimal == metaSqlDbTypeOnly)
				{
					b = this.ValuePrecision(this.SqlValue);
				}
				return b;
			}
			set
			{
				SqlDbType sqlDbType = this.SqlDbType;
				if (sqlDbType == SqlDbType.Decimal && value > 38)
				{
					throw SQL.PrecisionValueOutOfRange(value);
				}
				if (this._precision != value)
				{
					this.PropertyChanging();
					this._precision = value;
				}
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000D6B0C File Offset: 0x000D5F0C
		private bool ShouldSerializePrecision()
		{
			return this._precision > 0;
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x000D6B24 File Offset: 0x000D5F24
		// (set) Token: 0x06001E94 RID: 7828 RVA: 0x000D6B38 File Offset: 0x000D5F38
		[ResDescription("DbDataParameter_Scale")]
		[DefaultValue(0)]
		[ResCategory("DataCategory_Data")]
		public new byte Scale
		{
			get
			{
				return this.ScaleInternal;
			}
			set
			{
				this.ScaleInternal = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x000D6B4C File Offset: 0x000D5F4C
		// (set) Token: 0x06001E96 RID: 7830 RVA: 0x000D6B7C File Offset: 0x000D5F7C
		internal byte ScaleInternal
		{
			get
			{
				byte b = this._scale;
				SqlDbType metaSqlDbTypeOnly = this.GetMetaSqlDbTypeOnly();
				if (b == 0 && SqlDbType.Decimal == metaSqlDbTypeOnly)
				{
					b = this.ValueScale(this.SqlValue);
				}
				return b;
			}
			set
			{
				if (this._scale != value || !this._hasScale)
				{
					this.PropertyChanging();
					this._scale = value;
					this._hasScale = true;
					this._actualSize = -1;
				}
			}
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x000D6BB8 File Offset: 0x000D5FB8
		private bool ShouldSerializeScale()
		{
			return this._scale > 0;
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x000D6BD0 File Offset: 0x000D5FD0
		// (set) Token: 0x06001E99 RID: 7833 RVA: 0x000D6BE8 File Offset: 0x000D5FE8
		[ResCategory("DataCategory_Data")]
		[DbProviderSpecificTypeProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("SqlParameter_SqlDbType")]
		public SqlDbType SqlDbType
		{
			get
			{
				return this.GetMetaTypeOnly().SqlDbType;
			}
			set
			{
				MetaType metaType = this._metaType;
				if ((SqlDbType)24 == value)
				{
					throw SQL.InvalidSqlDbType(value);
				}
				if (metaType == null || metaType.SqlDbType != value)
				{
					this.PropertyTypeChanging();
					this._metaType = MetaType.GetMetaTypeFromSqlDbType(value, value == SqlDbType.Structured);
				}
			}
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x000D6C2C File Offset: 0x000D602C
		private bool ShouldSerializeSqlDbType()
		{
			return this._metaType != null;
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x000D6C44 File Offset: 0x000D6044
		public void ResetSqlDbType()
		{
			if (this._metaType != null)
			{
				this.PropertyTypeChanging();
				this._metaType = null;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000D6C68 File Offset: 0x000D6068
		// (set) Token: 0x06001E9D RID: 7837 RVA: 0x000D6D0C File Offset: 0x000D610C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public object SqlValue
		{
			get
			{
				if (this._udtLoadError != null)
				{
					throw this._udtLoadError;
				}
				if (this._value != null)
				{
					if (this._value == DBNull.Value)
					{
						return MetaType.GetNullSqlValue(this.GetMetaTypeOnly().SqlType);
					}
					if (this._value is INullable)
					{
						return this._value;
					}
					if (this._value is DateTime)
					{
						SqlDbType sqlDbType = this.GetMetaTypeOnly().SqlDbType;
						if (sqlDbType == SqlDbType.Date || sqlDbType == SqlDbType.DateTime2)
						{
							return this._value;
						}
					}
					return MetaType.GetSqlValueFromComVariant(this._value);
				}
				else
				{
					if (this._sqlBufferReturnValue != null)
					{
						return this._sqlBufferReturnValue.SqlValue;
					}
					return null;
				}
			}
			set
			{
				this.Value = value;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x000D6D20 File Offset: 0x000D6120
		// (set) Token: 0x06001E9F RID: 7839 RVA: 0x000D6D40 File Offset: 0x000D6140
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public string UdtTypeName
		{
			get
			{
				string udtTypeName = this._udtTypeName;
				if (udtTypeName == null)
				{
					return ADP.StrEmpty;
				}
				return udtTypeName;
			}
			set
			{
				this._udtTypeName = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000D6D54 File Offset: 0x000D6154
		// (set) Token: 0x06001EA1 RID: 7841 RVA: 0x000D6D74 File Offset: 0x000D6174
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public string TypeName
		{
			get
			{
				string typeName = this._typeName;
				if (typeName == null)
				{
					return ADP.StrEmpty;
				}
				return typeName;
			}
			set
			{
				this._typeName = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000D6D88 File Offset: 0x000D6188
		// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000D6DDC File Offset: 0x000D61DC
		[RefreshProperties(RefreshProperties.All)]
		[TypeConverter(typeof(StringConverter))]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbParameter_Value")]
		public override object Value
		{
			get
			{
				if (this._udtLoadError != null)
				{
					throw this._udtLoadError;
				}
				if (this._value != null)
				{
					return this._value;
				}
				if (this._sqlBufferReturnValue == null)
				{
					return null;
				}
				if (this.ParamaterIsSqlType)
				{
					return this._sqlBufferReturnValue.SqlValue;
				}
				return this._sqlBufferReturnValue.Value;
			}
			set
			{
				this._value = value;
				this._sqlBufferReturnValue = null;
				this._coercedValue = null;
				this._valueAsINullable = (this._value as INullable);
				this._isSqlParameterSqlType = (this._valueAsINullable != null);
				this._isNull = (this._value == null || this._value == DBNull.Value || (this._isSqlParameterSqlType && this._valueAsINullable.IsNull));
				this._udtLoadError = null;
				this._actualSize = -1;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000D6E60 File Offset: 0x000D6260
		internal INullable ValueAsINullable
		{
			get
			{
				return this._valueAsINullable;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x000D6E74 File Offset: 0x000D6274
		internal bool IsNull
		{
			get
			{
				if (this._internalMetaType.SqlDbType == SqlDbType.Udt)
				{
					this._isNull = (this._value == null || this._value == DBNull.Value || (this._isSqlParameterSqlType && this._valueAsINullable.IsNull));
				}
				return this._isNull;
			}
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000D6ECC File Offset: 0x000D62CC
		internal int GetActualSize()
		{
			MetaType metaType = this.InternalMetaType;
			SqlDbType sqlDbType = metaType.SqlDbType;
			if (this._actualSize == -1 || sqlDbType == SqlDbType.Udt)
			{
				this._actualSize = 0;
				object coercedValue = this.GetCoercedValue();
				bool flag = false;
				if (this.IsNull && !metaType.IsVarTime)
				{
					return 0;
				}
				if (sqlDbType == SqlDbType.Variant)
				{
					metaType = MetaType.GetMetaTypeFromValue(coercedValue, false);
					sqlDbType = MetaType.GetSqlDataType((int)metaType.TDSType, 0U, 0).SqlDbType;
					flag = true;
				}
				if (metaType.IsFixed)
				{
					this._actualSize = metaType.FixedLength;
				}
				else
				{
					int num = 0;
					if (sqlDbType <= SqlDbType.Char)
					{
						if (sqlDbType == SqlDbType.Binary)
						{
							goto IL_1E2;
						}
						if (sqlDbType != SqlDbType.Char)
						{
							goto IL_2AF;
						}
					}
					else
					{
						if (sqlDbType != SqlDbType.Image)
						{
							if (sqlDbType - SqlDbType.NChar > 2)
							{
								switch (sqlDbType)
								{
								case SqlDbType.Text:
								case SqlDbType.VarChar:
									goto IL_172;
								case SqlDbType.Timestamp:
								case SqlDbType.VarBinary:
									goto IL_1E2;
								case SqlDbType.TinyInt:
								case SqlDbType.Variant:
								case (SqlDbType)24:
								case (SqlDbType)26:
								case (SqlDbType)27:
								case (SqlDbType)28:
								case SqlDbType.Date:
									goto IL_2AF;
								case SqlDbType.Xml:
									break;
								case SqlDbType.Udt:
									if (!this.IsNull)
									{
										num = AssemblyCache.GetLength(coercedValue);
										goto IL_2AF;
									}
									goto IL_2AF;
								case SqlDbType.Structured:
									num = -1;
									goto IL_2AF;
								case SqlDbType.Time:
									this._actualSize = (flag ? 5 : MetaType.GetTimeSizeFromScale(this.GetActualScale()));
									goto IL_2AF;
								case SqlDbType.DateTime2:
									this._actualSize = 3 + (flag ? 5 : MetaType.GetTimeSizeFromScale(this.GetActualScale()));
									goto IL_2AF;
								case SqlDbType.DateTimeOffset:
									this._actualSize = 5 + (flag ? 5 : MetaType.GetTimeSizeFromScale(this.GetActualScale()));
									goto IL_2AF;
								default:
									goto IL_2AF;
								}
							}
							num = ((!this._isNull && !this._coercedValueIsDataFeed) ? SqlParameter.StringSize(coercedValue, this._coercedValueIsSqlType) : 0);
							this._actualSize = (this.ShouldSerializeSize() ? this.Size : 0);
							this._actualSize = ((this.ShouldSerializeSize() && this._actualSize <= num) ? this._actualSize : num);
							if (this._actualSize == -1)
							{
								this._actualSize = num;
							}
							this._actualSize <<= 1;
							goto IL_2AF;
						}
						goto IL_1E2;
					}
					IL_172:
					num = ((!this._isNull && !this._coercedValueIsDataFeed) ? SqlParameter.StringSize(coercedValue, this._coercedValueIsSqlType) : 0);
					this._actualSize = (this.ShouldSerializeSize() ? this.Size : 0);
					this._actualSize = ((this.ShouldSerializeSize() && this._actualSize <= num) ? this._actualSize : num);
					if (this._actualSize == -1)
					{
						this._actualSize = num;
						goto IL_2AF;
					}
					goto IL_2AF;
					IL_1E2:
					num = ((!this._isNull && !this._coercedValueIsDataFeed) ? SqlParameter.BinarySize(coercedValue, this._coercedValueIsSqlType) : 0);
					this._actualSize = (this.ShouldSerializeSize() ? this.Size : 0);
					this._actualSize = ((this.ShouldSerializeSize() && this._actualSize <= num) ? this._actualSize : num);
					if (this._actualSize == -1)
					{
						this._actualSize = num;
					}
					IL_2AF:
					if (flag && num > 8000)
					{
						throw SQL.ParameterInvalidVariant(this.ParameterName);
					}
				}
			}
			return this._actualSize;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000D71A8 File Offset: 0x000D65A8
		object ICloneable.Clone()
		{
			return new SqlParameter(this);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000D71BC File Offset: 0x000D65BC
		internal static object CoerceValue(object value, MetaType destinationType, out bool coercedToDataFeed, out bool typeChanged, bool allowStreaming = true)
		{
			coercedToDataFeed = false;
			typeChanged = false;
			Type type = value.GetType();
			if (typeof(object) != destinationType.ClassType && type != destinationType.ClassType && (type != destinationType.SqlType || SqlDbType.Xml == destinationType.SqlDbType))
			{
				try
				{
					typeChanged = true;
					if (typeof(string) == destinationType.ClassType)
					{
						if (typeof(SqlXml) == type)
						{
							value = MetaType.GetStringFromXml(((SqlXml)value).CreateReader());
						}
						else if (typeof(SqlString) == type)
						{
							typeChanged = false;
						}
						else if (typeof(XmlReader).IsAssignableFrom(type))
						{
							if (allowStreaming)
							{
								coercedToDataFeed = true;
								value = new XmlDataFeed((XmlReader)value);
							}
							else
							{
								value = MetaType.GetStringFromXml((XmlReader)value);
							}
						}
						else if (typeof(char[]) == type)
						{
							value = new string((char[])value);
						}
						else if (typeof(SqlChars) == type)
						{
							value = new string(((SqlChars)value).Value);
						}
						else if (value is TextReader && allowStreaming)
						{
							coercedToDataFeed = true;
							value = new TextDataFeed((TextReader)value);
						}
						else
						{
							value = Convert.ChangeType(value, destinationType.ClassType, null);
						}
					}
					else if (DbType.Currency == destinationType.DbType && typeof(string) == type)
					{
						value = decimal.Parse((string)value, NumberStyles.Currency, null);
					}
					else if (typeof(SqlBytes) == type && typeof(byte[]) == destinationType.ClassType)
					{
						typeChanged = false;
					}
					else if (typeof(string) == type && SqlDbType.Time == destinationType.SqlDbType)
					{
						value = TimeSpan.Parse((string)value);
					}
					else if (typeof(string) == type && SqlDbType.DateTimeOffset == destinationType.SqlDbType)
					{
						value = DateTimeOffset.Parse((string)value, null);
					}
					else if (typeof(DateTime) == type && SqlDbType.DateTimeOffset == destinationType.SqlDbType)
					{
						value = new DateTimeOffset((DateTime)value);
					}
					else if (243 == destinationType.TDSType && (value is DataTable || value is DbDataReader || value is IEnumerable<SqlDataRecord>))
					{
						typeChanged = false;
					}
					else if (destinationType.ClassType == typeof(byte[]) && value is Stream && allowStreaming)
					{
						coercedToDataFeed = true;
						value = new StreamDataFeed((Stream)value);
					}
					else
					{
						value = Convert.ChangeType(value, destinationType.ClassType, null);
					}
				}
				catch (Exception ex)
				{
					if (!ADP.IsCatchableExceptionType(ex))
					{
						throw;
					}
					throw ADP.ParameterConversionFailed(value, destinationType.ClassType, ex);
				}
			}
			return value;
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000D74EC File Offset: 0x000D68EC
		internal void FixStreamDataForNonPLP()
		{
			object coercedValue = this.GetCoercedValue();
			if (!this._coercedValueIsDataFeed)
			{
				return;
			}
			this._coercedValueIsDataFeed = false;
			if (coercedValue is TextDataFeed)
			{
				if (this.Size > 0)
				{
					char[] array = new char[this.Size];
					int length = ((TextDataFeed)coercedValue)._source.ReadBlock(array, 0, this.Size);
					this.CoercedValue = new string(array, 0, length);
					return;
				}
				this.CoercedValue = ((TextDataFeed)coercedValue)._source.ReadToEnd();
				return;
			}
			else if (coercedValue is StreamDataFeed)
			{
				if (this.Size > 0)
				{
					byte[] array2 = new byte[this.Size];
					int i = 0;
					Stream source = ((StreamDataFeed)coercedValue)._source;
					while (i < this.Size)
					{
						int num = source.Read(array2, i, this.Size - i);
						if (num == 0)
						{
							break;
						}
						i += num;
					}
					if (i < this.Size)
					{
						Array.Resize<byte>(ref array2, i);
					}
					this.CoercedValue = array2;
					return;
				}
				MemoryStream memoryStream = new MemoryStream();
				((StreamDataFeed)coercedValue)._source.CopyTo(memoryStream);
				this.CoercedValue = memoryStream.ToArray();
				return;
			}
			else
			{
				if (coercedValue is XmlDataFeed)
				{
					this.CoercedValue = MetaType.GetStringFromXml(((XmlDataFeed)coercedValue)._source);
					return;
				}
				return;
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000D7624 File Offset: 0x000D6A24
		private void CloneHelper(SqlParameter destination)
		{
			this.CloneHelperCore(destination);
			destination._metaType = this._metaType;
			destination._collation = this._collation;
			destination._xmlSchemaCollectionDatabase = this._xmlSchemaCollectionDatabase;
			destination._xmlSchemaCollectionOwningSchema = this._xmlSchemaCollectionOwningSchema;
			destination._xmlSchemaCollectionName = this._xmlSchemaCollectionName;
			destination._udtTypeName = this._udtTypeName;
			destination._typeName = this._typeName;
			destination._udtLoadError = this._udtLoadError;
			destination._parameterName = this._parameterName;
			destination._precision = this._precision;
			destination._scale = this._scale;
			destination._sqlBufferReturnValue = this._sqlBufferReturnValue;
			destination._isSqlParameterSqlType = this._isSqlParameterSqlType;
			destination._internalMetaType = this._internalMetaType;
			destination.CoercedValue = this.CoercedValue;
			destination._valueAsINullable = this._valueAsINullable;
			destination._isNull = this._isNull;
			destination._coercedValueIsDataFeed = this._coercedValueIsDataFeed;
			destination._coercedValueIsSqlType = this._coercedValueIsSqlType;
			destination._actualSize = this._actualSize;
			destination.ForceColumnEncryption = this.ForceColumnEncryption;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000D7734 File Offset: 0x000D6B34
		internal byte GetActualPrecision()
		{
			if (!this.ShouldSerializePrecision())
			{
				return this.ValuePrecision(this.CoercedValue);
			}
			return this.PrecisionInternal;
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000D775C File Offset: 0x000D6B5C
		internal byte GetActualScale()
		{
			if (this.ShouldSerializeScale())
			{
				return this.ScaleInternal;
			}
			if (this.GetMetaTypeOnly().IsVarTime)
			{
				return 7;
			}
			return this.ValueScale(this.CoercedValue);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x000D7794 File Offset: 0x000D6B94
		internal int GetParameterSize()
		{
			if (!this.ShouldSerializeSize())
			{
				return this.ValueSize(this.CoercedValue);
			}
			return this.Size;
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000D77BC File Offset: 0x000D6BBC
		private void GetActualFieldsAndProperties(out List<SmiExtendedMetaData> fields, out SmiMetaDataPropertyCollection props, out ParameterPeekAheadValue peekAhead)
		{
			fields = null;
			props = null;
			peekAhead = null;
			object coercedValue = this.GetCoercedValue();
			if (coercedValue is DataTable)
			{
				DataTable dataTable = coercedValue as DataTable;
				if (dataTable.Columns.Count <= 0)
				{
					throw SQL.NotEnoughColumnsInStructuredType();
				}
				fields = new List<SmiExtendedMetaData>(dataTable.Columns.Count);
				bool[] array = new bool[dataTable.Columns.Count];
				bool flag = false;
				if (dataTable.PrimaryKey != null && dataTable.PrimaryKey.Length != 0)
				{
					foreach (DataColumn dataColumn in dataTable.PrimaryKey)
					{
						array[dataColumn.Ordinal] = true;
						flag = true;
					}
				}
				for (int j = 0; j < dataTable.Columns.Count; j++)
				{
					fields.Add(MetaDataUtilsSmi.SmiMetaDataFromDataColumn(dataTable.Columns[j], dataTable));
					if (!flag && dataTable.Columns[j].Unique)
					{
						array[j] = true;
						flag = true;
					}
				}
				if (flag)
				{
					props = new SmiMetaDataPropertyCollection();
					props[SmiPropertySelector.UniqueKey] = new SmiUniqueKeyProperty(new List<bool>(array));
					return;
				}
			}
			else if (coercedValue is SqlDataReader)
			{
				fields = new List<SmiExtendedMetaData>(((SqlDataReader)coercedValue).GetInternalSmiMetaData());
				if (fields.Count <= 0)
				{
					throw SQL.NotEnoughColumnsInStructuredType();
				}
				bool[] array2 = new bool[fields.Count];
				bool flag2 = false;
				for (int k = 0; k < fields.Count; k++)
				{
					SmiQueryMetaData smiQueryMetaData = fields[k] as SmiQueryMetaData;
					if (smiQueryMetaData != null && !smiQueryMetaData.IsKey.IsNull && smiQueryMetaData.IsKey.Value)
					{
						array2[k] = true;
						flag2 = true;
					}
				}
				if (flag2)
				{
					props = new SmiMetaDataPropertyCollection();
					props[SmiPropertySelector.UniqueKey] = new SmiUniqueKeyProperty(new List<bool>(array2));
					return;
				}
			}
			else
			{
				if (coercedValue is IEnumerable<SqlDataRecord>)
				{
					IEnumerator<SqlDataRecord> enumerator = ((IEnumerable<SqlDataRecord>)coercedValue).GetEnumerator();
					try
					{
						if (!enumerator.MoveNext())
						{
							throw SQL.IEnumerableOfSqlDataRecordHasNoRows();
						}
						SqlDataRecord sqlDataRecord = enumerator.Current;
						int fieldCount = sqlDataRecord.FieldCount;
						if (0 < fieldCount)
						{
							bool[] array3 = new bool[fieldCount];
							bool[] array4 = new bool[fieldCount];
							bool[] array5 = new bool[fieldCount];
							int num = -1;
							bool flag3 = false;
							bool flag4 = false;
							int num2 = 0;
							SmiOrderProperty.SmiColumnOrder[] array6 = new SmiOrderProperty.SmiColumnOrder[fieldCount];
							fields = new List<SmiExtendedMetaData>(fieldCount);
							for (int l = 0; l < fieldCount; l++)
							{
								SqlMetaData sqlMetaData = sqlDataRecord.GetSqlMetaData(l);
								fields.Add(MetaDataUtilsSmi.SqlMetaDataToSmiExtendedMetaData(sqlMetaData));
								if (sqlMetaData.IsUniqueKey)
								{
									array3[l] = true;
									flag3 = true;
								}
								if (sqlMetaData.UseServerDefault)
								{
									array4[l] = true;
									flag4 = true;
								}
								array6[l].Order = sqlMetaData.SortOrder;
								if (SortOrder.Unspecified != sqlMetaData.SortOrder)
								{
									if (fieldCount <= sqlMetaData.SortOrdinal)
									{
										throw SQL.SortOrdinalGreaterThanFieldCount(l, sqlMetaData.SortOrdinal);
									}
									if (array5[sqlMetaData.SortOrdinal])
									{
										throw SQL.DuplicateSortOrdinal(sqlMetaData.SortOrdinal);
									}
									array6[l].SortOrdinal = sqlMetaData.SortOrdinal;
									array5[sqlMetaData.SortOrdinal] = true;
									if (sqlMetaData.SortOrdinal > num)
									{
										num = sqlMetaData.SortOrdinal;
									}
									num2++;
								}
							}
							if (flag3)
							{
								props = new SmiMetaDataPropertyCollection();
								props[SmiPropertySelector.UniqueKey] = new SmiUniqueKeyProperty(new List<bool>(array3));
							}
							if (flag4)
							{
								if (props == null)
								{
									props = new SmiMetaDataPropertyCollection();
								}
								props[SmiPropertySelector.DefaultFields] = new SmiDefaultFieldsProperty(new List<bool>(array4));
							}
							if (0 < num2)
							{
								if (num >= num2)
								{
									int num3 = 0;
									while (num3 < num2 && array5[num3])
									{
										num3++;
									}
									throw SQL.MissingSortOrdinal(num3);
								}
								if (props == null)
								{
									props = new SmiMetaDataPropertyCollection();
								}
								props[SmiPropertySelector.SortOrder] = new SmiOrderProperty(new List<SmiOrderProperty.SmiColumnOrder>(array6));
							}
							peekAhead = new ParameterPeekAheadValue();
							peekAhead.Enumerator = enumerator;
							peekAhead.FirstRecord = sqlDataRecord;
							enumerator = null;
							return;
						}
						throw SQL.NotEnoughColumnsInStructuredType();
					}
					finally
					{
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
				if (coercedValue is DbDataReader)
				{
					DataTable schemaTable = ((DbDataReader)coercedValue).GetSchemaTable();
					if (schemaTable.Rows.Count <= 0)
					{
						throw SQL.NotEnoughColumnsInStructuredType();
					}
					int count = schemaTable.Rows.Count;
					fields = new List<SmiExtendedMetaData>(count);
					bool[] array7 = new bool[count];
					bool flag5 = false;
					int ordinal = schemaTable.Columns[SchemaTableColumn.IsKey].Ordinal;
					int ordinal2 = schemaTable.Columns[SchemaTableColumn.ColumnOrdinal].Ordinal;
					for (int m = 0; m < count; m++)
					{
						DataRow dataRow = schemaTable.Rows[m];
						SmiExtendedMetaData smiExtendedMetaData = MetaDataUtilsSmi.SmiMetaDataFromSchemaTableRow(dataRow);
						int n = m;
						if (!dataRow.IsNull(ordinal2))
						{
							n = (int)dataRow[ordinal2];
						}
						if (n >= count || n < 0)
						{
							throw SQL.InvalidSchemaTableOrdinals();
						}
						while (n > fields.Count)
						{
							fields.Add(null);
						}
						if (fields.Count == n)
						{
							fields.Add(smiExtendedMetaData);
						}
						else
						{
							if (fields[n] != null)
							{
								throw SQL.InvalidSchemaTableOrdinals();
							}
							fields[n] = smiExtendedMetaData;
						}
						if (!dataRow.IsNull(ordinal) && (bool)dataRow[ordinal])
						{
							array7[n] = true;
							flag5 = true;
						}
					}
					if (flag5)
					{
						props = new SmiMetaDataPropertyCollection();
						props[SmiPropertySelector.UniqueKey] = new SmiUniqueKeyProperty(new List<bool>(array7));
					}
				}
			}
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000D7D24 File Offset: 0x000D7124
		internal object GetCoercedValue()
		{
			if (this._coercedValue == null || this._internalMetaType.SqlDbType == SqlDbType.Udt)
			{
				bool flag = this.Value is DataFeed;
				if (this.IsNull || flag)
				{
					this._coercedValue = this.Value;
					this._coercedValueIsSqlType = (this._coercedValue != null && this._isSqlParameterSqlType);
					this._coercedValueIsDataFeed = flag;
					this._actualSize = (this.IsNull ? 0 : -1);
				}
				else
				{
					bool flag2;
					this._coercedValue = SqlParameter.CoerceValue(this.Value, this._internalMetaType, out this._coercedValueIsDataFeed, out flag2, true);
					this._coercedValueIsSqlType = (this._isSqlParameterSqlType && !flag2);
					this._actualSize = -1;
				}
			}
			return this._coercedValue;
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000D7DE4 File Offset: 0x000D71E4
		internal bool CoercedValueIsSqlType
		{
			get
			{
				if (this._coercedValue == null)
				{
					this.GetCoercedValue();
				}
				return this._coercedValueIsSqlType;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x000D7E08 File Offset: 0x000D7208
		internal bool CoercedValueIsDataFeed
		{
			get
			{
				if (this._coercedValue == null)
				{
					this.GetCoercedValue();
				}
				return this._coercedValueIsDataFeed;
			}
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000D7E2C File Offset: 0x000D722C
		[Conditional("DEBUG")]
		internal void AssertCachedPropertiesAreValid()
		{
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x000D7E3C File Offset: 0x000D723C
		[Conditional("DEBUG")]
		internal void AssertPropertiesAreValid(object value, bool? isSqlType = null, bool? isDataFeed = null, bool? isNull = null)
		{
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000D7E4C File Offset: 0x000D724C
		private SqlDbType GetMetaSqlDbTypeOnly()
		{
			MetaType metaType = this._metaType;
			if (metaType == null)
			{
				metaType = MetaType.GetDefaultMetaType();
			}
			return metaType.SqlDbType;
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000D7E70 File Offset: 0x000D7270
		private MetaType GetMetaTypeOnly()
		{
			if (this._metaType != null)
			{
				return this._metaType;
			}
			if (this._value != null && DBNull.Value != this._value)
			{
				Type type = this._value.GetType();
				if (typeof(char) == type)
				{
					this._value = this._value.ToString();
					type = typeof(string);
				}
				else if (typeof(char[]) == type)
				{
					this._value = new string((char[])this._value);
					type = typeof(string);
				}
				return MetaType.GetMetaTypeFromType(type);
			}
			if (this._sqlBufferReturnValue != null)
			{
				Type typeFromStorageType = this._sqlBufferReturnValue.GetTypeFromStorageType(this._isSqlParameterSqlType);
				if (null != typeFromStorageType)
				{
					return MetaType.GetMetaTypeFromType(typeFromStorageType);
				}
			}
			return MetaType.GetDefaultMetaType();
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000D7F4C File Offset: 0x000D734C
		internal void Prepare(SqlCommand cmd)
		{
			if (this._metaType == null)
			{
				throw ADP.PrepareParameterType(cmd);
			}
			if (!this.ShouldSerializeSize() && !this._metaType.IsFixed)
			{
				throw ADP.PrepareParameterSize(cmd);
			}
			if (!this.ShouldSerializePrecision() && !this.ShouldSerializeScale() && this._metaType.SqlDbType == SqlDbType.Decimal)
			{
				throw ADP.PrepareParameterScale(cmd, this.SqlDbType.ToString());
			}
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000D7FC0 File Offset: 0x000D73C0
		private void PropertyChanging()
		{
			this._internalMetaType = null;
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000D7FD4 File Offset: 0x000D73D4
		private void PropertyTypeChanging()
		{
			this.PropertyChanging();
			this.CoercedValue = null;
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000D7FF0 File Offset: 0x000D73F0
		internal void SetSqlBuffer(SqlBuffer buff)
		{
			this._sqlBufferReturnValue = buff;
			this._value = null;
			this._coercedValue = null;
			this._isNull = this._sqlBufferReturnValue.IsNull;
			this._coercedValueIsDataFeed = false;
			this._coercedValueIsSqlType = false;
			this._udtLoadError = null;
			this._actualSize = -1;
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000D8040 File Offset: 0x000D7440
		internal void SetUdtLoadError(Exception e)
		{
			this._udtLoadError = e;
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000D8054 File Offset: 0x000D7454
		internal void Validate(int index, bool isCommandProc)
		{
			MetaType metaTypeOnly = this.GetMetaTypeOnly();
			this._internalMetaType = metaTypeOnly;
			if (ADP.IsDirection(this, ParameterDirection.Output) && !ADP.IsDirection(this, ParameterDirection.ReturnValue) && !metaTypeOnly.IsFixed && !this.ShouldSerializeSize() && (this._value == null || Convert.IsDBNull(this._value)) && this.SqlDbType != SqlDbType.Timestamp && this.SqlDbType != SqlDbType.Udt && this.SqlDbType != SqlDbType.Xml && !metaTypeOnly.IsVarTime)
			{
				throw ADP.UninitializedParameterSize(index, metaTypeOnly.ClassType);
			}
			if (metaTypeOnly.SqlDbType != SqlDbType.Udt && this.Direction != ParameterDirection.Output)
			{
				this.GetCoercedValue();
			}
			if (metaTypeOnly.SqlDbType == SqlDbType.Udt)
			{
				if (ADP.IsEmpty(this.UdtTypeName))
				{
					throw SQL.MustSetUdtTypeNameForUdtParams();
				}
			}
			else if (!ADP.IsEmpty(this.UdtTypeName))
			{
				throw SQL.UnexpectedUdtTypeNameForNonUdtParams();
			}
			if (metaTypeOnly.SqlDbType == SqlDbType.Structured)
			{
				if (!isCommandProc && ADP.IsEmpty(this.TypeName))
				{
					throw SQL.MustSetTypeNameForParam(metaTypeOnly.TypeName, this.ParameterName);
				}
				if (ParameterDirection.Input != this.Direction)
				{
					throw SQL.UnsupportedTVPOutputParameter(this.Direction, this.ParameterName);
				}
				if (DBNull.Value == this.GetCoercedValue())
				{
					throw SQL.DBNullNotSupportedForTVPValues(this.ParameterName);
				}
			}
			else if (!ADP.IsEmpty(this.TypeName))
			{
				throw SQL.UnexpectedTypeNameForNonStructParams(this.ParameterName);
			}
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000D819C File Offset: 0x000D759C
		internal MetaType ValidateTypeLengths(bool yukonOrNewer)
		{
			MetaType metaType = this.InternalMetaType;
			if (SqlDbType.Udt != metaType.SqlDbType && !metaType.IsFixed && !metaType.IsLong)
			{
				long num = (long)this.GetActualSize();
				long num2 = (long)this.Size;
				long num3;
				if (metaType.IsNCharType && yukonOrNewer)
				{
					num3 = ((num2 * 2L > num) ? (num2 * 2L) : num);
				}
				else
				{
					num3 = ((num2 > num) ? num2 : num);
				}
				if (num3 > 8000L || this._coercedValueIsDataFeed || num2 == -1L || num == -1L)
				{
					if (yukonOrNewer)
					{
						metaType = MetaType.GetMaxMetaTypeFromMetaType(metaType);
						this._metaType = metaType;
						this.InternalMetaType = metaType;
						if (!metaType.IsPlp)
						{
							if (metaType.SqlDbType == SqlDbType.Xml)
							{
								throw ADP.InvalidMetaDataValue();
							}
							if (metaType.SqlDbType == SqlDbType.NVarChar || metaType.SqlDbType == SqlDbType.VarChar || metaType.SqlDbType == SqlDbType.VarBinary)
							{
								this.Size = -1;
							}
						}
					}
					else
					{
						SqlDbType sqlDbType = metaType.SqlDbType;
						if (sqlDbType <= SqlDbType.NChar)
						{
							if (sqlDbType != SqlDbType.Binary)
							{
								if (sqlDbType == SqlDbType.Char)
								{
									goto IL_127;
								}
								if (sqlDbType != SqlDbType.NChar)
								{
									return metaType;
								}
								goto IL_140;
							}
						}
						else
						{
							if (sqlDbType == SqlDbType.NVarChar)
							{
								goto IL_140;
							}
							if (sqlDbType != SqlDbType.VarBinary)
							{
								if (sqlDbType != SqlDbType.VarChar)
								{
									return metaType;
								}
								goto IL_127;
							}
						}
						metaType = MetaType.GetMetaTypeFromSqlDbType(SqlDbType.Image, false);
						this._metaType = metaType;
						this.InternalMetaType = metaType;
						return metaType;
						IL_127:
						metaType = MetaType.GetMetaTypeFromSqlDbType(SqlDbType.Text, false);
						this._metaType = metaType;
						this.InternalMetaType = metaType;
						return metaType;
						IL_140:
						metaType = MetaType.GetMetaTypeFromSqlDbType(SqlDbType.NText, false);
						this._metaType = metaType;
						this.InternalMetaType = metaType;
					}
				}
			}
			return metaType;
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000D8304 File Offset: 0x000D7704
		private byte ValuePrecision(object value)
		{
			if (!(value is SqlDecimal))
			{
				return this.ValuePrecisionCore(value);
			}
			if (((SqlDecimal)value).IsNull)
			{
				return 0;
			}
			return ((SqlDecimal)value).Precision;
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000D8344 File Offset: 0x000D7744
		private byte ValueScale(object value)
		{
			if (!(value is SqlDecimal))
			{
				return this.ValueScaleCore(value);
			}
			if (((SqlDecimal)value).IsNull)
			{
				return 0;
			}
			return ((SqlDecimal)value).Scale;
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000D8384 File Offset: 0x000D7784
		private static int StringSize(object value, bool isSqlType)
		{
			if (isSqlType)
			{
				if (value is SqlString)
				{
					return ((SqlString)value).Value.Length;
				}
				if (value is SqlChars)
				{
					return ((SqlChars)value).Value.Length;
				}
			}
			else
			{
				string text = value as string;
				if (text != null)
				{
					return text.Length;
				}
				char[] array = value as char[];
				if (array != null)
				{
					return array.Length;
				}
				if (value is char)
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x000D83F0 File Offset: 0x000D77F0
		private static int BinarySize(object value, bool isSqlType)
		{
			if (isSqlType)
			{
				if (value is SqlBinary)
				{
					return ((SqlBinary)value).Length;
				}
				if (value is SqlBytes)
				{
					return ((SqlBytes)value).Value.Length;
				}
			}
			else
			{
				byte[] array = value as byte[];
				if (array != null)
				{
					return array.Length;
				}
				if (value is byte)
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000D8448 File Offset: 0x000D7848
		private int ValueSize(object value)
		{
			if (value is SqlString)
			{
				if (((SqlString)value).IsNull)
				{
					return 0;
				}
				return ((SqlString)value).Value.Length;
			}
			else if (value is SqlChars)
			{
				if (((SqlChars)value).IsNull)
				{
					return 0;
				}
				return ((SqlChars)value).Value.Length;
			}
			else if (value is SqlBinary)
			{
				if (((SqlBinary)value).IsNull)
				{
					return 0;
				}
				return ((SqlBinary)value).Length;
			}
			else if (value is SqlBytes)
			{
				if (((SqlBytes)value).IsNull)
				{
					return 0;
				}
				return (int)((SqlBytes)value).Length;
			}
			else
			{
				if (value is DataFeed)
				{
					return 0;
				}
				return this.ValueSizeCore(value);
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x000D8508 File Offset: 0x000D7908
		internal static string[] ParseTypeName(string typeName, bool isUdtTypeName)
		{
			string[] result;
			try
			{
				string property;
				if (isUdtTypeName)
				{
					property = "SQL_UDTTypeName";
				}
				else
				{
					property = "SQL_TypeName";
				}
				result = MultipartIdentifier.ParseMultipartIdentifier(typeName, "[\"", "]\"", '.', 3, true, property, true);
			}
			catch (ArgumentException)
			{
				if (isUdtTypeName)
				{
					throw SQL.InvalidUdt3PartNameFormat();
				}
				throw SQL.InvalidParameterTypeNameFormat();
			}
			return result;
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x000D8570 File Offset: 0x000D7970
		private SqlParameter(SqlParameter source) : this()
		{
			ADP.CheckArgumentNull(source, "source");
			source.CloneHelper(this);
			ICloneable cloneable = this._value as ICloneable;
			if (cloneable != null)
			{
				this._value = cloneable.Clone();
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000D85B0 File Offset: 0x000D79B0
		// (set) Token: 0x06001EC5 RID: 7877 RVA: 0x000D85C4 File Offset: 0x000D79C4
		private object CoercedValue
		{
			get
			{
				return this._coercedValue;
			}
			set
			{
				this._coercedValue = value;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x000D85D8 File Offset: 0x000D79D8
		// (set) Token: 0x06001EC7 RID: 7879 RVA: 0x000D85F4 File Offset: 0x000D79F4
		[ResDescription("DbParameter_Direction")]
		[ResCategory("DataCategory_Data")]
		[RefreshProperties(RefreshProperties.All)]
		public override ParameterDirection Direction
		{
			get
			{
				ParameterDirection direction = this._direction;
				if (direction == (ParameterDirection)0)
				{
					return ParameterDirection.Input;
				}
				return direction;
			}
			set
			{
				if (this._direction == value)
				{
					return;
				}
				if (value - ParameterDirection.Input <= 2 || value == ParameterDirection.ReturnValue)
				{
					this.PropertyChanging();
					this._direction = value;
					return;
				}
				throw ADP.InvalidParameterDirection(value);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x000D862C File Offset: 0x000D7A2C
		// (set) Token: 0x06001EC9 RID: 7881 RVA: 0x000D8640 File Offset: 0x000D7A40
		public override bool IsNullable
		{
			get
			{
				return this._isNullable;
			}
			set
			{
				this._isNullable = value;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001ECA RID: 7882 RVA: 0x000D8654 File Offset: 0x000D7A54
		// (set) Token: 0x06001ECB RID: 7883 RVA: 0x000D8668 File Offset: 0x000D7A68
		[ResCategory("DataCategory_Data")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[ResDescription("DbParameter_Offset")]
		public int Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidOffsetValue(value);
				}
				this._offset = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x000D8688 File Offset: 0x000D7A88
		// (set) Token: 0x06001ECD RID: 7885 RVA: 0x000D86B0 File Offset: 0x000D7AB0
		[ResDescription("DbParameter_Size")]
		[ResCategory("DataCategory_Data")]
		public override int Size
		{
			get
			{
				int num = this._size;
				if (num == 0)
				{
					num = this.ValueSize(this.Value);
				}
				return num;
			}
			set
			{
				if (this._size != value)
				{
					if (value < -1)
					{
						throw ADP.InvalidSizeValue(value);
					}
					this.PropertyChanging();
					this._size = value;
				}
			}
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000D86E0 File Offset: 0x000D7AE0
		private void ResetSize()
		{
			if (this._size != 0)
			{
				this.PropertyChanging();
				this._size = 0;
			}
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000D8704 File Offset: 0x000D7B04
		private bool ShouldSerializeSize()
		{
			return this._size != 0;
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x000D871C File Offset: 0x000D7B1C
		// (set) Token: 0x06001ED1 RID: 7889 RVA: 0x000D873C File Offset: 0x000D7B3C
		[ResDescription("DbParameter_SourceColumn")]
		[ResCategory("DataCategory_Update")]
		public override string SourceColumn
		{
			get
			{
				string sourceColumn = this._sourceColumn;
				if (sourceColumn == null)
				{
					return ADP.StrEmpty;
				}
				return sourceColumn;
			}
			set
			{
				this._sourceColumn = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000D8750 File Offset: 0x000D7B50
		// (set) Token: 0x06001ED3 RID: 7891 RVA: 0x000D8764 File Offset: 0x000D7B64
		public override bool SourceColumnNullMapping
		{
			get
			{
				return this._sourceColumnNullMapping;
			}
			set
			{
				this._sourceColumnNullMapping = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000D8778 File Offset: 0x000D7B78
		// (set) Token: 0x06001ED5 RID: 7893 RVA: 0x000D8798 File Offset: 0x000D7B98
		[ResDescription("DbParameter_SourceVersion")]
		[ResCategory("DataCategory_Update")]
		public override DataRowVersion SourceVersion
		{
			get
			{
				DataRowVersion sourceVersion = this._sourceVersion;
				if (sourceVersion == (DataRowVersion)0)
				{
					return DataRowVersion.Current;
				}
				return sourceVersion;
			}
			set
			{
				if (value <= DataRowVersion.Current)
				{
					if (value != DataRowVersion.Original && value != DataRowVersion.Current)
					{
						goto IL_32;
					}
				}
				else if (value != DataRowVersion.Proposed && value != DataRowVersion.Default)
				{
					goto IL_32;
				}
				this._sourceVersion = value;
				return;
				IL_32:
				throw ADP.InvalidDataRowVersion(value);
			}
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x000D87E0 File Offset: 0x000D7BE0
		private void CloneHelperCore(SqlParameter destination)
		{
			destination._value = this._value;
			destination._direction = this._direction;
			destination._size = this._size;
			destination._offset = this._offset;
			destination._sourceColumn = this._sourceColumn;
			destination._sourceVersion = this._sourceVersion;
			destination._sourceColumnNullMapping = this._sourceColumnNullMapping;
			destination._isNullable = this._isNullable;
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x000D8850 File Offset: 0x000D7C50
		internal void CopyTo(DbParameter destination)
		{
			ADP.CheckArgumentNull(destination, "destination");
			this.CloneHelper((SqlParameter)destination);
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000D8874 File Offset: 0x000D7C74
		internal object CompareExchangeParent(object value, object comparand)
		{
			object parent = this._parent;
			if (comparand == parent)
			{
				this._parent = value;
			}
			return parent;
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000D8894 File Offset: 0x000D7C94
		internal void ResetParent()
		{
			this._parent = null;
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x000D88A8 File Offset: 0x000D7CA8
		public override string ToString()
		{
			return this.ParameterName;
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000D88BC File Offset: 0x000D7CBC
		private byte ValuePrecisionCore(object value)
		{
			if (value is decimal)
			{
				return ((decimal)value).Precision;
			}
			return 0;
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x000D88E8 File Offset: 0x000D7CE8
		private byte ValueScaleCore(object value)
		{
			if (value is decimal)
			{
				return (byte)((decimal.GetBits((decimal)value)[3] & 16711680) >> 16);
			}
			return 0;
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x000D8918 File Offset: 0x000D7D18
		private int ValueSizeCore(object value)
		{
			if (!ADP.IsNull(value))
			{
				string text = value as string;
				if (text != null)
				{
					return text.Length;
				}
				byte[] array = value as byte[];
				if (array != null)
				{
					return array.Length;
				}
				char[] array2 = value as char[];
				if (array2 != null)
				{
					return array2.Length;
				}
				if (value is byte || value is char)
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x04001175 RID: 4469
		private MetaType _metaType;

		// Token: 0x04001176 RID: 4470
		private SqlCollation _collation;

		// Token: 0x04001177 RID: 4471
		private string _xmlSchemaCollectionDatabase;

		// Token: 0x04001178 RID: 4472
		private string _xmlSchemaCollectionOwningSchema;

		// Token: 0x04001179 RID: 4473
		private string _xmlSchemaCollectionName;

		// Token: 0x0400117A RID: 4474
		private string _udtTypeName;

		// Token: 0x0400117B RID: 4475
		private string _typeName;

		// Token: 0x0400117C RID: 4476
		private Type _udtType;

		// Token: 0x0400117D RID: 4477
		private Exception _udtLoadError;

		// Token: 0x0400117E RID: 4478
		private string _parameterName;

		// Token: 0x0400117F RID: 4479
		private byte _precision;

		// Token: 0x04001180 RID: 4480
		private byte _scale;

		// Token: 0x04001181 RID: 4481
		private bool _hasScale;

		// Token: 0x04001182 RID: 4482
		private MetaType _internalMetaType;

		// Token: 0x04001183 RID: 4483
		private SqlBuffer _sqlBufferReturnValue;

		// Token: 0x04001184 RID: 4484
		private INullable _valueAsINullable;

		// Token: 0x04001185 RID: 4485
		private bool _isSqlParameterSqlType;

		// Token: 0x04001186 RID: 4486
		private bool _isNull = true;

		// Token: 0x04001187 RID: 4487
		private bool _coercedValueIsSqlType;

		// Token: 0x04001188 RID: 4488
		private bool _coercedValueIsDataFeed;

		// Token: 0x04001189 RID: 4489
		private int _actualSize = -1;

		// Token: 0x0400118A RID: 4490
		private SqlCipherMetadata _columnEncryptionCipherMetadata;

		// Token: 0x0400118D RID: 4493
		private object _value;

		// Token: 0x0400118E RID: 4494
		private object _parent;

		// Token: 0x0400118F RID: 4495
		private ParameterDirection _direction;

		// Token: 0x04001190 RID: 4496
		private int _size;

		// Token: 0x04001191 RID: 4497
		private int _offset;

		// Token: 0x04001192 RID: 4498
		private string _sourceColumn;

		// Token: 0x04001193 RID: 4499
		private DataRowVersion _sourceVersion;

		// Token: 0x04001194 RID: 4500
		private bool _sourceColumnNullMapping;

		// Token: 0x04001195 RID: 4501
		private bool _isNullable;

		// Token: 0x04001196 RID: 4502
		private object _coercedValue;

		// Token: 0x020003D5 RID: 981
		internal sealed class SqlParameterConverter : ExpandableObjectConverter
		{
			// Token: 0x0600354B RID: 13643 RVA: 0x001459C0 File Offset: 0x00144DC0
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x0600354C RID: 13644 RVA: 0x001459EC File Offset: 0x00144DEC
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType && value is SqlParameter)
				{
					return this.ConvertToInstanceDescriptor(value as SqlParameter);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x0600354D RID: 13645 RVA: 0x00145A44 File Offset: 0x00144E44
			private InstanceDescriptor ConvertToInstanceDescriptor(SqlParameter p)
			{
				int num = 0;
				if (p.ShouldSerializeSqlDbType())
				{
					num |= 1;
				}
				if (p.ShouldSerializeSize())
				{
					num |= 2;
				}
				if (!ADP.IsEmpty(p.SourceColumn))
				{
					num |= 4;
				}
				if (p.Value != null)
				{
					num |= 8;
				}
				if (ParameterDirection.Input != p.Direction || p.IsNullable || p.ShouldSerializePrecision() || p.ShouldSerializeScale() || DataRowVersion.Current != p.SourceVersion)
				{
					num |= 16;
				}
				if (p.SourceColumnNullMapping || !ADP.IsEmpty(p.XmlSchemaCollectionDatabase) || !ADP.IsEmpty(p.XmlSchemaCollectionOwningSchema) || !ADP.IsEmpty(p.XmlSchemaCollectionName))
				{
					num |= 32;
				}
				Type[] types;
				object[] arguments;
				switch (num)
				{
				case 0:
				case 1:
					types = new Type[]
					{
						typeof(string),
						typeof(SqlDbType)
					};
					arguments = new object[]
					{
						p.ParameterName,
						p.SqlDbType
					};
					break;
				case 2:
				case 3:
					types = new Type[]
					{
						typeof(string),
						typeof(SqlDbType),
						typeof(int)
					};
					arguments = new object[]
					{
						p.ParameterName,
						p.SqlDbType,
						p.Size
					};
					break;
				case 4:
				case 5:
				case 6:
				case 7:
					types = new Type[]
					{
						typeof(string),
						typeof(SqlDbType),
						typeof(int),
						typeof(string)
					};
					arguments = new object[]
					{
						p.ParameterName,
						p.SqlDbType,
						p.Size,
						p.SourceColumn
					};
					break;
				case 8:
					types = new Type[]
					{
						typeof(string),
						typeof(object)
					};
					arguments = new object[]
					{
						p.ParameterName,
						p.Value
					};
					break;
				default:
					if ((32 & num) == 0)
					{
						types = new Type[]
						{
							typeof(string),
							typeof(SqlDbType),
							typeof(int),
							typeof(ParameterDirection),
							typeof(bool),
							typeof(byte),
							typeof(byte),
							typeof(string),
							typeof(DataRowVersion),
							typeof(object)
						};
						arguments = new object[]
						{
							p.ParameterName,
							p.SqlDbType,
							p.Size,
							p.Direction,
							p.IsNullable,
							p.PrecisionInternal,
							p.ScaleInternal,
							p.SourceColumn,
							p.SourceVersion,
							p.Value
						};
					}
					else
					{
						types = new Type[]
						{
							typeof(string),
							typeof(SqlDbType),
							typeof(int),
							typeof(ParameterDirection),
							typeof(byte),
							typeof(byte),
							typeof(string),
							typeof(DataRowVersion),
							typeof(bool),
							typeof(object),
							typeof(string),
							typeof(string),
							typeof(string)
						};
						arguments = new object[]
						{
							p.ParameterName,
							p.SqlDbType,
							p.Size,
							p.Direction,
							p.PrecisionInternal,
							p.ScaleInternal,
							p.SourceColumn,
							p.SourceVersion,
							p.SourceColumnNullMapping,
							p.Value,
							p.XmlSchemaCollectionDatabase,
							p.XmlSchemaCollectionOwningSchema,
							p.XmlSchemaCollectionName
						};
					}
					break;
				}
				ConstructorInfo constructor = typeof(SqlParameter).GetConstructor(types);
				return new InstanceDescriptor(constructor, arguments);
			}
		}
	}
}

using System;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000035 RID: 53
	internal class MetaData
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x000111A0 File Offset: 0x000101A0
		public static bool IsNumericType(string typename)
		{
			string text = typename.ToLower(CultureInfo.InvariantCulture);
			string key;
			switch (key = text)
			{
			case "int":
			case "integer":
			case "numeric":
			case "decimal":
			case "dec":
			case "fixed":
			case "tinyint":
			case "mediumint":
			case "bigint":
			case "real":
			case "double":
			case "float":
			case "serial":
			case "smallint":
				return true;
			}
			return false;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000112DC File Offset: 0x000102DC
		public static MySqlDbType NameToType(string typeName, bool unsigned, bool realAsFloat, MySqlConnection connection)
		{
			string key;
			switch (key = typeName.ToLower(CultureInfo.InvariantCulture))
			{
			case "char":
				return MySqlDbType.String;
			case "varchar":
				return MySqlDbType.VarChar;
			case "date":
				return MySqlDbType.Date;
			case "datetime":
				return MySqlDbType.Datetime;
			case "numeric":
			case "decimal":
			case "dec":
			case "fixed":
				if (connection.driver.Version.isAtLeast(5, 0, 3))
				{
					return MySqlDbType.NewDecimal;
				}
				return MySqlDbType.Decimal;
			case "year":
				return MySqlDbType.Year;
			case "time":
				return MySqlDbType.Time;
			case "timestamp":
				return MySqlDbType.Timestamp;
			case "set":
				return MySqlDbType.Set;
			case "enum":
				return MySqlDbType.Enum;
			case "bit":
				return MySqlDbType.Bit;
			case "tinyint":
				if (!unsigned)
				{
					return MySqlDbType.Byte;
				}
				return MySqlDbType.UByte;
			case "bool":
			case "boolean":
				return MySqlDbType.Byte;
			case "smallint":
				if (!unsigned)
				{
					return MySqlDbType.Int16;
				}
				return MySqlDbType.UInt16;
			case "mediumint":
				if (!unsigned)
				{
					return MySqlDbType.Int24;
				}
				return MySqlDbType.UInt24;
			case "int":
			case "integer":
				if (!unsigned)
				{
					return MySqlDbType.Int32;
				}
				return MySqlDbType.UInt32;
			case "serial":
				return MySqlDbType.UInt64;
			case "bigint":
				if (!unsigned)
				{
					return MySqlDbType.Int64;
				}
				return MySqlDbType.UInt64;
			case "float":
				return MySqlDbType.Float;
			case "double":
				return MySqlDbType.Double;
			case "real":
				if (!realAsFloat)
				{
					return MySqlDbType.Double;
				}
				return MySqlDbType.Float;
			case "text":
				return MySqlDbType.Text;
			case "blob":
				return MySqlDbType.Blob;
			case "longblob":
				return MySqlDbType.LongBlob;
			case "longtext":
				return MySqlDbType.LongText;
			case "mediumblob":
				return MySqlDbType.MediumBlob;
			case "mediumtext":
				return MySqlDbType.MediumText;
			case "tinyblob":
				return MySqlDbType.TinyBlob;
			case "tinytext":
				return MySqlDbType.TinyText;
			case "binary":
				return MySqlDbType.Binary;
			case "varbinary":
				return MySqlDbType.VarBinary;
			}
			throw new MySqlException("Unhandled type encountered");
		}
	}
}

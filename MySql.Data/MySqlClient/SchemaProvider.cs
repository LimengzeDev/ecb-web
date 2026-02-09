using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002D RID: 45
	internal class SchemaProvider
	{
		// Token: 0x0600022A RID: 554 RVA: 0x0000C071 File Offset: 0x0000B071
		public SchemaProvider(MySqlConnection connectionToUse)
		{
			this.connection = connectionToUse;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000C080 File Offset: 0x0000B080
		public virtual DataTable GetSchema(string collection, string[] restrictions)
		{
			if (this.connection.State != ConnectionState.Open)
			{
				throw new MySqlException("GetSchema can only be called on an open connection.");
			}
			collection = collection.ToLower(CultureInfo.CurrentCulture);
			DataTable schemaInternal = this.GetSchemaInternal(collection, restrictions);
			if (schemaInternal == null)
			{
				throw new MySqlException("Invalid collection name");
			}
			return schemaInternal;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000C0CC File Offset: 0x0000B0CC
		public virtual DataTable GetDatabases(string[] restrictions)
		{
			Regex regex = null;
			int num = int.Parse(this.connection.driver.Property("lower_case_table_names"));
			string text = "SHOW DATABASES";
			if (num == 0)
			{
				if (restrictions != null && restrictions.Length >= 1)
				{
					text = text + " LIKE '" + restrictions[0] + "'";
				}
			}
			else if (restrictions != null && restrictions.Length >= 1 && restrictions[0] != null)
			{
				regex = new Regex(restrictions[0], RegexOptions.IgnoreCase);
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(text, this.connection);
			DataTable dataTable = new DataTable();
			mySqlDataAdapter.Fill(dataTable);
			DataTable dataTable2 = new DataTable("Databases");
			dataTable2.Columns.Add("CATALOG_NAME", typeof(string));
			dataTable2.Columns.Add("SCHEMA_NAME", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (num == 0 || regex == null || regex.Match(dataRow[0].ToString()).Success)
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2[1] = dataRow[0];
					dataTable2.Rows.Add(dataRow2);
				}
			}
			return dataTable2;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000C230 File Offset: 0x0000B230
		public virtual DataTable GetTables(string[] restrictions)
		{
			DataTable dataTable = new DataTable("Tables");
			dataTable.Columns.Add("TABLE_CATALOG", typeof(string));
			dataTable.Columns.Add("TABLE_SCHEMA", typeof(string));
			dataTable.Columns.Add("TABLE_NAME", typeof(string));
			dataTable.Columns.Add("TABLE_TYPE", typeof(string));
			dataTable.Columns.Add("ENGINE", typeof(string));
			dataTable.Columns.Add("VERSION", typeof(long));
			dataTable.Columns.Add("ROW_FORMAT", typeof(string));
			dataTable.Columns.Add("TABLE_ROWS", typeof(long));
			dataTable.Columns.Add("AVG_ROW_LENGTH", typeof(long));
			dataTable.Columns.Add("DATA_LENGTH", typeof(long));
			dataTable.Columns.Add("MAX_DATA_LENGTH", typeof(long));
			dataTable.Columns.Add("INDEX_LENGTH", typeof(long));
			dataTable.Columns.Add("DATA_FREE", typeof(long));
			dataTable.Columns.Add("AUTO_INCREMENT", typeof(long));
			dataTable.Columns.Add("CREATE_TIME", typeof(DateTime));
			dataTable.Columns.Add("UPDATE_TIME", typeof(DateTime));
			dataTable.Columns.Add("CHECK_TIME", typeof(DateTime));
			dataTable.Columns.Add("TABLE_COLLATION", typeof(string));
			dataTable.Columns.Add("CHECKSUM", typeof(long));
			dataTable.Columns.Add("CREATE_OPTIONS", typeof(string));
			dataTable.Columns.Add("TABLE_COMMENT", typeof(string));
			string[] array = new string[4];
			if (restrictions != null && restrictions.Length >= 2)
			{
				array[0] = restrictions[1];
			}
			DataTable databases = this.GetDatabases(array);
			if (restrictions != null)
			{
				Array.Copy(restrictions, array, Math.Min(array.Length, restrictions.Length));
			}
			foreach (object obj in databases.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				array[1] = dataRow["SCHEMA_NAME"].ToString();
				this.FindTables(dataTable, array);
			}
			return dataTable;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000C51C File Offset: 0x0000B51C
		public virtual DataTable GetColumns(string[] restrictions)
		{
			DataTable dataTable = new DataTable("Columns");
			dataTable.Columns.Add("TABLE_CATALOG", typeof(string));
			dataTable.Columns.Add("TABLE_SCHEMA", typeof(string));
			dataTable.Columns.Add("TABLE_NAME", typeof(string));
			dataTable.Columns.Add("COLUMN_NAME", typeof(string));
			dataTable.Columns.Add("ORDINAL_POSITION", typeof(long));
			dataTable.Columns.Add("COLUMN_DEFAULT", typeof(string));
			dataTable.Columns.Add("IS_NULLABLE", typeof(string));
			dataTable.Columns.Add("DATA_TYPE", typeof(string));
			dataTable.Columns.Add("CHARACTER_MAXIMUM_LENGTH", typeof(long));
			dataTable.Columns.Add("CHARACTER_OCTET_LENGTH", typeof(long));
			dataTable.Columns.Add("NUMERIC_PRECISION", typeof(long));
			dataTable.Columns.Add("NUMERIC_SCALE", typeof(long));
			dataTable.Columns.Add("CHARACTER_SET_NAME", typeof(string));
			dataTable.Columns.Add("COLLATION_NAME", typeof(string));
			dataTable.Columns.Add("COLUMN_TYPE", typeof(string));
			dataTable.Columns.Add("COLUMN_KEY", typeof(string));
			dataTable.Columns.Add("EXTRA", typeof(string));
			dataTable.Columns.Add("PRIVILEGES", typeof(string));
			dataTable.Columns.Add("COLUMN_COMMENT", typeof(string));
			string columnRestriction = null;
			if (restrictions != null && restrictions.Length == 4)
			{
				columnRestriction = restrictions[3];
				restrictions[3] = null;
			}
			DataTable tables = this.GetTables(restrictions);
			foreach (object obj in tables.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.LoadTableColumns(dataTable, dataRow["TABLE_SCHEMA"].ToString(), dataRow["TABLE_NAME"].ToString(), columnRestriction);
			}
			return dataTable;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000C7C8 File Offset: 0x0000B7C8
		private void LoadTableColumns(DataTable dt, string schema, string tableName, string columnRestriction)
		{
			string cmdText = string.Format("SHOW FULL COLUMNS FROM `{0}`.`{1}`", schema, tableName);
			MySqlCommand mySqlCommand = new MySqlCommand(cmdText, this.connection);
			int num = 1;
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				while (mySqlDataReader.Read())
				{
					string @string = mySqlDataReader.GetString(0);
					if (columnRestriction == null || !(@string != columnRestriction))
					{
						DataRow dataRow = dt.NewRow();
						dataRow["TABLE_CATALOG"] = DBNull.Value;
						dataRow["TABLE_SCHEMA"] = schema;
						dataRow["TABLE_NAME"] = tableName;
						dataRow["COLUMN_NAME"] = @string;
						dataRow["ORDINAL_POSITION"] = num++;
						dataRow["COLUMN_DEFAULT"] = mySqlDataReader.GetValue(5);
						dataRow["IS_NULLABLE"] = mySqlDataReader.GetString(3);
						dataRow["DATA_TYPE"] = mySqlDataReader.GetString(1);
						dataRow["CHARACTER_MAXIMUM_LENGTH"] = DBNull.Value;
						dataRow["NUMERIC_PRECISION"] = DBNull.Value;
						dataRow["NUMERIC_SCALE"] = DBNull.Value;
						dataRow["CHARACTER_SET_NAME"] = mySqlDataReader.GetValue(2);
						dataRow["COLLATION_NAME"] = dataRow["CHARACTER_SET_NAME"];
						dataRow["COLUMN_TYPE"] = mySqlDataReader.GetString(1);
						dataRow["COLUMN_KEY"] = mySqlDataReader.GetString(4);
						dataRow["EXTRA"] = mySqlDataReader.GetString(6);
						dataRow["PRIVILEGES"] = mySqlDataReader.GetString(7);
						dataRow["COLUMN_COMMENT"] = mySqlDataReader.GetString(8);
						SchemaProvider.ParseColumnRow(dataRow);
						dt.Rows.Add(dataRow);
					}
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000C9AC File Offset: 0x0000B9AC
		private static void ParseColumnRow(DataRow row)
		{
			string text = row["CHARACTER_SET_NAME"].ToString();
			int num = text.IndexOf('_');
			if (num != -1)
			{
				row["CHARACTER_SET_NAME"] = text.Substring(0, num);
			}
			string text2 = row["DATA_TYPE"].ToString();
			num = text2.IndexOf('(');
			if (num == -1)
			{
				return;
			}
			row["DATA_TYPE"] = text2.Substring(0, num);
			int num2 = text2.IndexOf(')', num);
			string text3 = text2.Substring(num + 1, num2 - (num + 1));
			string a = row["DATA_TYPE"].ToString().ToLower();
			if (a == "char" || a == "varchar")
			{
				row["CHARACTER_MAXIMUM_LENGTH"] = text3;
				return;
			}
			string[] array = text3.Split(new char[]
			{
				','
			});
			row["NUMERIC_PRECISION"] = array[0];
			if (array.Length == 2)
			{
				row["NUMERIC_SCALE"] = array[1];
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000CAB8 File Offset: 0x0000BAB8
		public virtual DataTable GetIndexes(string[] restrictions)
		{
			DataTable dataTable = new DataTable("Indexes");
			dataTable.Columns.Add("INDEX_CATALOG", typeof(string));
			dataTable.Columns.Add("INDEX_SCHEMA", typeof(string));
			dataTable.Columns.Add("INDEX_NAME", typeof(string));
			dataTable.Columns.Add("TABLE_NAME", typeof(string));
			dataTable.Columns.Add("UNIQUE", typeof(bool));
			dataTable.Columns.Add("PRIMARY", typeof(bool));
			DataTable tables = this.GetTables(restrictions);
			foreach (object obj in tables.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string selectCommandText = string.Format("SHOW INDEX FROM `{0}`.`{1}`", dataRow["TABLE_SCHEMA"], dataRow["TABLE_NAME"]);
				MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(selectCommandText, this.connection);
				DataTable dataTable2 = new DataTable();
				mySqlDataAdapter.Fill(dataTable2);
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					long num = (long)dataRow2["SEQ_IN_INDEX"];
					if (num == 1L && (restrictions == null || restrictions.Length != 4 || restrictions[3] == null || dataRow2["KEY_NAME"].Equals(restrictions[3])))
					{
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3["INDEX_CATALOG"] = null;
						dataRow3["INDEX_SCHEMA"] = dataRow["TABLE_SCHEMA"];
						dataRow3["INDEX_NAME"] = dataRow2["KEY_NAME"];
						dataRow3["TABLE_NAME"] = dataRow2["TABLE"];
						dataRow3["UNIQUE"] = ((long)dataRow2["NON_UNIQUE"] == 0L);
						dataRow3["PRIMARY"] = dataRow2["KEY_NAME"].Equals("PRIMARY");
						dataTable.Rows.Add(dataRow3);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000CD70 File Offset: 0x0000BD70
		public virtual DataTable GetIndexColumns(string[] restrictions)
		{
			DataTable dataTable = new DataTable("IndexColumns");
			dataTable.Columns.Add("INDEX_CATALOG", typeof(string));
			dataTable.Columns.Add("INDEX_SCHEMA", typeof(string));
			dataTable.Columns.Add("INDEX_NAME", typeof(string));
			dataTable.Columns.Add("TABLE_NAME", typeof(string));
			dataTable.Columns.Add("COLUMN_NAME", typeof(string));
			dataTable.Columns.Add("ORDINAL_POSITION", typeof(int));
			DataTable tables = this.GetTables(restrictions);
			foreach (object obj in tables.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string cmdText = string.Format("SHOW INDEX FROM `{0}`.`{1}`", dataRow["TABLE_SCHEMA"], dataRow["TABLE_NAME"]);
				MySqlCommand mySqlCommand = new MySqlCommand(cmdText, this.connection);
				using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
				{
					while (mySqlDataReader.Read())
					{
						string @string = SchemaProvider.GetString(mySqlDataReader, mySqlDataReader.GetOrdinal("KEY_NAME"));
						string string2 = SchemaProvider.GetString(mySqlDataReader, mySqlDataReader.GetOrdinal("COLUMN_NAME"));
						if (restrictions == null || ((restrictions.Length != 4 || restrictions[3] == null || !(@string != restrictions[3])) && (restrictions.Length != 5 || restrictions[4] == null || !(string2 != restrictions[4]))))
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2["INDEX_CATALOG"] = null;
							dataRow2["INDEX_SCHEMA"] = dataRow["TABLE_SCHEMA"];
							dataRow2["INDEX_NAME"] = @string;
							dataRow2["TABLE_NAME"] = SchemaProvider.GetString(mySqlDataReader, mySqlDataReader.GetOrdinal("TABLE"));
							dataRow2["COLUMN_NAME"] = string2;
							dataRow2["ORDINAL_POSITION"] = mySqlDataReader.GetValue(mySqlDataReader.GetOrdinal("SEQ_IN_INDEX"));
							dataTable.Rows.Add(dataRow2);
						}
					}
				}
			}
			return dataTable;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000CFF4 File Offset: 0x0000BFF4
		public virtual DataTable GetForeignKeys(string[] restrictions, bool includeColumns)
		{
			DataTable dataTable = new DataTable("Foreign Keys");
			dataTable.Columns.Add("CONSTRAINT_CATALOG", typeof(string));
			dataTable.Columns.Add("CONSTRAINT_SCHEMA", typeof(string));
			dataTable.Columns.Add("CONSTRAINT_NAME", typeof(string));
			dataTable.Columns.Add("TABLE_CATALOG", typeof(string));
			dataTable.Columns.Add("TABLE_SCHEMA", typeof(string));
			dataTable.Columns.Add("TABLE_NAME", typeof(string));
			if (includeColumns)
			{
				dataTable.Columns.Add("COLUMN_NAME", typeof(string));
				dataTable.Columns.Add("ORDINAL_POSITION", typeof(int));
			}
			dataTable.Columns.Add("REFERENCED_TABLE_CATALOG", typeof(string));
			dataTable.Columns.Add("REFERENCED_TABLE_SCHEMA", typeof(string));
			dataTable.Columns.Add("REFERENCED_TABLE_NAME", typeof(string));
			if (includeColumns)
			{
				dataTable.Columns.Add("REFERENCED_COLUMN_NAME", typeof(string));
			}
			string filterName = null;
			if (restrictions != null && restrictions.Length >= 4)
			{
				filterName = restrictions[3];
				restrictions[3] = null;
			}
			DataTable tables = this.GetTables(restrictions);
			foreach (object obj in tables.Rows)
			{
				DataRow tableToParse = (DataRow)obj;
				this.GetForeignKeysOnTable(dataTable, tableToParse, filterName, includeColumns);
			}
			return dataTable;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D1C8 File Offset: 0x0000C1C8
		private string GetSqlMode()
		{
			MySqlCommand mySqlCommand = new MySqlCommand("SELECT @@SQL_MODE", this.connection);
			return mySqlCommand.ExecuteScalar().ToString();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D1F4 File Offset: 0x0000C1F4
		private void GetForeignKeysOnTable(DataTable fkTable, DataRow tableToParse, string filterName, bool includeColumns)
		{
			string sqlMode = this.GetSqlMode();
			if (filterName != null)
			{
				filterName = filterName.ToLower(CultureInfo.InvariantCulture);
			}
			string cmdText = string.Format("SHOW CREATE TABLE `{0}`.`{1}`", tableToParse["TABLE_SCHEMA"], tableToParse["TABLE_NAME"]);
			string input = null;
			MySqlCommand mySqlCommand = new MySqlCommand(cmdText, this.connection);
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				mySqlDataReader.Read();
				string @string = mySqlDataReader.GetString(1);
				input = @string.ToLower(CultureInfo.InvariantCulture);
			}
			SqlTokenizer sqlTokenizer = new SqlTokenizer(input);
			sqlTokenizer.AnsiQuotes = (sqlMode.IndexOf("ANSI_QUOTES") != -1);
			sqlTokenizer.BackslashEscapes = (sqlMode.IndexOf("NO_BACKSLASH_ESCAPES") != -1);
			for (;;)
			{
				string text = sqlTokenizer.NextToken();
				while (text != null && (text != "constraint" || sqlTokenizer.Quoted))
				{
					text = sqlTokenizer.NextToken();
				}
				if (text == null)
				{
					break;
				}
				this.ParseConstraint(fkTable, tableToParse, sqlTokenizer, includeColumns);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D308 File Offset: 0x0000C308
		private void ParseConstraint(DataTable fkTable, DataRow table, SqlTokenizer tokenizer, bool includeColumns)
		{
			string value = tokenizer.NextToken();
			DataRow dataRow = fkTable.NewRow();
			string a = tokenizer.NextToken();
			if (a != "foreign" || tokenizer.Quoted)
			{
				return;
			}
			tokenizer.NextToken();
			tokenizer.NextToken();
			dataRow["CONSTRAINT_CATALOG"] = table["TABLE_CATALOG"];
			dataRow["CONSTRAINT_SCHEMA"] = table["TABLE_SCHEMA"];
			dataRow["TABLE_CATALOG"] = table["TABLE_CATALOG"];
			dataRow["TABLE_SCHEMA"] = table["TABLE_SCHEMA"];
			dataRow["TABLE_NAME"] = table["TABLE_NAME"];
			dataRow["REFERENCED_TABLE_CATALOG"] = null;
			dataRow["CONSTRAINT_NAME"] = value;
			ArrayList srcColumns = includeColumns ? this.ParseColumns(tokenizer) : null;
			while (a != "references" || tokenizer.Quoted)
			{
				a = tokenizer.NextToken();
			}
			string value2 = tokenizer.NextToken();
			string text = tokenizer.NextToken();
			if (text.StartsWith("."))
			{
				dataRow["REFERENCED_TABLE_SCHEMA"] = value2;
				dataRow["REFERENCED_TABLE_NAME"] = text.Substring(1);
				tokenizer.NextToken();
			}
			else
			{
				dataRow["REFERENCED_TABLE_SCHEMA"] = table["TABLE_SCHEMA"];
				dataRow["REFERENCED_TABLE_NAME"] = value2;
			}
			ArrayList targetColumns = includeColumns ? this.ParseColumns(tokenizer) : null;
			if (includeColumns)
			{
				this.ProcessColumns(fkTable, dataRow, srcColumns, targetColumns);
				return;
			}
			fkTable.Rows.Add(dataRow);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D498 File Offset: 0x0000C498
		private ArrayList ParseColumns(SqlTokenizer tokenizer)
		{
			ArrayList arrayList = new ArrayList();
			string text = tokenizer.NextToken();
			while (text != ")")
			{
				if (text != ",")
				{
					arrayList.Add(text);
				}
				text = tokenizer.NextToken();
			}
			return arrayList;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000D4E0 File Offset: 0x0000C4E0
		private void ProcessColumns(DataTable fkTable, DataRow row, ArrayList srcColumns, ArrayList targetColumns)
		{
			for (int i = 0; i < srcColumns.Count; i++)
			{
				DataRow dataRow = fkTable.NewRow();
				dataRow.ItemArray = row.ItemArray;
				dataRow["COLUMN_NAME"] = (string)srcColumns[i];
				dataRow["ORDINAL_POSITION"] = i;
				dataRow["REFERENCED_COLUMN_NAME"] = (string)targetColumns[i];
				fkTable.Rows.Add(dataRow);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000D560 File Offset: 0x0000C560
		public virtual DataTable GetUsers(string[] restrictions)
		{
			StringBuilder stringBuilder = new StringBuilder("SELECT Host, User FROM mysql.user");
			if (restrictions != null && restrictions.Length > 0)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " WHERE User LIKE '{0}'", new object[]
				{
					restrictions[0]
				});
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(stringBuilder.ToString(), this.connection);
			DataTable dataTable = new DataTable();
			mySqlDataAdapter.Fill(dataTable);
			dataTable.TableName = "Users";
			dataTable.Columns[0].ColumnName = "HOST";
			dataTable.Columns[1].ColumnName = "USERNAME";
			return dataTable;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000D5F8 File Offset: 0x0000C5F8
		protected virtual DataTable GetCollections()
		{
			object[][] data = new object[][]
			{
				new object[]
				{
					"MetaDataCollections",
					0,
					0
				},
				new object[]
				{
					"DataSourceInformation",
					0,
					0
				},
				new object[]
				{
					"DataTypes",
					0,
					0
				},
				new object[]
				{
					"Restrictions",
					0,
					0
				},
				new object[]
				{
					"ReservedWords",
					0,
					0
				},
				new object[]
				{
					"Databases",
					1,
					1
				},
				new object[]
				{
					"Tables",
					4,
					2
				},
				new object[]
				{
					"Columns",
					4,
					4
				},
				new object[]
				{
					"Users",
					1,
					1
				},
				new object[]
				{
					"Foreign Keys",
					4,
					3
				},
				new object[]
				{
					"IndexColumns",
					5,
					4
				},
				new object[]
				{
					"Indexes",
					4,
					3
				}
			};
			DataTable dataTable = new DataTable("MetaDataCollections");
			dataTable.Columns.Add(new DataColumn("CollectionName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("NumberOfRestriction", typeof(int)));
			dataTable.Columns.Add(new DataColumn("NumberOfIdentifierParts", typeof(int)));
			SchemaProvider.FillTable(dataTable, data);
			return dataTable;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000D878 File Offset: 0x0000C878
		private DataTable GetDataSourceInformation()
		{
			DataTable dataTable = new DataTable("DataSourceInformation");
			dataTable.Columns.Add("CompositeIdentifierSeparatorPattern", typeof(string));
			dataTable.Columns.Add("DataSourceProductName", typeof(string));
			dataTable.Columns.Add("DataSourceProductVersion", typeof(string));
			dataTable.Columns.Add("DataSourceProductVersionNormalized", typeof(string));
			dataTable.Columns.Add("GroupByBehavior", typeof(GroupByBehavior));
			dataTable.Columns.Add("IdentifierPattern", typeof(string));
			dataTable.Columns.Add("IdentifierCase", typeof(IdentifierCase));
			dataTable.Columns.Add("OrderByColumnsInSelect", typeof(bool));
			dataTable.Columns.Add("ParameterMarkerFormat", typeof(string));
			dataTable.Columns.Add("ParameterMarkerPattern", typeof(string));
			dataTable.Columns.Add("ParameterNameMaxLength", typeof(int));
			dataTable.Columns.Add("ParameterNamePattern", typeof(string));
			dataTable.Columns.Add("QuotedIdentifierPattern", typeof(string));
			dataTable.Columns.Add("QuotedIdentifierCase", typeof(IdentifierCase));
			dataTable.Columns.Add("StatementSeparatorPattern", typeof(string));
			dataTable.Columns.Add("StringLiteralPattern", typeof(string));
			dataTable.Columns.Add("SupportedJoinOperators", typeof(SupportedJoinOperators));
			DBVersion version = this.connection.driver.Version;
			string value = string.Format("{0:0}.{1:0}.{2:0}", version.Major, version.Minor, version.Build);
			DataRow dataRow = dataTable.NewRow();
			dataRow["CompositeIdentifierSeparatorPattern"] = "\\.";
			dataRow["DataSourceProductName"] = "MySQL";
			dataRow["DataSourceProductVersion"] = this.connection.ServerVersion;
			dataRow["DataSourceProductVersionNormalized"] = value;
			dataRow["GroupByBehavior"] = GroupByBehavior.Unrelated;
			dataRow["IdentifierPattern"] = "(^\\`\\p{Lo}\\p{Lu}\\p{Ll}_@#][\\p{Lo}\\p{Lu}\\p{Ll}\\p{Nd}@$#_]*$)|(^\\`[^\\`\\0]|\\`\\`+\\`$)|(^\\\" + [^\\\"\\0]|\\\"\\\"+\\\"$)";
			dataRow["IdentifierCase"] = IdentifierCase.Insensitive;
			dataRow["OrderByColumnsInSelect"] = false;
			dataRow["ParameterMarkerFormat"] = "{0}";
			dataRow["ParameterMarkerPattern"] = string.Format("({0}[A-Za-z0-9_$#]*)", this.connection.Settings.UseOldSyntax ? "@" : "?");
			dataRow["ParameterNameMaxLength"] = 128;
			dataRow["ParameterNamePattern"] = "^[\\p{Lo}\\p{Lu}\\p{Ll}\\p{Lm}_@#][\\p{Lo}\\p{Lu}\\p{Ll}\\p{Lm}\\p{Nd}\\uff3f_@#\\$]*(?=\\s+|$)";
			dataRow["QuotedIdentifierPattern"] = "(([^\\`]|\\`\\`)*)";
			dataRow["QuotedIdentifierCase"] = IdentifierCase.Sensitive;
			dataRow["StatementSeparatorPattern"] = ";";
			dataRow["StringLiteralPattern"] = "'(([^']|'')*)'";
			dataRow["SupportedJoinOperators"] = 15;
			dataTable.Rows.Add(dataRow);
			return dataTable;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000DBF0 File Offset: 0x0000CBF0
		private static DataTable GetDataTypes()
		{
			DataTable dataTable = new DataTable("DataTypes");
			dataTable.Columns.Add(new DataColumn("TypeName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ProviderDbType", typeof(int)));
			dataTable.Columns.Add(new DataColumn("ColumnSize", typeof(long)));
			dataTable.Columns.Add(new DataColumn("CreateFormat", typeof(string)));
			dataTable.Columns.Add(new DataColumn("CreateParameters", typeof(string)));
			dataTable.Columns.Add(new DataColumn("DataType", typeof(string)));
			dataTable.Columns.Add(new DataColumn("IsAutoincrementable", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsBestMatch", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsCaseSensitive", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsFixedLength", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsFixedPrecisionScale", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsLong", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsNullable", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsSearchable", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsSearchableWithLike", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsUnsigned", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("MaximumScale", typeof(short)));
			dataTable.Columns.Add(new DataColumn("MinimumScale", typeof(short)));
			dataTable.Columns.Add(new DataColumn("IsConcurrencyType", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("IsLiteralsSupported", typeof(bool)));
			dataTable.Columns.Add(new DataColumn("LiteralPrefix", typeof(string)));
			dataTable.Columns.Add(new DataColumn("LiteralSuffix", typeof(string)));
			dataTable.Columns.Add(new DataColumn("NativeDataType", typeof(string)));
			MySqlBit.SetDSInfo(dataTable);
			MySqlBinary.SetDSInfo(dataTable);
			MySqlDateTime.SetDSInfo(dataTable);
			MySqlTimeSpan.SetDSInfo(dataTable);
			MySqlString.SetDSInfo(dataTable);
			MySqlDouble.SetDSInfo(dataTable);
			MySqlSingle.SetDSInfo(dataTable);
			MySqlByte.SetDSInfo(dataTable);
			MySqlInt16.SetDSInfo(dataTable);
			MySqlInt32.SetDSInfo(dataTable);
			MySqlInt64.SetDSInfo(dataTable);
			MySqlDecimal.SetDSInfo(dataTable);
			MySqlUByte.SetDSInfo(dataTable);
			MySqlUInt16.SetDSInfo(dataTable);
			MySqlUInt32.SetDSInfo(dataTable);
			MySqlUInt64.SetDSInfo(dataTable);
			return dataTable;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000DF34 File Offset: 0x0000CF34
		protected virtual DataTable GetRestrictions()
		{
			object[][] data = new object[][]
			{
				new object[]
				{
					"Users",
					"Name",
					"",
					0
				},
				new object[]
				{
					"Databases",
					"Name",
					"",
					0
				},
				new object[]
				{
					"Tables",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Tables",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Tables",
					"Table",
					"",
					2
				},
				new object[]
				{
					"Tables",
					"TableType",
					"",
					3
				},
				new object[]
				{
					"Columns",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Columns",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Columns",
					"Table",
					"",
					2
				},
				new object[]
				{
					"Columns",
					"Column",
					"",
					3
				},
				new object[]
				{
					"Indexes",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Indexes",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Indexes",
					"Table",
					"",
					2
				},
				new object[]
				{
					"Indexes",
					"Name",
					"",
					3
				},
				new object[]
				{
					"IndexColumns",
					"Database",
					"",
					0
				},
				new object[]
				{
					"IndexColumns",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"IndexColumns",
					"Table",
					"",
					2
				},
				new object[]
				{
					"IndexColumns",
					"ConstraintName",
					"",
					3
				},
				new object[]
				{
					"IndexColumns",
					"Column",
					"",
					4
				},
				new object[]
				{
					"Foreign Keys",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Foreign Keys",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Foreign Keys",
					"Table",
					"",
					2
				},
				new object[]
				{
					"Foreign Keys",
					"Constraint Name",
					"",
					3
				},
				new object[]
				{
					"Foreign Key Columns",
					"Catalog",
					"",
					0
				},
				new object[]
				{
					"Foreign Key Columns",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Foreign Key Columns",
					"Table",
					"",
					2
				},
				new object[]
				{
					"Foreign Key Columns",
					"Constraint Name",
					"",
					3
				}
			};
			DataTable dataTable = new DataTable("Restrictions");
			dataTable.Columns.Add(new DataColumn("CollectionName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("RestrictionName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("RestrictionDefault", typeof(string)));
			dataTable.Columns.Add(new DataColumn("RestrictionNumber", typeof(int)));
			SchemaProvider.FillTable(dataTable, data);
			return dataTable;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000E52C File Offset: 0x0000D52C
		private static DataTable GetReservedWords()
		{
			DataTable dataTable = new DataTable("ReservedWords");
			dataTable.Columns.Add(new DataColumn("Reserved Word", typeof(string)));
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MySql.Data.MySqlClient.Properties.ReservedWords.txt");
			StreamReader streamReader = new StreamReader(manifestResourceStream);
			for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
			{
				string[] array = text.Split(new char[]
				{
					' '
				});
				foreach (string value in array)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = value;
					dataTable.Rows.Add(dataRow);
				}
			}
			streamReader.Close();
			manifestResourceStream.Close();
			return dataTable;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000E5F0 File Offset: 0x0000D5F0
		protected static void FillTable(DataTable dt, object[][] data)
		{
			foreach (object[] array in data)
			{
				DataRow dataRow = dt.NewRow();
				for (int j = 0; j < array.Length; j++)
				{
					dataRow[j] = array[j];
				}
				dt.Rows.Add(dataRow);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000E644 File Offset: 0x0000D644
		private void FindTables(DataTable schemaTable, string[] restrictions)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SHOW TABLE STATUS FROM `{0}`", new object[]
			{
				restrictions[1]
			});
			if (restrictions != null && restrictions.Length >= 3 && restrictions[2] != null)
			{
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, " LIKE '{0}'", new object[]
				{
					restrictions[2]
				});
			}
			stringBuilder.Append(stringBuilder2.ToString());
			string value = (restrictions[1].ToLower() == "information_schema") ? "SYSTEM VIEW" : "BASE TABLE";
			MySqlCommand mySqlCommand = new MySqlCommand(stringBuilder.ToString(), this.connection);
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				while (mySqlDataReader.Read())
				{
					DataRow dataRow = schemaTable.NewRow();
					dataRow["TABLE_CATALOG"] = null;
					dataRow["TABLE_SCHEMA"] = restrictions[1];
					dataRow["TABLE_NAME"] = mySqlDataReader.GetString(0);
					dataRow["TABLE_TYPE"] = value;
					dataRow["ENGINE"] = SchemaProvider.GetString(mySqlDataReader, 1);
					dataRow["VERSION"] = mySqlDataReader.GetValue(2);
					dataRow["ROW_FORMAT"] = SchemaProvider.GetString(mySqlDataReader, 3);
					dataRow["TABLE_ROWS"] = mySqlDataReader.GetValue(4);
					dataRow["AVG_ROW_LENGTH"] = mySqlDataReader.GetValue(5);
					dataRow["DATA_LENGTH"] = mySqlDataReader.GetValue(6);
					dataRow["MAX_DATA_LENGTH"] = mySqlDataReader.GetValue(7);
					dataRow["INDEX_LENGTH"] = mySqlDataReader.GetValue(8);
					dataRow["DATA_FREE"] = mySqlDataReader.GetValue(9);
					dataRow["AUTO_INCREMENT"] = mySqlDataReader.GetValue(10);
					dataRow["CREATE_TIME"] = mySqlDataReader.GetValue(11);
					dataRow["UPDATE_TIME"] = mySqlDataReader.GetValue(12);
					dataRow["CHECK_TIME"] = mySqlDataReader.GetValue(13);
					dataRow["TABLE_COLLATION"] = SchemaProvider.GetString(mySqlDataReader, 14);
					dataRow["CHECKSUM"] = mySqlDataReader.GetValue(15);
					dataRow["CREATE_OPTIONS"] = SchemaProvider.GetString(mySqlDataReader, 16);
					dataRow["TABLE_COMMENT"] = SchemaProvider.GetString(mySqlDataReader, 17);
					schemaTable.Rows.Add(dataRow);
				}
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000E8E4 File Offset: 0x0000D8E4
		private static string GetString(MySqlDataReader reader, int index)
		{
			if (reader.IsDBNull(index))
			{
				return null;
			}
			return reader.GetString(index);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000E8F8 File Offset: 0x0000D8F8
		protected virtual DataTable GetSchemaInternal(string collection, string[] restrictions)
		{
			switch (collection)
			{
			case "metadatacollections":
				return this.GetCollections();
			case "datasourceinformation":
				return this.GetDataSourceInformation();
			case "datatypes":
				return SchemaProvider.GetDataTypes();
			case "restrictions":
				return this.GetRestrictions();
			case "reservedwords":
				return SchemaProvider.GetReservedWords();
			case "users":
				return this.GetUsers(restrictions);
			case "databases":
				return this.GetDatabases(restrictions);
			}
			if (restrictions == null)
			{
				restrictions = new string[2];
			}
			if (this.connection != null && this.connection.Database != null && this.connection.Database.Length > 0 && restrictions.Length > 1 && restrictions[1] == null)
			{
				restrictions[1] = this.connection.Database;
			}
			if (collection != null)
			{
				if (collection == "tables")
				{
					return this.GetTables(restrictions);
				}
				if (collection == "columns")
				{
					return this.GetColumns(restrictions);
				}
				if (collection == "indexes")
				{
					return this.GetIndexes(restrictions);
				}
				if (collection == "indexcolumns")
				{
					return this.GetIndexColumns(restrictions);
				}
				if (collection == "foreign keys")
				{
					return this.GetForeignKeys(restrictions, false);
				}
				if (collection == "foreign key columns")
				{
					return this.GetForeignKeys(restrictions, true);
				}
			}
			return null;
		}

		// Token: 0x040001D8 RID: 472
		protected MySqlConnection connection;

		// Token: 0x040001D9 RID: 473
		public static string MetaCollection = "MetaDataCollections";
	}
}

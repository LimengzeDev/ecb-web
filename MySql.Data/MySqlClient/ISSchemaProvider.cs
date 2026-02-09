using System;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.Text;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002E RID: 46
	internal class ISSchemaProvider : SchemaProvider
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0000EAC0 File Offset: 0x0000DAC0
		public ISSchemaProvider(MySqlConnection connection) : base(connection)
		{
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000EACC File Offset: 0x0000DACC
		protected override DataTable GetCollections()
		{
			DataTable collections = base.GetCollections();
			object[][] data = new object[][]
			{
				new object[]
				{
					"Views",
					2,
					3
				},
				new object[]
				{
					"ViewColumns",
					3,
					4
				},
				new object[]
				{
					"Procedure Parameters",
					5,
					1
				},
				new object[]
				{
					"Procedures",
					4,
					3
				},
				new object[]
				{
					"Triggers",
					2,
					4
				}
			};
			SchemaProvider.FillTable(collections, data);
			return collections;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000EBC0 File Offset: 0x0000DBC0
		protected override DataTable GetRestrictions()
		{
			DataTable restrictions = base.GetRestrictions();
			object[][] data = new object[][]
			{
				new object[]
				{
					"Procedure Parameters",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Procedure Parameters",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Procedure Parameters",
					"Name",
					"",
					2
				},
				new object[]
				{
					"Procedure Parameters",
					"Type",
					"",
					3
				},
				new object[]
				{
					"Procedure Parameters",
					"Parameter",
					"",
					4
				},
				new object[]
				{
					"Procedures",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Procedures",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Procedures",
					"Name",
					"",
					2
				},
				new object[]
				{
					"Procedures",
					"Type",
					"",
					3
				},
				new object[]
				{
					"Views",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Views",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Views",
					"Table",
					"",
					2
				},
				new object[]
				{
					"ViewColumns",
					"Database",
					"",
					0
				},
				new object[]
				{
					"ViewColumns",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"ViewColumns",
					"Table",
					"",
					2
				},
				new object[]
				{
					"ViewColumns",
					"Column",
					"",
					3
				},
				new object[]
				{
					"Triggers",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Triggers",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Triggers",
					"Name",
					"",
					2
				},
				new object[]
				{
					"Triggers",
					"EventObjectTable",
					"",
					3
				}
			};
			SchemaProvider.FillTable(restrictions, data);
			return restrictions;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000EFD4 File Offset: 0x0000DFD4
		public override DataTable GetDatabases(string[] restrictions)
		{
			DataTable dataTable = this.Query("SCHEMATA", "", new string[]
			{
				"SCHEMA_NAME"
			}, restrictions);
			dataTable.Columns[1].ColumnName = "database_name";
			dataTable.TableName = "Databases";
			return dataTable;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000F028 File Offset: 0x0000E028
		public override DataTable GetTables(string[] restrictions)
		{
			DataTable dataTable = this.Query("TABLES", "TABLE_TYPE != 'VIEW'", new string[]
			{
				"TABLE_CATALOG",
				"TABLE_SCHEMA",
				"TABLE_NAME",
				"TABLE_TYPE"
			}, restrictions);
			dataTable.TableName = "Tables";
			return dataTable;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000F07C File Offset: 0x0000E07C
		public override DataTable GetColumns(string[] restrictions)
		{
			DataTable dataTable = this.Query("COLUMNS", null, new string[]
			{
				"TABLE_CATALOG",
				"TABLE_SCHEMA",
				"TABLE_NAME",
				"COLUMN_NAME"
			}, restrictions);
			dataTable.Columns.Remove("CHARACTER_OCTET_LENGTH");
			dataTable.TableName = "Columns";
			return dataTable;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000F0DC File Offset: 0x0000E0DC
		private DataTable GetViews(string[] restrictions)
		{
			DataTable dataTable = this.Query("VIEWS", null, new string[]
			{
				"TABLE_CATALOG",
				"TABLE_SCHEMA",
				"TABLE_NAME"
			}, restrictions);
			dataTable.TableName = "Views";
			return dataTable;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000F124 File Offset: 0x0000E124
		private DataTable GetViewColumns(string[] restrictions)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder("SELECT C.* FROM information_schema.columns C");
			stringBuilder2.Append(" JOIN information_schema.views V ");
			stringBuilder2.Append("ON C.table_schema=V.table_schema AND C.table_name=V.table_name ");
			if (restrictions != null && restrictions.Length >= 2 && restrictions[1] != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "C.table_schema='{0}' ", new object[]
				{
					restrictions[1]
				});
			}
			if (restrictions != null && restrictions.Length >= 3 && restrictions[2] != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("AND ");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "C.table_name='{0}' ", new object[]
				{
					restrictions[2]
				});
			}
			if (restrictions != null && restrictions.Length == 4 && restrictions[3] != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("AND ");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "C.column_name='{0}' ", new object[]
				{
					restrictions[3]
				});
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, " WHERE {0}", new object[]
				{
					stringBuilder
				});
			}
			DataTable table = this.GetTable(stringBuilder2.ToString());
			table.TableName = "ViewColumns";
			table.Columns[0].ColumnName = "VIEW_CATALOG";
			table.Columns[1].ColumnName = "VIEW_SCHEMA";
			table.Columns[2].ColumnName = "VIEW_NAME";
			return table;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000F298 File Offset: 0x0000E298
		private DataTable GetTriggers(string[] restrictions)
		{
			DataTable dataTable = this.Query("TRIGGERS", null, new string[]
			{
				"TRIGGER_CATALOG",
				"TRIGGER_SCHEMA",
				"EVENT_OBJECT_TABLE",
				"TRIGGER_NAME"
			}, restrictions);
			dataTable.TableName = "Triggers";
			return dataTable;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000F2E8 File Offset: 0x0000E2E8
		private DataTable GetProcedures(string[] restrictions)
		{
			DataTable dataTable = this.Query("ROUTINES", null, new string[]
			{
				"ROUTINE_CATALOG",
				"ROUTINE_SCHEMA",
				"ROUTINE_NAME",
				"ROUTINE_TYPE"
			}, restrictions);
			dataTable.TableName = "Procedures";
			return dataTable;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000F338 File Offset: 0x0000E338
		public virtual DataTable GetProcedureParameters(string[] restrictions, DataTable routines)
		{
			DataTable dataTable = new DataTable("Procedure Parameters");
			dataTable.Columns.Add("ROUTINE_CATALOG", typeof(string));
			dataTable.Columns.Add("ROUTINE_SCHEMA", typeof(string));
			dataTable.Columns.Add("ROUTINE_NAME", typeof(string));
			dataTable.Columns.Add("ROUTINE_TYPE", typeof(string));
			dataTable.Columns.Add("PARAMETER_NAME", typeof(string));
			dataTable.Columns.Add("ORDINAL_POSITION", typeof(int));
			dataTable.Columns.Add("PARAMETER_MODE", typeof(string));
			dataTable.Columns.Add("IS_RESULT", typeof(string));
			dataTable.Columns.Add("DATA_TYPE", typeof(string));
			dataTable.Columns.Add("FLAGS", typeof(string));
			dataTable.Columns.Add("CHARACTER_SET", typeof(string));
			dataTable.Columns.Add("CHARACTER_MAXIMUM_LENGTH", typeof(int));
			dataTable.Columns.Add("CHARACTER_OCTET_LENGTH", typeof(int));
			dataTable.Columns.Add("NUMERIC_PRECISION", typeof(byte));
			dataTable.Columns.Add("NUMERIC_SCALE", typeof(int));
			this.GetParametersFromShowCreate(dataTable, restrictions, routines);
			return dataTable;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000F4F0 File Offset: 0x0000E4F0
		protected override DataTable GetSchemaInternal(string collection, string[] restrictions)
		{
			DataTable schemaInternal = base.GetSchemaInternal(collection, restrictions);
			if (schemaInternal != null)
			{
				return schemaInternal;
			}
			if (collection != null)
			{
				if (collection == "views")
				{
					return this.GetViews(restrictions);
				}
				if (collection == "procedures")
				{
					return this.GetProcedures(restrictions);
				}
				if (collection == "procedure parameters")
				{
					return this.GetProcedureParameters(restrictions, null);
				}
				if (collection == "triggers")
				{
					return this.GetTriggers(restrictions);
				}
				if (collection == "viewcolumns")
				{
					return this.GetViewColumns(restrictions);
				}
			}
			return null;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000F580 File Offset: 0x0000E580
		private DataTable Query(string table_name, string initial_where, string[] keys, string[] values)
		{
			StringBuilder stringBuilder = new StringBuilder(initial_where);
			StringBuilder stringBuilder2 = new StringBuilder("SELECT * FROM INFORMATION_SCHEMA.");
			stringBuilder2.Append(table_name);
			if (values != null)
			{
				int num = 0;
				while (num < keys.Length && num < values.Length)
				{
					if (values[num] != null && !(values[num] == string.Empty))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(" AND ");
						}
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}='{1}'", new object[]
						{
							keys[num],
							values[num]
						});
					}
					num++;
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, " WHERE {0}", new object[]
				{
					stringBuilder
				});
			}
			return this.GetTable(stringBuilder2.ToString());
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000F648 File Offset: 0x0000E648
		private DataTable GetTable(string sql)
		{
			DataTable dataTable = new DataTable();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(sql, this.connection);
			mySqlDataAdapter.Fill(dataTable);
			return dataTable;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000F674 File Offset: 0x0000E674
		internal void GetParametersFromShowCreate(DataTable parametersTable, string[] restrictions, DataTable routines)
		{
			if (routines == null)
			{
				routines = this.GetSchema("procedures", restrictions);
			}
			MySqlCommand mySqlCommand = this.connection.CreateCommand();
			MySqlDataReader mySqlDataReader = null;
			foreach (object obj in routines.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string commandText = string.Format("SHOW CREATE {0} `{1}`.`{2}`", dataRow["ROUTINE_TYPE"], dataRow["ROUTINE_SCHEMA"], dataRow["ROUTINE_NAME"]);
				mySqlCommand.CommandText = commandText;
				try
				{
					string nameToRestrict = null;
					if (restrictions != null && restrictions.Length == 5 && restrictions[4] != null)
					{
						nameToRestrict = restrictions[4];
					}
					mySqlDataReader = mySqlCommand.ExecuteReader();
					mySqlDataReader.Read();
					this.ParseProcedureBody(parametersTable, mySqlDataReader.GetString(2), dataRow, nameToRestrict);
				}
				catch (SqlNullValueException innerException)
				{
					throw new InvalidOperationException(Resources.UnableToRetrieveSProcData, innerException);
				}
				finally
				{
					if (mySqlDataReader != null)
					{
						mySqlDataReader.Close();
					}
				}
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000F790 File Offset: 0x0000E790
		private void ParseProcedureBody(DataTable parametersTable, string body, DataRow row, string nameToRestrict)
		{
			string text = row["SQL_MODE"].ToString();
			int num = 1;
			SqlTokenizer sqlTokenizer = new SqlTokenizer(body);
			sqlTokenizer.AnsiQuotes = (text.IndexOf("ANSI_QUOTES") != -1);
			sqlTokenizer.BackslashEscapes = (text.IndexOf("NO_BACKSLASH_ESCAPES") == -1);
			string text2 = sqlTokenizer.NextToken();
			while (text2 != "(")
			{
				text2 = sqlTokenizer.NextToken();
			}
			while (text2 != ")")
			{
				text2 = sqlTokenizer.NextToken();
				if (text2 == ")")
				{
					break;
				}
				DataRow dataRow = parametersTable.NewRow();
				ISSchemaProvider.InitParameterRow(row, dataRow);
				dataRow["ORDINAL_POSITION"] = num++;
				string arg = text2;
				if (!sqlTokenizer.Quoted)
				{
					string text3 = null;
					string a = text2.ToLower(CultureInfo.InvariantCulture);
					if (a == "in")
					{
						text3 = "IN";
					}
					else if (a == "inout")
					{
						text3 = "INOUT";
					}
					else if (a == "out")
					{
						text3 = "OUT";
					}
					if (text3 != null)
					{
						dataRow["PARAMETER_MODE"] = text3;
						arg = sqlTokenizer.NextToken();
					}
				}
				dataRow["PARAMETER_NAME"] = string.Format("{0}{1}", this.connection.ParameterMarker, arg);
				text2 = ISSchemaProvider.ParseDataType(dataRow, sqlTokenizer);
				if (nameToRestrict == null || dataRow["PARAMETER_NAME"].ToString().ToLower() == nameToRestrict)
				{
					parametersTable.Rows.Add(dataRow);
				}
			}
			text2 = sqlTokenizer.NextToken().ToLower(CultureInfo.InvariantCulture);
			if (text2 == "returns")
			{
				DataRow dataRow2 = parametersTable.NewRow();
				ISSchemaProvider.InitParameterRow(row, dataRow2);
				dataRow2["PARAMETER_NAME"] = string.Format("{0}RETURN_VALUE", this.connection.ParameterMarker);
				dataRow2["IS_RESULT"] = "YES";
				ISSchemaProvider.ParseDataType(dataRow2, sqlTokenizer);
				parametersTable.Rows.Add(dataRow2);
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000F9A8 File Offset: 0x0000E9A8
		private static void InitParameterRow(DataRow procedure, DataRow parameter)
		{
			parameter["ROUTINE_CATALOG"] = null;
			parameter["ROUTINE_SCHEMA"] = procedure["ROUTINE_SCHEMA"];
			parameter["ROUTINE_NAME"] = procedure["ROUTINE_NAME"];
			parameter["ROUTINE_TYPE"] = procedure["ROUTINE_TYPE"];
			parameter["PARAMETER_MODE"] = "IN";
			parameter["ORDINAL_POSITION"] = 0;
			parameter["IS_RESULT"] = "NO";
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000FA34 File Offset: 0x0000EA34
		private static string ParseDataType(DataRow row, SqlTokenizer tokenizer)
		{
			row["DATA_TYPE"] = tokenizer.NextToken().ToUpper(CultureInfo.InvariantCulture);
			string text = tokenizer.NextToken();
			while (ISSchemaProvider.SetParameterAttribute(row, text, tokenizer.IsSize, tokenizer))
			{
				text = tokenizer.NextToken();
			}
			return text;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000FA80 File Offset: 0x0000EA80
		private static bool SetParameterAttribute(DataRow row, string token, bool isSize, SqlTokenizer tokenizer)
		{
			string text = row["DATA_TYPE"].ToString().ToLower(CultureInfo.InvariantCulture);
			if (!isSize)
			{
				string text2 = token.ToLower(CultureInfo.InvariantCulture);
				string key;
				switch (key = text2)
				{
				case "unsigned":
				case "zerofill":
					row["FLAGS"] = string.Format("{0} {1}", row["FLAGS"], token);
					return true;
				case "character":
				case "charset":
					if (text2 == "character")
					{
						tokenizer.NextToken().ToLower(CultureInfo.InvariantCulture);
					}
					row["CHARACTER_SET"] = tokenizer.NextToken();
					return true;
				case "ascii":
					row["CHARACTER_SET"] = "latin1";
					return true;
				case "unicode":
					row["CHARACTER_SET"] = "ucs2";
					return true;
				case "binary":
					return true;
				}
				return false;
			}
			if (text == "enum" || text == "set")
			{
				return true;
			}
			string[] array = token.Split(new char[]
			{
				','
			});
			if (MetaData.IsNumericType(text))
			{
				row["NUMERIC_PRECISION"] = int.Parse(array[0]);
			}
			else
			{
				row["CHARACTER_OCTET_LENGTH"] = int.Parse(array[0]);
			}
			if (array.Length == 2)
			{
				row["NUMERIC_SCALE"] = int.Parse(array[1]);
			}
			return true;
		}
	}
}

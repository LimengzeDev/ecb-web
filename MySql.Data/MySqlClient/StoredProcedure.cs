using System;
using System.Data;
using System.Globalization;
using System.Text;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000048 RID: 72
	internal class StoredProcedure : PreparableStatement
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x00019FBC File Offset: 0x00018FBC
		public StoredProcedure(MySqlCommand cmd, string text) : base(cmd, text)
		{
			this.hash = ((uint)DateTime.Now.GetHashCode()).ToString();
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00019FF4 File Offset: 0x00018FF4
		private string GetReturnParameter()
		{
			if (base.Parameters != null)
			{
				foreach (object obj in base.Parameters)
				{
					MySqlParameter mySqlParameter = (MySqlParameter)obj;
					if (mySqlParameter.Direction == ParameterDirection.ReturnValue)
					{
						string str = mySqlParameter.ParameterName.Substring(1);
						return this.hash + str;
					}
				}
			}
			return null;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001A07C File Offset: 0x0001907C
		public override string ResolvedCommandText
		{
			get
			{
				return this.resolvedCommandText;
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001A084 File Offset: 0x00019084
		private DataSet GetParameters(string procName)
		{
			if (base.Connection.Settings.UseProcedureBodies)
			{
				return base.Connection.ProcedureCache.GetProcedure(base.Connection, procName);
			}
			DataSet dataSet = new DataSet();
			string[] array = new string[4];
			int num = procName.IndexOf('.');
			array[1] = procName.Substring(0, num++);
			array[2] = procName.Substring(num, procName.Length - num);
			dataSet.Tables.Add(base.Connection.GetSchema("procedures", array));
			DataTable routines = new DataTable();
			ISSchemaProvider isschemaProvider = new ISSchemaProvider(base.Connection);
			DataTable procedureParameters = isschemaProvider.GetProcedureParameters(null, routines);
			procedureParameters.TableName = "procedure parameters";
			dataSet.Tables.Add(procedureParameters);
			int num2 = 1;
			foreach (object obj in this.command.Parameters)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				if (!mySqlParameter.TypeHasBeenSet)
				{
					throw new InvalidOperationException(Resources.NoBodiesAndTypeNotSet);
				}
				DataRow dataRow = procedureParameters.NewRow();
				dataRow["PARAMETER_NAME"] = mySqlParameter.ParameterName;
				dataRow["PARAMETER_MODE"] = "IN";
				if (mySqlParameter.Direction == ParameterDirection.InputOutput)
				{
					dataRow["PARAMETER_MODE"] = "INOUT";
				}
				else if (mySqlParameter.Direction == ParameterDirection.Output)
				{
					dataRow["PARAMETER_MODE"] = "OUT";
				}
				else if (mySqlParameter.Direction == ParameterDirection.ReturnValue)
				{
					dataRow["PARAMETER_MODE"] = "OUT";
					dataRow["ORDINAL_POSITION"] = 0;
				}
				else
				{
					dataRow["ORDINAL_POSITION"] = num2++;
				}
				procedureParameters.Rows.Add(dataRow);
			}
			return dataSet;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001A274 File Offset: 0x00019274
		public override void Resolve()
		{
			string text = this.commandText;
			if (text.IndexOf(".") == -1)
			{
				text = base.Connection.Database + "." + text;
			}
			DataSet parameters = this.GetParameters(text);
			DataTable dataTable = parameters.Tables["procedures"];
			this.parametersTable = parameters.Tables["procedure parameters"];
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			this.outSelect = string.Empty;
			string text2 = this.GetReturnParameter();
			foreach (object obj in this.parametersTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!dataRow["ORDINAL_POSITION"].Equals(0))
				{
					string a = (string)dataRow["PARAMETER_MODE"];
					string text3 = (string)dataRow["PARAMETER_NAME"];
					MySqlParameter mySqlParameter = this.command.Parameters[text3];
					if (!mySqlParameter.TypeHasBeenSet)
					{
						string typeName = (string)dataRow["DATA_TYPE"];
						bool unsigned = dataRow["FLAGS"].ToString().IndexOf("UNSIGNED") != -1;
						bool realAsFloat = dataTable.Rows[0]["SQL_MODE"].ToString().IndexOf("REAL_AS_FLOAT") != -1;
						mySqlParameter.MySqlDbType = MetaData.NameToType(typeName, unsigned, realAsFloat, base.Connection);
					}
					string arg = text3.Substring(1);
					string text4 = string.Format("@{0}{1}", this.hash, arg);
					if (a == "OUT" || a == "INOUT")
					{
						this.outSelect = this.outSelect + text4 + ", ";
						stringBuilder.Append(text4);
						stringBuilder.Append(", ");
					}
					else
					{
						stringBuilder.Append(text3);
						stringBuilder.Append(", ");
					}
					if (a == "INOUT")
					{
						stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "SET {0}={1};", new object[]
						{
							text4,
							text3
						});
						this.outSelect = this.outSelect + text4 + ", ";
					}
				}
			}
			string text5 = stringBuilder.ToString().TrimEnd(new char[]
			{
				' ',
				','
			});
			this.outSelect = this.outSelect.TrimEnd(new char[]
			{
				' ',
				','
			});
			if (dataTable.Rows[0]["ROUTINE_TYPE"].Equals("PROCEDURE"))
			{
				text5 = string.Format("call {0} ({1})", this.commandText, text5);
			}
			else
			{
				if (text2 == null)
				{
					text2 = this.hash + "dummy";
				}
				else
				{
					this.outSelect = string.Format("@{0}", text2);
				}
				text5 = string.Format("set @{0}={1}({2})", text2, this.commandText, text5);
			}
			if (stringBuilder2.Length > 0)
			{
				text5 = stringBuilder2 + text5;
			}
			this.resolvedCommandText = text5;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001A5E8 File Offset: 0x000195E8
		public override void Close()
		{
			base.Close();
			if (this.outSelect.Length == 0)
			{
				return;
			}
			char parameterMarker = base.Connection.ParameterMarker;
			MySqlCommand mySqlCommand = new MySqlCommand("SELECT " + this.outSelect, base.Connection);
			MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
			for (int i = 0; i < mySqlDataReader.FieldCount; i++)
			{
				string text = mySqlDataReader.GetName(i);
				text = parameterMarker + text.Remove(0, this.hash.Length + 1);
				mySqlDataReader.values[i] = MySqlField.GetIMySqlValue(base.Parameters[text].MySqlDbType);
			}
			if (mySqlDataReader.Read())
			{
				for (int j = 0; j < mySqlDataReader.FieldCount; j++)
				{
					string text2 = mySqlDataReader.GetName(j);
					text2 = parameterMarker + text2.Remove(0, this.hash.Length + 1);
					base.Parameters[text2].Value = mySqlDataReader.GetValue(j);
				}
			}
			mySqlDataReader.Close();
		}

		// Token: 0x040002EC RID: 748
		private string hash;

		// Token: 0x040002ED RID: 749
		private string outSelect;

		// Token: 0x040002EE RID: 750
		private DataTable parametersTable;

		// Token: 0x040002EF RID: 751
		private string resolvedCommandText;
	}
}

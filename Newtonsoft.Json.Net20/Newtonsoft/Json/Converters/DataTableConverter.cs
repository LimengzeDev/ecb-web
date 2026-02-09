using System;
using System.Data;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200000E RID: 14
	public class DataTableConverter : JsonConverter
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00004D98 File Offset: 0x00002F98
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			DataTable dataTable = (DataTable)value;
			writer.WriteStartArray();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				writer.WriteStartObject();
				foreach (object obj2 in dataRow.Table.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj2;
					writer.WritePropertyName(dataColumn.ColumnName);
					serializer.Serialize(writer, dataRow[dataColumn]);
				}
				writer.WriteEndObject();
			}
			writer.WriteEndArray();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004E88 File Offset: 0x00003088
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			DataTable dataTable;
			if (reader.TokenType == JsonToken.PropertyName)
			{
				dataTable = new DataTable((string)reader.Value);
				reader.Read();
			}
			else
			{
				dataTable = new DataTable();
			}
			reader.Read();
			while (reader.TokenType == JsonToken.StartObject)
			{
				DataRow dataRow = dataTable.NewRow();
				reader.Read();
				while (reader.TokenType == JsonToken.PropertyName)
				{
					string text = (string)reader.Value;
					reader.Read();
					if (!dataTable.Columns.Contains(text))
					{
						Type columnDataType = DataTableConverter.GetColumnDataType(reader.TokenType);
						dataTable.Columns.Add(new DataColumn(text, columnDataType));
					}
					dataRow[text] = reader.Value;
					reader.Read();
				}
				dataRow.EndEdit();
				dataTable.Rows.Add(dataRow);
				reader.Read();
			}
			reader.Read();
			return dataTable;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004F74 File Offset: 0x00003174
		private static Type GetColumnDataType(JsonToken tokenType)
		{
			switch (tokenType)
			{
			case JsonToken.Integer:
				return typeof(long);
			case JsonToken.Float:
				return typeof(double);
			case JsonToken.String:
			case JsonToken.Null:
			case JsonToken.Undefined:
				return typeof(string);
			case JsonToken.Boolean:
				return typeof(bool);
			case JsonToken.Date:
				return typeof(DateTime);
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004FF8 File Offset: 0x000031F8
		public override bool CanConvert(Type valueType)
		{
			return valueType == typeof(DataTable);
		}
	}
}

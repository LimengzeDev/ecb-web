using System;
using System.Data;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200000D RID: 13
	public class DataSetConverter : JsonConverter
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00004C94 File Offset: 0x00002E94
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			DataSet dataSet = (DataSet)value;
			DataTableConverter dataTableConverter = new DataTableConverter();
			writer.WriteStartObject();
			foreach (object obj in dataSet.Tables)
			{
				DataTable dataTable = (DataTable)obj;
				writer.WritePropertyName(dataTable.TableName);
				dataTableConverter.WriteJson(writer, dataTable, serializer);
			}
			writer.WriteEndObject();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004D20 File Offset: 0x00002F20
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			DataSet dataSet = new DataSet();
			DataTableConverter dataTableConverter = new DataTableConverter();
			reader.Read();
			while (reader.TokenType == JsonToken.PropertyName)
			{
				DataTable table = (DataTable)dataTableConverter.ReadJson(reader, typeof(DataTable), serializer);
				dataSet.Tables.Add(table);
			}
			reader.Read();
			return dataSet;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004D80 File Offset: 0x00002F80
		public override bool CanConvert(Type valueType)
		{
			return valueType == typeof(DataSet);
		}
	}
}

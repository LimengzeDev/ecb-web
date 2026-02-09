using System;
using System.Data;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000018 RID: 24
	public class DataSetConverter : JsonConverter
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00005EB4 File Offset: 0x000040B4
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			DataSet dataSet = (DataSet)value;
			DefaultContractResolver defaultContractResolver = serializer.ContractResolver as DefaultContractResolver;
			DataTableConverter dataTableConverter = new DataTableConverter();
			writer.WriteStartObject();
			foreach (object obj in dataSet.Tables)
			{
				DataTable dataTable = (DataTable)obj;
				writer.WritePropertyName((defaultContractResolver != null) ? defaultContractResolver.GetResolvedPropertyName(dataTable.TableName) : dataTable.TableName);
				dataTableConverter.WriteJson(writer, dataTable, serializer);
			}
			writer.WriteEndObject();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005F58 File Offset: 0x00004158
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			DataSet dataSet = new DataSet();
			DataTableConverter dataTableConverter = new DataTableConverter();
			reader.Read();
			while (reader.TokenType == JsonToken.PropertyName)
			{
				DataTable table = (DataTable)dataTableConverter.ReadJson(reader, typeof(DataTable), null, serializer);
				dataSet.Tables.Add(table);
				reader.Read();
			}
			return dataSet;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005FB1 File Offset: 0x000041B1
		public override bool CanConvert(Type valueType)
		{
			return valueType == typeof(DataSet);
		}
	}
}

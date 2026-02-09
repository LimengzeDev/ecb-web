using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace OA.Common
{
	// Token: 0x0200002C RID: 44
	public class Json
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00006D89 File Offset: 0x00004F89
		public Json()
		{
			this.arrData = new ArrayList();
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006DC4 File Offset: 0x00004FC4
		public void Reset()
		{
			this.success = true;
			this.error = string.Empty;
			this.singleInfo = string.Empty;
			this.arrData.Clear();
			this.arrDataItem.Clear();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006DF9 File Offset: 0x00004FF9
		public void AddItem(string name, string _value)
		{
			this.arrDataItem.Add(name);
			this.arrDataItem.Add(_value.Replace("\"", "\\\""));
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00006E24 File Offset: 0x00005024
		public void ItemOk()
		{
			this.arrData.Add(this.arrDataItem);
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00006E44 File Offset: 0x00005044
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < this.arrData.Count; i++)
			{
				ArrayList arrayList = (ArrayList)this.arrData[i];
				stringBuilder.Append("\"");
				stringBuilder.Append((string)arrayList[1]);
				stringBuilder.Append("\"");
				stringBuilder.Append(":");
				stringBuilder.Append("\"");
				stringBuilder.Append((string)arrayList[3]);
				stringBuilder.Append("\"");
				if (i < this.arrData.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006F24 File Offset: 0x00005124
		public static string String2Json(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				StringBuilder stringBuilder = new StringBuilder();
				int i = 0;
				while (i < s.Length)
				{
					char c = s.ToCharArray()[i];
					char c2 = c;
					if (c2 <= '"')
					{
						switch (c2)
						{
						case '\b':
							stringBuilder.Append("\\b");
							break;
						case '\t':
							stringBuilder.Append("\\t");
							break;
						case '\n':
							stringBuilder.Append("\\n");
							break;
						case '\v':
							goto IL_CB;
						case '\f':
							stringBuilder.Append("\\f");
							break;
						case '\r':
							stringBuilder.Append("\\r");
							break;
						default:
							if (c2 != '"')
							{
								goto IL_CB;
							}
							stringBuilder.Append("\\\"");
							break;
						}
					}
					else if (c2 != '/')
					{
						if (c2 != '\\')
						{
							goto IL_CB;
						}
						stringBuilder.Append("\\\\");
					}
					else
					{
						stringBuilder.Append("\\/");
					}
					IL_D3:
					i++;
					continue;
					IL_CB:
					stringBuilder.Append(c);
					goto IL_D3;
				}
				return stringBuilder.ToString();
			}
			return "";
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00007020 File Offset: 0x00005220
		public static string StringFormat(string str, Type type)
		{
			if (type == typeof(string))
			{
				str = Json.String2Json(str);
				str = "\"" + str + "\"";
			}
			else if (type == typeof(DateTime))
			{
				str = "\"" + str + "\"";
			}
			else if (type == typeof(bool))
			{
				str = str.ToLower();
			}
			return str;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000709C File Offset: 0x0000529C
		public static string DataTableToJSON(DataTable dt, string dtName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder);
			using (JsonWriter jsonWriter = new JsonTextWriter(stringWriter))
			{
				JsonSerializer jsonSerializer = new JsonSerializer();
				jsonWriter.WriteStartObject();
				jsonWriter.WritePropertyName(dtName);
				jsonWriter.WriteStartArray();
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					jsonWriter.WriteStartObject();
					foreach (object obj2 in dt.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						jsonWriter.WritePropertyName(dataColumn.ColumnName);
						jsonSerializer.Serialize(jsonWriter, dataRow[dataColumn].ToString());
					}
					jsonWriter.WriteEndObject();
				}
				jsonWriter.WriteEndArray();
				jsonWriter.WriteEndObject();
				stringWriter.Close();
				jsonWriter.Close();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000CD RID: 205
		public bool success = true;

		// Token: 0x040000CE RID: 206
		public string error = string.Empty;

		// Token: 0x040000CF RID: 207
		public string singleInfo = string.Empty;

		// Token: 0x040000D0 RID: 208
		protected ArrayList arrData;

		// Token: 0x040000D1 RID: 209
		protected ArrayList arrDataItem;
	}
}

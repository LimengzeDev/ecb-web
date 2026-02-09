using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;

namespace ECB.API.Common
{
	// Token: 0x02000022 RID: 34
	public class JsonHelper
	{
		// Token: 0x06000163 RID: 355 RVA: 0x0000B69D File Offset: 0x0000989D
		public JsonHelper()
		{
			this.arrData = new ArrayList();
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000B6DA File Offset: 0x000098DA
		public void Reset()
		{
			this.success = true;
			this.error = string.Empty;
			this.singleInfo = string.Empty;
			this.arrData.Clear();
			this.arrDataItem.Clear();
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000B712 File Offset: 0x00009912
		public void AddItem(string name, string _value)
		{
			this.arrDataItem.Add(name);
			this.arrDataItem.Add(_value.Replace("\"", "\\\""));
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000B73E File Offset: 0x0000993E
		public void ItemOk()
		{
			this.arrData.Add(this.arrDataItem);
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000B760 File Offset: 0x00009960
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
				bool flag = i < this.arrData.Count - 1;
				if (flag)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000B850 File Offset: 0x00009A50
		public static string String2Json(string s)
		{
			bool flag = !string.IsNullOrEmpty(s);
			string result;
			if (flag)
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
							goto IL_E0;
						case '\f':
							stringBuilder.Append("\\f");
							break;
						case '\r':
							stringBuilder.Append("\\r");
							break;
						default:
							if (c2 != '"')
							{
								goto IL_E0;
							}
							stringBuilder.Append("\\\"");
							break;
						}
					}
					else if (c2 != '/')
					{
						if (c2 != '\\')
						{
							goto IL_E0;
						}
						stringBuilder.Append("\\\\");
					}
					else
					{
						stringBuilder.Append("\\/");
					}
					IL_EA:
					i++;
					continue;
					IL_E0:
					stringBuilder.Append(c);
					goto IL_EA;
				}
				result = stringBuilder.ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000B974 File Offset: 0x00009B74
		public static string StringFormat(string str, Type type)
		{
			bool flag = type == typeof(string);
			if (flag)
			{
				str = JsonHelper.String2Json(str);
				str = "\"" + str + "\"";
			}
			else
			{
				bool flag2 = type == typeof(DateTime);
				if (flag2)
				{
					str = "\"" + str + "\"";
				}
				else
				{
					bool flag3 = type == typeof(bool);
					if (flag3)
					{
						str = str.ToLower();
					}
				}
			}
			return str;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000BA04 File Offset: 0x00009C04
		public static string DtToSON(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"");
			stringBuilder.Append(dt.TableName.ToString());
			stringBuilder.Append("\":[");
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				stringBuilder.Append("{");
				for (int j = 0; j < dt.Columns.Count; j++)
				{
					stringBuilder.Append("\"");
					stringBuilder.Append(dt.Columns[j].ColumnName);
					stringBuilder.Append("\":\"");
					stringBuilder.Append(dt.Rows[i][j].ToString());
					stringBuilder.Append("\",");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("},");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000BB38 File Offset: 0x00009D38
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

		// Token: 0x0600016C RID: 364 RVA: 0x0000BC90 File Offset: 0x00009E90
		public static string ListToJSON(List<object> list, string listName)
		{
			return JsonHelper.toJSON(list, listName);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000BCAC File Offset: 0x00009EAC
		public static DataTable JsonToDataTable(string jsonData)
		{
			DataTable dataTable = new DataTable();
			return JsonConvert.DeserializeObject<DataTable>(jsonData);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000BCCC File Offset: 0x00009ECC
		public static DataSet JsonToDataSet(string jsonData)
		{
			DataSet dataSet = new DataSet();
			return JsonConvert.DeserializeObject<DataSet>(jsonData);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000BCEC File Offset: 0x00009EEC
		private static List<string> GetObjectProperty(object o)
		{
			List<string> list = new List<string>();
			PropertyInfo[] properties = o.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				list.Add(string.Concat(new object[]
				{
					"\"",
					propertyInfo.Name.ToString(),
					"\":\"",
					propertyInfo.GetValue(o, null),
					"\""
				}));
			}
			return list;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000BD70 File Offset: 0x00009F70
		private static string OneObjectToJSON(object o)
		{
			string text = "{";
			List<string> list = new List<string>();
			list = JsonHelper.GetObjectProperty(o);
			foreach (string text2 in list)
			{
				bool flag = text.Equals("{");
				if (flag)
				{
					text += text2;
				}
				else
				{
					text = ((text + "," + text2) ?? "");
				}
			}
			return text + "}";
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000BE18 File Offset: 0x0000A018
		public static string toJSON(List<object> objlist, string classname)
		{
			string str = "{";
			bool flag = classname.Equals(string.Empty) || classname == "";
			if (flag)
			{
				object obj = objlist[0];
				classname = obj.GetType().ToString();
			}
			str = str + "\"" + classname + "\":[";
			bool flag2 = true;
			foreach (object o in objlist)
			{
				bool flag3 = !flag2;
				if (flag3)
				{
					str = str + "," + JsonHelper.OneObjectToJSON(o);
				}
				else
				{
					str = ((str + JsonHelper.OneObjectToJSON(o)) ?? "");
					flag2 = false;
				}
			}
			return str + "]}";
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000BF04 File Offset: 0x0000A104
		public static T JsonToObject<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject<T>(jsonData);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000BF1C File Offset: 0x0000A11C
		public static object JsonToObject2<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject(jsonData, typeof(T));
		}

		// Token: 0x040000AF RID: 175
		public bool success = true;

		// Token: 0x040000B0 RID: 176
		public string error = string.Empty;

		// Token: 0x040000B1 RID: 177
		public string singleInfo = string.Empty;

		// Token: 0x040000B2 RID: 178
		protected ArrayList arrData;

		// Token: 0x040000B3 RID: 179
		protected ArrayList arrDataItem;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;

namespace JsonHelper
{
	// Token: 0x02000029 RID: 41
	public class Json
	{
		// Token: 0x060000EE RID: 238 RVA: 0x000095CD File Offset: 0x000077CD
		public Json()
		{
			this.arrData = new ArrayList();
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000960B File Offset: 0x0000780B
		public void Reset()
		{
			this.success = true;
			this.error = string.Empty;
			this.singleInfo = string.Empty;
			this.arrData.Clear();
			this.arrDataItem.Clear();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00009643 File Offset: 0x00007843
		public void AddItem(string name, string _value)
		{
			this.arrDataItem.Add(name);
			this.arrDataItem.Add(_value.Replace("\"", "\\\""));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000966F File Offset: 0x0000786F
		public void ItemOk()
		{
			this.arrData.Add(this.arrDataItem);
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00009690 File Offset: 0x00007890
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

		// Token: 0x060000F3 RID: 243 RVA: 0x00009784 File Offset: 0x00007984
		public static string String2Json(string s)
		{
			string result;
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
							goto IL_D8;
						case '\f':
							stringBuilder.Append("\\f");
							break;
						case '\r':
							stringBuilder.Append("\\r");
							break;
						default:
							if (c2 != '"')
							{
								goto IL_D8;
							}
							stringBuilder.Append("\\\"");
							break;
						}
					}
					else if (c2 != '/')
					{
						if (c2 != '\\')
						{
							goto IL_D8;
						}
						stringBuilder.Append("\\\\");
					}
					else
					{
						stringBuilder.Append("\\/");
					}
					IL_E2:
					i++;
					continue;
					IL_D8:
					stringBuilder.Append(c);
					goto IL_E2;
				}
				result = stringBuilder.ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000098A0 File Offset: 0x00007AA0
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

		// Token: 0x060000F5 RID: 245 RVA: 0x00009938 File Offset: 0x00007B38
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

		// Token: 0x060000F6 RID: 246 RVA: 0x00009A6C File Offset: 0x00007C6C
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

		// Token: 0x060000F7 RID: 247 RVA: 0x00009C08 File Offset: 0x00007E08
		public static string ListToJSON(List<object> list, string listName)
		{
			return Json.toJSON(list, listName);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00009C24 File Offset: 0x00007E24
		public static DataTable JsonToDataTable(string jsonData)
		{
			DataTable dataTable = new DataTable();
			return JsonConvert.DeserializeObject<DataTable>(jsonData);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00009C44 File Offset: 0x00007E44
		public static DataSet JsonToDataSet(string jsonData)
		{
			DataSet dataSet = new DataSet();
			return JsonConvert.DeserializeObject<DataSet>(jsonData);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00009C64 File Offset: 0x00007E64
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

		// Token: 0x060000FB RID: 251 RVA: 0x00009CFC File Offset: 0x00007EFC
		private static string OneObjectToJSON(object o)
		{
			string text = "{";
			List<string> list = new List<string>();
			list = Json.GetObjectProperty(o);
			foreach (string text2 in list)
			{
				if (text.Equals("{"))
				{
					text += text2;
				}
				else
				{
					text = text + "," + text2;
				}
			}
			return text + "}";
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public static string toJSON(List<object> objlist, string classname)
		{
			string str = "{";
			if (classname.Equals(string.Empty) || classname == "")
			{
				object obj = objlist[0];
				classname = obj.GetType().ToString();
			}
			str = str + "\"" + classname + "\":[";
			bool flag = true;
			foreach (object o in objlist)
			{
				if (!flag)
				{
					str = str + "," + Json.OneObjectToJSON(o);
				}
				else
				{
					str += Json.OneObjectToJSON(o);
					flag = false;
				}
			}
			return str + "]}";
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00009E88 File Offset: 0x00008088
		public static T JsonToObject<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject<T>(jsonData);
		}

		// Token: 0x040000A4 RID: 164
		public bool success = true;

		// Token: 0x040000A5 RID: 165
		public string error = string.Empty;

		// Token: 0x040000A6 RID: 166
		public string singleInfo = string.Empty;

		// Token: 0x040000A7 RID: 167
		protected ArrayList arrData;

		// Token: 0x040000A8 RID: 168
		protected ArrayList arrDataItem;
	}
}

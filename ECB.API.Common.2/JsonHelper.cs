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
	// Token: 0x02000030 RID: 48
	public class JsonHelper
	{
		// Token: 0x06000105 RID: 261 RVA: 0x000090F9 File Offset: 0x000072F9
		public JsonHelper()
		{
			this.arrData = new ArrayList();
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00009137 File Offset: 0x00007337
		public void Reset()
		{
			this.success = true;
			this.error = string.Empty;
			this.singleInfo = string.Empty;
			this.arrData.Clear();
			this.arrDataItem.Clear();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000916F File Offset: 0x0000736F
		public void AddItem(string name, string _value)
		{
			this.arrDataItem.Add(name);
			this.arrDataItem.Add(_value.Replace("\"", "\\\""));
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000919B File Offset: 0x0000739B
		public void ItemOk()
		{
			this.arrData.Add(this.arrDataItem);
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000091BC File Offset: 0x000073BC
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

		// Token: 0x0600010A RID: 266 RVA: 0x000092B0 File Offset: 0x000074B0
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

		// Token: 0x0600010B RID: 267 RVA: 0x000093CC File Offset: 0x000075CC
		public static string StringFormat(string str, Type type)
		{
			if (type == typeof(string))
			{
				str = JsonHelper.String2Json(str);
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

		// Token: 0x0600010C RID: 268 RVA: 0x00009464 File Offset: 0x00007664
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

		// Token: 0x0600010D RID: 269 RVA: 0x00009598 File Offset: 0x00007798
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

		// Token: 0x0600010E RID: 270 RVA: 0x00009734 File Offset: 0x00007934
		public static string ListToJSON(List<object> list, string listName)
		{
			return JsonHelper.toJSON(list, listName);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00009750 File Offset: 0x00007950
		public static DataTable JsonToDataTable(string jsonData)
		{
			DataTable dataTable = new DataTable();
			return JsonConvert.DeserializeObject<DataTable>(jsonData);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00009770 File Offset: 0x00007970
		public static DataSet JsonToDataSet(string jsonData)
		{
			DataSet dataSet = new DataSet();
			return JsonConvert.DeserializeObject<DataSet>(jsonData);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00009790 File Offset: 0x00007990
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

		// Token: 0x06000112 RID: 274 RVA: 0x00009828 File Offset: 0x00007A28
		private static string OneObjectToJSON(object o)
		{
			string text = "{";
			List<string> list = new List<string>();
			list = JsonHelper.GetObjectProperty(o);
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

		// Token: 0x06000113 RID: 275 RVA: 0x000098CC File Offset: 0x00007ACC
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
					str = str + "," + JsonHelper.OneObjectToJSON(o);
				}
				else
				{
					str += JsonHelper.OneObjectToJSON(o);
					flag = false;
				}
			}
			return str + "]}";
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000099B4 File Offset: 0x00007BB4
		public static T JsonToObject<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject<T>(jsonData);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000099CC File Offset: 0x00007BCC
		public static object JsonToObject2<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject(jsonData, typeof(T));
		}

		// Token: 0x040000D5 RID: 213
		public bool success = true;

		// Token: 0x040000D6 RID: 214
		public string error = string.Empty;

		// Token: 0x040000D7 RID: 215
		public string singleInfo = string.Empty;

		// Token: 0x040000D8 RID: 216
		protected ArrayList arrData;

		// Token: 0x040000D9 RID: 217
		protected ArrayList arrDataItem;
	}
}

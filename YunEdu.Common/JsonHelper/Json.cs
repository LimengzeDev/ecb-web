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
	// Token: 0x02000006 RID: 6
	public class Json
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00003AE1 File Offset: 0x00002AE1
		public Json()
		{
			this.arrData = new ArrayList();
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003B1E File Offset: 0x00002B1E
		public void Reset()
		{
			this.success = true;
			this.error = string.Empty;
			this.singleInfo = string.Empty;
			this.arrData.Clear();
			this.arrDataItem.Clear();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003B56 File Offset: 0x00002B56
		public void AddItem(string name, string _value)
		{
			this.arrDataItem.Add(name);
			this.arrDataItem.Add(_value.Replace("\"", "\\\""));
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003B82 File Offset: 0x00002B82
		public void ItemOk()
		{
			this.arrData.Add(this.arrDataItem);
			this.arrDataItem = new ArrayList();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003BA4 File Offset: 0x00002BA4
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

		// Token: 0x06000043 RID: 67 RVA: 0x00003C94 File Offset: 0x00002C94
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
					char c3 = c2;
					if (c3 <= '"')
					{
						switch (c3)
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
							goto IL_E4;
						case '\f':
							stringBuilder.Append("\\f");
							break;
						case '\r':
							stringBuilder.Append("\\r");
							break;
						default:
							if (c3 != '"')
							{
								goto IL_E4;
							}
							stringBuilder.Append("\\\"");
							break;
						}
					}
					else if (c3 != '/')
					{
						if (c3 != '\\')
						{
							goto IL_E4;
						}
						stringBuilder.Append("\\\\");
					}
					else
					{
						stringBuilder.Append("\\/");
					}
					IL_EE:
					i++;
					continue;
					IL_E4:
					stringBuilder.Append(c);
					goto IL_EE;
				}
				result = stringBuilder.ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003DBC File Offset: 0x00002DBC
		public static string StringFormat(string str, Type type)
		{
			bool flag = type == typeof(string);
			if (flag)
			{
				str = Json.String2Json(str);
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

		// Token: 0x06000045 RID: 69 RVA: 0x00003E4C File Offset: 0x00002E4C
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

		// Token: 0x06000046 RID: 70 RVA: 0x00003F80 File Offset: 0x00002F80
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

		// Token: 0x06000047 RID: 71 RVA: 0x000040D8 File Offset: 0x000030D8
		public static string ListToJSON(List<object> list, string listName)
		{
			return Json.toJSON(list, listName);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000040F4 File Offset: 0x000030F4
		public static DataTable JsonToDataTable(string jsonData)
		{
			DataTable dataTable = new DataTable();
			return JsonConvert.DeserializeObject<DataTable>(jsonData);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004114 File Offset: 0x00003114
		public static DataSet JsonToDataSet(string jsonData)
		{
			DataSet dataSet = new DataSet();
			return JsonConvert.DeserializeObject<DataSet>(jsonData);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004134 File Offset: 0x00003134
		private static List<string> GetObjectProperty(object o)
		{
			List<string> list = new List<string>();
			PropertyInfo[] properties = o.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				List<string> list2 = list;
				string[] array2 = new string[5];
				array2[0] = "\"";
				array2[1] = propertyInfo.Name.ToString();
				array2[2] = "\":\"";
				int num = 3;
				object value = propertyInfo.GetValue(o, null);
				array2[num] = ((value != null) ? value.ToString() : null);
				array2[4] = "\"";
				list2.Add(string.Concat(array2));
			}
			return list;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000041C4 File Offset: 0x000031C4
		private static string OneObjectToJSON(object o)
		{
			string text = "{";
			List<string> list = new List<string>();
			list = Json.GetObjectProperty(o);
			foreach (string text2 in list)
			{
				bool flag = text.Equals("{");
				if (flag)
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

		// Token: 0x0600004C RID: 76 RVA: 0x00004260 File Offset: 0x00003260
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
					str = str + "," + Json.OneObjectToJSON(o);
				}
				else
				{
					str += Json.OneObjectToJSON(o);
					flag2 = false;
				}
			}
			return str + "]}";
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004344 File Offset: 0x00003344
		public static T JsonToObject<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject<T>(jsonData);
		}

		// Token: 0x04000010 RID: 16
		public bool success = true;

		// Token: 0x04000011 RID: 17
		public string error = string.Empty;

		// Token: 0x04000012 RID: 18
		public string singleInfo = string.Empty;

		// Token: 0x04000013 RID: 19
		protected ArrayList arrData;

		// Token: 0x04000014 RID: 20
		protected ArrayList arrDataItem;
	}
}

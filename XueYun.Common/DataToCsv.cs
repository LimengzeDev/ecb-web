using System;
using System.Data;
using System.IO;
using System.Text;

namespace XueYun.Common
{
	// Token: 0x02000017 RID: 23
	public class DataToCsv
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00003578 File Offset: 0x00001778
		public static DataTable OpenCSV(string fileName)
		{
			DataTable dataTable = new DataTable();
			FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream, Encoding.Default);
			int num = 0;
			bool flag = true;
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split(new char[]
				{
					','
				});
				if (flag)
				{
					flag = false;
					num = array.Length;
					for (int i = 0; i < num; i++)
					{
						DataColumn column = new DataColumn(array[i]);
						dataTable.Columns.Add(column);
					}
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < num; j++)
					{
						dataRow[j] = array[j];
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			streamReader.Close();
			fileStream.Close();
			return dataTable;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003684 File Offset: 0x00001884
		public static bool SaveCSV(DataTable dt, string fileName)
		{
			bool result = true;
			try
			{
				FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.Default);
				string text = "";
				for (int i = 0; i < dt.Columns.Count; i++)
				{
					text += dt.Columns[i].ColumnName.ToString();
					if (i < dt.Columns.Count - 1)
					{
						text += ",";
					}
				}
				streamWriter.WriteLine(text);
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					text = "";
					for (int j = 0; j < dt.Columns.Count; j++)
					{
						text += dt.Rows[i][j].ToString();
						if (j < dt.Columns.Count - 1)
						{
							text += ",";
						}
					}
					streamWriter.WriteLine(text);
				}
				streamWriter.Close();
				fileStream.Close();
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}
	}
}

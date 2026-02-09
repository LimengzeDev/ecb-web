using System;
using System.Data;
using System.IO;
using System.Text;

namespace YunEdu.Common
{
	// Token: 0x02000012 RID: 18
	public class DataToCsv
	{
		// Token: 0x06000085 RID: 133 RVA: 0x000070E0 File Offset: 0x000060E0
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
				bool flag2 = flag;
				if (flag2)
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

		// Token: 0x06000086 RID: 134 RVA: 0x000071E0 File Offset: 0x000061E0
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
					bool flag = i < dt.Columns.Count - 1;
					if (flag)
					{
						text += ",";
					}
				}
				streamWriter.WriteLine(text);
				for (int j = 0; j < dt.Rows.Count; j++)
				{
					text = "";
					for (int k = 0; k < dt.Columns.Count; k++)
					{
						text += dt.Rows[j][k].ToString();
						bool flag2 = k < dt.Columns.Count - 1;
						if (flag2)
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

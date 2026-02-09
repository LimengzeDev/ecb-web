using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x0200000F RID: 15
	public class Controls
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00006974 File Offset: 0x00005974
		public static string SetChecked(CheckBoxList checkList, string selval, string separator)
		{
			selval = separator + selval + separator;
			for (int i = 0; i < checkList.Items.Count; i++)
			{
				checkList.Items[i].Selected = false;
				string text = separator + checkList.Items[i].Value + separator;
				bool flag = selval.IndexOf(text) != -1;
				if (flag)
				{
					checkList.Items[i].Selected = true;
					selval = selval.Replace(text, separator);
					bool flag2 = selval == separator;
					if (flag2)
					{
						selval += separator;
					}
				}
			}
			selval = selval.Substring(1, selval.Length - 2);
			return selval;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00006A38 File Offset: 0x00005A38
		public static string GetChecked(CheckBoxList checkList, string separator)
		{
			string text = "";
			for (int i = 0; i < checkList.Items.Count; i++)
			{
				bool selected = checkList.Items[i].Selected;
				if (selected)
				{
					text = text + checkList.Items[i].Value + separator;
				}
			}
			return text;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006AA0 File Offset: 0x00005AA0
		public static string BuildSql(ArrayList arry, string strSql, string Id)
		{
			StringBuilder stringBuilder = new StringBuilder(strSql);
			bool flag = arry.Count > 0;
			string result;
			if (flag)
			{
				stringBuilder.Append(Id + " IN ( ");
				for (int i = 0; i < arry.Count; i++)
				{
					bool flag2 = i == arry.Count - 1;
					if (flag2)
					{
						stringBuilder.Append(arry[i].ToString());
					}
					else
					{
						stringBuilder.Append(arry[i].ToString() + ",");
					}
				}
				stringBuilder.Append(" )");
				result = stringBuilder.ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006B58 File Offset: 0x00005B58
		public static ArrayList GetSelectFromGridView(GridView gv, string chkId, string hdnId, bool isString)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < gv.Rows.Count; i++)
			{
				CheckBox checkBox = (CheckBox)gv.Rows[i].FindControl(chkId);
				bool @checked = checkBox.Checked;
				if (@checked)
				{
					HiddenField hiddenField = (HiddenField)gv.Rows[i].FindControl(hdnId);
					if (isString)
					{
						arrayList.Add("'" + hiddenField.Value + "'");
					}
					else
					{
						arrayList.Add(hiddenField.Value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006C0C File Offset: 0x00005C0C
		public static ArrayList PutStringToArrayList(string str)
		{
			ArrayList arrayList = new ArrayList();
			char[] separator = new char[]
			{
				','
			};
			foreach (string value in str.Split(separator, StringSplitOptions.RemoveEmptyEntries))
			{
				arrayList.Add(value);
			}
			return arrayList;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006C5C File Offset: 0x00005C5C
		public static string PostFile2Server(FileUpload fuExcel, ArrayList fileTypes, string uploadVirtualPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool hasFile = fuExcel.HasFile;
			string result;
			if (hasFile)
			{
				string text = fuExcel.PostedFile.FileName;
				text = text.Substring(text.LastIndexOf("\\") + 1);
				string value = text.Substring(text.LastIndexOf(".") + 1);
				bool flag = fileTypes.IndexOf(value) >= 0;
				if (flag)
				{
					stringBuilder.Append(HttpContext.Current.Request.MapPath(uploadVirtualPath));
					bool flag2 = File.Exists(stringBuilder.ToString() + text);
					if (flag2)
					{
						result = "0";
					}
					else
					{
						stringBuilder.Append(text);
						fuExcel.SaveAs(stringBuilder.ToString());
						bool flag3 = !File.Exists(stringBuilder.ToString());
						if (flag3)
						{
							result = "1";
						}
						else
						{
							result = stringBuilder.ToString();
						}
					}
				}
				else
				{
					result = "2";
				}
			}
			else
			{
				result = "3";
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00006D58 File Offset: 0x00005D58
		public static string GetImgUrl(bool istrue)
		{
			string result;
			if (istrue)
			{
				result = "~/Admin/Images/ok.gif";
			}
			else
			{
				result = "~/Admin/Images/cancel.gif";
			}
			return result;
		}
	}
}

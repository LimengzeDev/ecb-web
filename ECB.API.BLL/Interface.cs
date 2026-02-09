using System;
using System.Data;
using System.Text;
using ECB.API.Common;

namespace ECB.API.BLL
{
	// Token: 0x02000045 RID: 69
	public class Interface
	{
		// Token: 0x06000482 RID: 1154 RVA: 0x00043C14 File Offset: 0x00041E14
		public DataSet GetListByPage(string fileName, string tabName, string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by " + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, " + fileName + "  from " + tabName);
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00043CE8 File Offset: 0x00041EE8
		public DataSet GetList(string fileName, string tabName, string getWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT " + fileName);
			stringBuilder.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  WHERE " + getWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00043D50 File Offset: 0x00041F50
		public DataSet GetList(string fileName, string tabName, string getWhere, string order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT " + fileName);
			stringBuilder.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  WHERE " + getWhere);
			}
			if (!string.IsNullOrEmpty(order))
			{
				stringBuilder.Append("  ORDER BY " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00043DD8 File Offset: 0x00041FD8
		public DataSet GetList(int top, string fileName, string tabName, string getWhere, string order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (top != 0)
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"SELECT top  ",
					top,
					" ",
					fileName
				}));
			}
			else
			{
				stringBuilder.Append("SELECT " + fileName);
			}
			stringBuilder.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  WHERE " + getWhere);
			}
			if (!string.IsNullOrEmpty(order))
			{
				stringBuilder.Append("  ORDER BY " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00043EA0 File Offset: 0x000420A0
		public int GetRecordCount(string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00043F1C File Offset: 0x0004211C
		public DataSet GetAttendsStudentList(string fileName, string tabName, string getWhere, string order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(fileName);
			stringBuilder.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				stringBuilder.Append("  WHERE " + getWhere);
			}
			if (!string.IsNullOrEmpty(order))
			{
				stringBuilder.Append("  ORDER BY " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000061 RID: 97
	public class jspj_survey_items
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x00062314 File Offset: 0x00060514
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from jspj_survey_items");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0006237C File Offset: 0x0006057C
		public bool Add(jspj_survey_items model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into jspj_survey_items(");
			stringBuilder.Append("Id,content,IsEnable,ColumnId,ColumnPath,OrderId,CreateDate,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@content,@IsEnable,@ColumnId,@ColumnPath,@OrderId,@CreateDate,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@content", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.content;
			array[2].Value = model.IsEnable;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.OrderId;
			array[6].Value = model.CreateDate;
			array[7].Value = Guid.NewGuid();
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00062514 File Offset: 0x00060714
		public bool Update(jspj_survey_items model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update jspj_survey_items set ");
			stringBuilder.Append("content=@content,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@content", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.content;
			array[1].Value = model.IsEnable;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.OrderId;
			array[5].Value = model.CreateDate;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000626E8 File Offset: 0x000608E8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey_items ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00062768 File Offset: 0x00060968
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey_items ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000627C4 File Offset: 0x000609C4
		public jspj_survey_items GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,content,IsEnable,ColumnId,ColumnPath,OrderId,CreateDate,CreateUserId from jspj_survey_items ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			jspj_survey_items jspj_survey_items = new jspj_survey_items();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			jspj_survey_items result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0006287C File Offset: 0x00060A7C
		public jspj_survey_items DataRowToModel(DataRow row)
		{
			jspj_survey_items jspj_survey_items = new jspj_survey_items();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jspj_survey_items.Id = new Guid(row["Id"].ToString());
				}
				if (row["content"] != null)
				{
					jspj_survey_items.content = row["content"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						jspj_survey_items.IsEnable = true;
					}
					else
					{
						jspj_survey_items.IsEnable = false;
					}
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jspj_survey_items.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					jspj_survey_items.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					jspj_survey_items.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jspj_survey_items.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jspj_survey_items.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return jspj_survey_items;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00062B20 File Offset: 0x00060D20
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,content,IsEnable,ColumnId,ColumnPath,OrderId,CreateDate,CreateUserId ");
			stringBuilder.Append(" FROM jspj_survey_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00062B88 File Offset: 0x00060D88
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,content,IsEnable,ColumnId,ColumnPath,OrderId,CreateDate,CreateUserId ");
			stringBuilder.Append(" FROM jspj_survey_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00062C34 File Offset: 0x00060E34
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM jspj_survey_items ");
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

		// Token: 0x06000686 RID: 1670 RVA: 0x00062CA8 File Offset: 0x00060EA8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from jspj_survey_items T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000030 RID: 48
	public class ecb_SchoolActivity
	{
		// Token: 0x06000281 RID: 641 RVA: 0x000244D4 File Offset: 0x000226D4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolActivity");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00024538 File Offset: 0x00022738
		public bool Add(ecb_SchoolActivity model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_SchoolActivity(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,ImgPath,Title,CreateUserId,CreateTime,IsEnable)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@ImgPath,@Title,@CreateUserId,@CreateTime,@IsEnable)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ImgPath;
			array[4].Value = model.Title;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.IsEnable;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000246C4 File Offset: 0x000228C4
		public bool Update(ecb_SchoolActivity model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_SchoolActivity set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ImgPath=@ImgPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsEnable=@IsEnable");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ImgPath;
			array[3].Value = model.Title;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.IsEnable;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0002488C File Offset: 0x00022A8C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolActivity ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00024904 File Offset: 0x00022B04
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolActivity ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0002495C File Offset: 0x00022B5C
		public ecb_SchoolActivity GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,ImgPath,Title,CreateUserId,CreateTime,IsEnable from ecb_SchoolActivity ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_SchoolActivity ecb_SchoolActivity = new ecb_SchoolActivity();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_SchoolActivity result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00024A0C File Offset: 0x00022C0C
		public ecb_SchoolActivity DataRowToModel(DataRow row)
		{
			ecb_SchoolActivity ecb_SchoolActivity = new ecb_SchoolActivity();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_SchoolActivity.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_SchoolActivity.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_SchoolActivity.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ImgPath"] != null;
				if (flag5)
				{
					ecb_SchoolActivity.ImgPath = row["ImgPath"].ToString();
				}
				bool flag6 = row["Title"] != null;
				if (flag6)
				{
					ecb_SchoolActivity.Title = row["Title"].ToString();
				}
				bool flag7 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag7)
				{
					ecb_SchoolActivity.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag8 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag8)
				{
					ecb_SchoolActivity.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				bool flag9 = row["IsEnable"] != null && row["IsEnable"].ToString() != "";
				if (flag9)
				{
					ecb_SchoolActivity.IsEnable = int.Parse(row["IsEnable"].ToString());
				}
			}
			return ecb_SchoolActivity;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00024C40 File Offset: 0x00022E40
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,ImgPath,Title,CreateUserId,CreateTime,IsEnable ");
			stringBuilder.Append(" FROM ecb_SchoolActivity ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00024CA4 File Offset: 0x00022EA4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,ImgPath,Title,CreateUserId,CreateTime,IsEnable ");
			stringBuilder.Append(" FROM ecb_SchoolActivity ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00024D48 File Offset: 0x00022F48
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_SchoolActivity ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00024DB8 File Offset: 0x00022FB8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_SchoolActivity T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}

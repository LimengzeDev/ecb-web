using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200001B RID: 27
	public class ecb_GuestBook
	{
		// Token: 0x0600015A RID: 346 RVA: 0x000154A0 File Offset: 0x000136A0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_GuestBook");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00015504 File Offset: 0x00013704
		public bool Add(ecb_GuestBook model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_GuestBook(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,SendUserId,ReceiveUserId,Content,SendTime,MsgType,TimeSpan)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@SendUserId,@ReceiveUserId,@Content,@SendTime,@MsgType,@TimeSpan)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReceiveUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@MsgType", SqlDbType.Int, 4),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SendUserId;
			array[4].Value = model.ReceiveUserId;
			array[5].Value = model.Content;
			array[6].Value = model.SendTime;
			array[7].Value = model.MsgType;
			array[8].Value = model.TimeSpan;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000156B0 File Offset: 0x000138B0
		public bool Update(ecb_GuestBook model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_GuestBook set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SendUserId=@SendUserId,");
			stringBuilder.Append("ReceiveUserId=@ReceiveUserId,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("SendTime=@SendTime,");
			stringBuilder.Append("MsgType=@MsgType,");
			stringBuilder.Append("TimeSpan=@TimeSpan");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReceiveUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@MsgType", SqlDbType.Int, 4),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SendUserId;
			array[3].Value = model.ReceiveUserId;
			array[4].Value = model.Content;
			array[5].Value = model.SendTime;
			array[6].Value = model.MsgType;
			array[7].Value = model.TimeSpan;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000158A4 File Offset: 0x00013AA4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GuestBook ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001591C File Offset: 0x00013B1C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GuestBook ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00015974 File Offset: 0x00013B74
		public ecb_GuestBook GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,SendUserId,ReceiveUserId,Content,SendTime,MsgType,TimeSpan from ecb_GuestBook ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_GuestBook ecb_GuestBook = new ecb_GuestBook();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_GuestBook result;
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

		// Token: 0x06000160 RID: 352 RVA: 0x00015A24 File Offset: 0x00013C24
		public ecb_GuestBook DataRowToModel(DataRow row)
		{
			ecb_GuestBook ecb_GuestBook = new ecb_GuestBook();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_GuestBook.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_GuestBook.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_GuestBook.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["SendUserId"] != null && row["SendUserId"].ToString() != "";
				if (flag5)
				{
					ecb_GuestBook.SendUserId = new Guid(row["SendUserId"].ToString());
				}
				bool flag6 = row["ReceiveUserId"] != null && row["ReceiveUserId"].ToString() != "";
				if (flag6)
				{
					ecb_GuestBook.ReceiveUserId = new Guid(row["ReceiveUserId"].ToString());
				}
				bool flag7 = row["Content"] != null;
				if (flag7)
				{
					ecb_GuestBook.Content = row["Content"].ToString();
				}
				bool flag8 = row["SendTime"] != null && row["SendTime"].ToString() != "";
				if (flag8)
				{
					ecb_GuestBook.SendTime = DateTime.Parse(row["SendTime"].ToString());
				}
				bool flag9 = row["MsgType"] != null && row["MsgType"].ToString() != "";
				if (flag9)
				{
					ecb_GuestBook.MsgType = int.Parse(row["MsgType"].ToString());
				}
				bool flag10 = row["TimeSpan"] != null && row["TimeSpan"].ToString() != "";
				if (flag10)
				{
					ecb_GuestBook.TimeSpan = int.Parse(row["TimeSpan"].ToString());
				}
			}
			return ecb_GuestBook;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00015CC4 File Offset: 0x00013EC4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,SendUserId,ReceiveUserId,Content,SendTime,MsgType,TimeSpan ");
			stringBuilder.Append(" FROM ecb_GuestBook ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00015D28 File Offset: 0x00013F28
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,SendUserId,ReceiveUserId,Content,SendTime,MsgType,TimeSpan ");
			stringBuilder.Append(" FROM ecb_GuestBook ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00015DCC File Offset: 0x00013FCC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_GuestBook ");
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

		// Token: 0x06000164 RID: 356 RVA: 0x00015E3C File Offset: 0x0001403C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_GuestBook T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00015F08 File Offset: 0x00014108
		public DataSet GetList(string fileName, string tabName, string strWhere, string order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag2 = order.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" ORDER BY  " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}

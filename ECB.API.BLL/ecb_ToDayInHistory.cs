using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200003D RID: 61
	public class ecb_ToDayInHistory
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x0003EA4C File Offset: 0x0003CC4C
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ToDayInHistory");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0003EAB4 File Offset: 0x0003CCB4
		public bool Add(ecb_ToDayInHistory model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ToDayInHistory(");
			stringBuilder.Append("ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@Title,@Content,@ImgUrl,@ZhaiYao,@ToDay,@RecordDate,@RecordUserId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Title", SqlDbType.NVarChar, 50),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@ToDay", SqlDbType.Date, 3),
				new SqlParameter("@RecordDate", SqlDbType.DateTime),
				new SqlParameter("@RecordUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.ID;
			array[1].Value = model.Title;
			array[2].Value = model.Content;
			array[3].Value = model.ImgUrl;
			array[4].Value = model.ZhaiYao;
			array[5].Value = model.ToDay;
			array[6].Value = model.RecordDate;
			array[7].Value = model.RecordUserId;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0003EC90 File Offset: 0x0003CE90
		public bool Update(ecb_ToDayInHistory model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ToDayInHistory set ");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("ImgUrl=@ImgUrl,");
			stringBuilder.Append("ZhaiYao=@ZhaiYao,");
			stringBuilder.Append("ToDay=@ToDay,");
			stringBuilder.Append("RecordDate=@RecordDate,");
			stringBuilder.Append("RecordUserId=@RecordUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Title", SqlDbType.NVarChar, 50),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@ToDay", SqlDbType.Date, 3),
				new SqlParameter("@RecordDate", SqlDbType.DateTime),
				new SqlParameter("@RecordUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Title;
			array[1].Value = model.Content;
			array[2].Value = model.ImgUrl;
			array[3].Value = model.ZhaiYao;
			array[4].Value = model.ToDay;
			array[5].Value = model.RecordDate;
			array[6].Value = model.RecordUserId;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0003EEC0 File Offset: 0x0003D0C0
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ToDayInHistory ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0003EF40 File Offset: 0x0003D140
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ToDayInHistory ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0003EF9C File Offset: 0x0003D19C
		public ecb_ToDayInHistory GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath from ecb_ToDayInHistory ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ToDayInHistory ecb_ToDayInHistory = new ecb_ToDayInHistory();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_ToDayInHistory result;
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

		// Token: 0x06000424 RID: 1060 RVA: 0x0003F054 File Offset: 0x0003D254
		public ecb_ToDayInHistory DataRowToModel(DataRow row)
		{
			ecb_ToDayInHistory ecb_ToDayInHistory = new ecb_ToDayInHistory();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_ToDayInHistory.ID = new Guid(row["ID"].ToString());
				}
				if (row["Title"] != null)
				{
					ecb_ToDayInHistory.Title = row["Title"].ToString();
				}
				if (row["Content"] != null)
				{
					ecb_ToDayInHistory.Content = row["Content"].ToString();
				}
				if (row["ImgUrl"] != null)
				{
					ecb_ToDayInHistory.ImgUrl = row["ImgUrl"].ToString();
				}
				if (row["ZhaiYao"] != null)
				{
					ecb_ToDayInHistory.ZhaiYao = row["ZhaiYao"].ToString();
				}
				if (row["ToDay"] != null && row["ToDay"].ToString() != "")
				{
					ecb_ToDayInHistory.ToDay = DateTime.Parse(row["ToDay"].ToString());
				}
				if (row["RecordDate"] != null && row["RecordDate"].ToString() != "")
				{
					ecb_ToDayInHistory.RecordDate = DateTime.Parse(row["RecordDate"].ToString());
				}
				if (row["RecordUserId"] != null && row["RecordUserId"].ToString() != "")
				{
					ecb_ToDayInHistory.RecordUserId = new Guid(row["RecordUserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_ToDayInHistory.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_ToDayInHistory.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ToDayInHistory;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0003F2E4 File Offset: 0x0003D4E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ToDayInHistory ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0003F34C File Offset: 0x0003D54C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ToDayInHistory ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0003F3F8 File Offset: 0x0003D5F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ToDayInHistory ");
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

		// Token: 0x06000428 RID: 1064 RVA: 0x0003F46C File Offset: 0x0003D66C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_ToDayInHistory T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0003F530 File Offset: 0x0003D730
		public ecb_ToDayInHistory GetTodayModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath from ecb_ToDayInHistory ");
			stringBuilder.Append(" WHERE MONTH(ToDay)=MONTH(GETDATE()) AND DAY(ToDay)=DAY(GETDATE()) AND len(ImgUrl)>0 order by ColumnId desc");
			ecb_ToDayInHistory ecb_ToDayInHistory = new ecb_ToDayInHistory();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			ecb_ToDayInHistory result;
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
	}
}

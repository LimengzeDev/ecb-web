using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000038 RID: 56
	public class ecb_ToDayInHistory
	{
		// Token: 0x060002FE RID: 766 RVA: 0x0002B0D8 File Offset: 0x000292D8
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

		// Token: 0x060002FF RID: 767 RVA: 0x0002B13C File Offset: 0x0002933C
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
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

		// Token: 0x06000300 RID: 768 RVA: 0x0002B308 File Offset: 0x00029508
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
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

		// Token: 0x06000301 RID: 769 RVA: 0x0002B52C File Offset: 0x0002972C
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

		// Token: 0x06000302 RID: 770 RVA: 0x0002B5A4 File Offset: 0x000297A4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ToDayInHistory ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0002B5FC File Offset: 0x000297FC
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ToDayInHistory result;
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

		// Token: 0x06000304 RID: 772 RVA: 0x0002B6AC File Offset: 0x000298AC
		public ecb_ToDayInHistory DataRowToModel(DataRow row)
		{
			ecb_ToDayInHistory ecb_ToDayInHistory = new ecb_ToDayInHistory();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_ToDayInHistory.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["Title"] != null;
				if (flag3)
				{
					ecb_ToDayInHistory.Title = row["Title"].ToString();
				}
				bool flag4 = row["Content"] != null;
				if (flag4)
				{
					ecb_ToDayInHistory.Content = row["Content"].ToString();
				}
				bool flag5 = row["ImgUrl"] != null;
				if (flag5)
				{
					ecb_ToDayInHistory.ImgUrl = row["ImgUrl"].ToString();
				}
				bool flag6 = row["ZhaiYao"] != null;
				if (flag6)
				{
					ecb_ToDayInHistory.ZhaiYao = row["ZhaiYao"].ToString();
				}
				bool flag7 = row["ToDay"] != null && row["ToDay"].ToString() != "";
				if (flag7)
				{
					ecb_ToDayInHistory.ToDay = DateTime.Parse(row["ToDay"].ToString());
				}
				bool flag8 = row["RecordDate"] != null && row["RecordDate"].ToString() != "";
				if (flag8)
				{
					ecb_ToDayInHistory.RecordDate = DateTime.Parse(row["RecordDate"].ToString());
				}
				bool flag9 = row["RecordUserId"] != null && row["RecordUserId"].ToString() != "";
				if (flag9)
				{
					ecb_ToDayInHistory.RecordUserId = new Guid(row["RecordUserId"].ToString());
				}
				bool flag10 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag10)
				{
					ecb_ToDayInHistory.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag11 = row["ColumnPath"] != null;
				if (flag11)
				{
					ecb_ToDayInHistory.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ToDayInHistory;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0002B938 File Offset: 0x00029B38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ToDayInHistory ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0002B99C File Offset: 0x00029B9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ToDayInHistory ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0002BA40 File Offset: 0x00029C40
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ToDayInHistory ");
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

		// Token: 0x06000308 RID: 776 RVA: 0x0002BAB0 File Offset: 0x00029CB0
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
			stringBuilder.Append(")AS Row, T.*  from ecb_ToDayInHistory T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0002BB7C File Offset: 0x00029D7C
		public ecb_ToDayInHistory GetModel(string _title, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Title,Content,ImgUrl,ZhaiYao,ToDay,RecordDate,RecordUserId,ColumnId,ColumnPath from ecb_ToDayInHistory ");
			stringBuilder.Append(" where Title=@Title and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Title", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = _title;
			array[1].Value = _columnId;
			ecb_ToDayInHistory ecb_ToDayInHistory = new ecb_ToDayInHistory();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ToDayInHistory result;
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
	}
}

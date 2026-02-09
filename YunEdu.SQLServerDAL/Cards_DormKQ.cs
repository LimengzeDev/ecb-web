using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000007 RID: 7
	public class Cards_DormKQ : ICards_DormKQ
	{
		// Token: 0x06000056 RID: 86 RVA: 0x000076A0 File Offset: 0x000058A0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Cards_DormKQ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00007708 File Offset: 0x00005908
		public bool Add(Cards_DormKQ model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Cards_DormKQ(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,GradeId,ClassId,TeacherNo,Students,SendNum,SendTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@GradeId,@ClassId,@TeacherNo,@Students,@SendNum,@SendTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@Students", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendNum", SqlDbType.Int, 4),
				new SqlParameter("@SendTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = Guid.NewGuid();
			array[4].Value = Guid.NewGuid();
			array[5].Value = model.TeacherNo;
			array[6].Value = model.Students;
			array[7].Value = model.SendNum;
			array[8].Value = model.SendTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000078BC File Offset: 0x00005ABC
		public bool Update(Cards_DormKQ model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Cards_DormKQ set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("Students=@Students,");
			stringBuilder.Append("SendNum=@SendNum,");
			stringBuilder.Append("SendTime=@SendTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@Students", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendNum", SqlDbType.Int, 4),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.TeacherNo;
			array[5].Value = model.Students;
			array[6].Value = model.SendNum;
			array[7].Value = model.SendTime;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007ABC File Offset: 0x00005CBC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Cards_DormKQ ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00007B3C File Offset: 0x00005D3C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Cards_DormKQ ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00007B98 File Offset: 0x00005D98
		public Cards_DormKQ GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,GradeId,ClassId,TeacherNo,Students,SendNum,SendTime from Cards_DormKQ ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			Cards_DormKQ cards_DormKQ = new Cards_DormKQ();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Cards_DormKQ result;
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

		// Token: 0x0600005C RID: 92 RVA: 0x00007C50 File Offset: 0x00005E50
		public Cards_DormKQ DataRowToModel(DataRow row)
		{
			Cards_DormKQ cards_DormKQ = new Cards_DormKQ();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					cards_DormKQ.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					cards_DormKQ.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					cards_DormKQ.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					cards_DormKQ.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					cards_DormKQ.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					cards_DormKQ.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["Students"] != null)
				{
					cards_DormKQ.Students = row["Students"].ToString();
				}
				if (row["SendNum"] != null && row["SendNum"].ToString() != "")
				{
					cards_DormKQ.SendNum = int.Parse(row["SendNum"].ToString());
				}
				if (row["SendTime"] != null && row["SendTime"].ToString() != "")
				{
					cards_DormKQ.SendTime = DateTime.Parse(row["SendTime"].ToString());
				}
			}
			return cards_DormKQ;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007ED8 File Offset: 0x000060D8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,GradeId,ClassId,TeacherNo,Students,SendNum,SendTime ");
			stringBuilder.Append(" FROM Cards_DormKQ ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00007F40 File Offset: 0x00006140
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,GradeId,ClassId,TeacherNo,Students,SendNum,SendTime ");
			stringBuilder.Append(" FROM Cards_DormKQ ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007FEC File Offset: 0x000061EC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Cards_DormKQ ");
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

		// Token: 0x06000060 RID: 96 RVA: 0x00008060 File Offset: 0x00006260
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
			stringBuilder.Append(")AS Row, T.*  from Cards_DormKQ T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00008124 File Offset: 0x00006324
		public DataTable GetDaysSendInfos(int ColumnID, DateTime date)
		{
			string text = string.Format(" SELECT a.*,b.GradeName,c.ClassName ,b.OrderId,c.OrderId FROM\r\n            (SELECT * FROM Cards_DormKQ WHERE  ColumnId = {1} AND DATEDIFF(day,SendTime,'{0}')= 0) a left join \r\n            JC_GradeInfos b on a.GradeId=b.ID left join \r\n            JC_ClassInfos c on a.ClassId=c.ID\r\n            ORDER BY b.OrderId,c.OrderId", date.ToString("yyyy-MM-dd"), ColumnID);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000816C File Offset: 0x0000636C
		public DataTable GetDaysSendInfos(int ColumnID, DateTime dtBegin, DateTime dtEnd)
		{
			string text = string.Format(" SELECT a.*,b.GradeName,c.ClassName ,b.OrderId,c.OrderId FROM\r\n            (SELECT * FROM Cards_DormKQ WHERE  ColumnId = {2} AND SendTime between '{0}' and '{1}' ) a left join \r\n            JC_GradeInfos b on a.GradeId=b.ID left join \r\n            JC_ClassInfos c on a.ClassId=c.ID\r\n            ORDER BY b.OrderId,c.OrderId,a.SendTime", dtBegin.ToString("yyyy-MM-dd"), dtEnd.ToString("yyyy-MM-dd"), ColumnID);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}
	}
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200000A RID: 10
	public class JC_ChangeClass : IJC_ChangeClass
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00009524 File Offset: 0x00007724
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_ChangeClass_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00009588 File Offset: 0x00007788
		public bool Add(JC_ChangeClass model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 256),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserId;
			array[2].Value = model.FromClassId;
			array[3].Value = model.ToClassId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.CreateDate;
			array[8].Value = model.Reason;
			array[9].Value = model.TermId;
			array[10].Value = model.GradeId;
			array[11].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_ChangeClass_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000977C File Offset: 0x0000797C
		public bool Update(JC_ChangeClass model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 256),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.UserId;
			array[2].Value = model.FromClassId;
			array[3].Value = model.ToClassId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.CreateDate;
			array[8].Value = model.Reason;
			array[9].Value = model.TermId;
			array[10].Value = model.GradeId;
			array[11].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_ChangeClass_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00009974 File Offset: 0x00007B74
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_JC_ChangeClass_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000099D4 File Offset: 0x00007BD4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ChangeClass ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00009A30 File Offset: 0x00007C30
		public JC_ChangeClass GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_ChangeClass jc_ChangeClass = new JC_ChangeClass();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_ChangeClass_GetModel", array, "ds", null);
			JC_ChangeClass result;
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

		// Token: 0x06000083 RID: 131 RVA: 0x00009ACC File Offset: 0x00007CCC
		public JC_ChangeClass DataRowToModel(DataRow row)
		{
			JC_ChangeClass jc_ChangeClass = new JC_ChangeClass();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_ChangeClass.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_ChangeClass.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["FromClassId"] != null && row["FromClassId"].ToString() != "")
				{
					jc_ChangeClass.FromClassId = new Guid(row["FromClassId"].ToString());
				}
				if (row["ToClassId"] != null && row["ToClassId"].ToString() != "")
				{
					jc_ChangeClass.ToClassId = new Guid(row["ToClassId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_ChangeClass.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_ChangeClass.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jc_ChangeClass.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_ChangeClass.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["Reason"] != null)
				{
					jc_ChangeClass.Reason = row["Reason"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_ChangeClass.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_ChangeClass.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_ChangeClass.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_ChangeClass;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00009E50 File Offset: 0x00008050
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserId,FromClassId,ToClassId,ColumnId,ColumnPath,CreateUserId,CreateDate,Reason,TermId,GradeId,SchoolYear ");
			stringBuilder.Append(" FROM JC_ChangeClass ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00009EB8 File Offset: 0x000080B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserId,FromClassId,ToClassId,ColumnId,ColumnPath,CreateUserId,CreateDate,Reason,TermId,GradeId,SchoolYear ");
			stringBuilder.Append(" FROM JC_ChangeClass ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00009F64 File Offset: 0x00008164
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_ChangeClass ");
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

		// Token: 0x06000087 RID: 135 RVA: 0x00009FD8 File Offset: 0x000081D8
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
			stringBuilder.Append(")AS Row, T.*  from JC_ChangeClass T ");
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

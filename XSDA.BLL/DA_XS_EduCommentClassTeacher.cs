using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000008 RID: 8
	public class DA_XS_EduCommentClassTeacher
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00006170 File Offset: 0x00004370
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentClassTeacher_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000061BC File Offset: 0x000043BC
		public bool Add(DA_XS_EduCommentClassTeacher model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemValue", SqlDbType.Decimal, 5)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ItemCode;
			array[10].Value = model.ItemName;
			array[11].Value = model.ItemValue;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentClassTeacher_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00006388 File Offset: 0x00004588
		public bool Update(DA_XS_EduCommentClassTeacher model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemValue", SqlDbType.Decimal, 5)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ItemCode;
			array[10].Value = model.ItemName;
			array[11].Value = model.ItemValue;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentClassTeacher_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006558 File Offset: 0x00004758
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentClassTeacher_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000065A8 File Offset: 0x000047A8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EduCommentClassTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000065F4 File Offset: 0x000047F4
		public DA_XS_EduCommentClassTeacher GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EduCommentClassTeacher();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentClassTeacher_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000667C File Offset: 0x0000487C
		public DA_XS_EduCommentClassTeacher DataRowToModel(DataRow row)
		{
			DA_XS_EduCommentClassTeacher da_XS_EduCommentClassTeacher = new DA_XS_EduCommentClassTeacher();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EduCommentClassTeacher.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EduCommentClassTeacher.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["EduRecordId"] != null && row["EduRecordId"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.EduRecordId = new Guid(row["EduRecordId"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ItemCode"] != null && row["ItemCode"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.ItemCode = new Guid(row["ItemCode"].ToString());
				}
				if (row["ItemName"] != null)
				{
					da_XS_EduCommentClassTeacher.ItemName = row["ItemName"].ToString();
				}
				if (row["ItemValue"] != null && row["ItemValue"].ToString() != "")
				{
					da_XS_EduCommentClassTeacher.ItemValue = new decimal?(decimal.Parse(row["ItemValue"].ToString()));
				}
			}
			return da_XS_EduCommentClassTeacher;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006974 File Offset: 0x00004B74
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_XS_EduCommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000069D0 File Offset: 0x00004BD0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EduRecordId,CreateUserId,StudentId,CreateTime,ItemCode,ItemName,ItemValue ");
			stringBuilder.Append(" FROM DA_XS_EduCommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006A68 File Offset: 0x00004C68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EduCommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006AC4 File Offset: 0x00004CC4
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EduCommentClassTeacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006B78 File Offset: 0x00004D78
		public DA_XS_EduCommentClassTeacher GetModel(Guid EduRecordId, Guid StudentId, Guid CreateUserId, Guid ItemCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			array[1].Value = StudentId;
			array[2].Value = CreateUserId;
			array[3].Value = ItemCode;
			new DA_XS_EduCommentClassTeacher();
			DataSet dataSet = DbHelperSQL.Query("select * from DA_XS_EduCommentClassTeacher where EduRecordId=@EduRecordId and StudentId=@StudentId and CreateUserId=@CreateUserId and ItemCode=@ItemCode", array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006C58 File Offset: 0x00004E58
		public bool Delete(Guid EduRecordId, Guid StudentId, Guid CreateUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			array[1].Value = StudentId;
			array[2].Value = CreateUserId;
			int num = DbHelperSQL.ExecuteSql("DELETE DA_XS_EduCommentClassTeacher WHERE EduRecordId=@EduRecordId AND StudentId=@StudentId AND CreateUserId=@CreateUserId ", array, null);
			return num > 0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006CE4 File Offset: 0x00004EE4
		public DataSet GetList(string strWhere, string field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(field))
			{
				field = "*";
			}
			stringBuilder.Append("select " + field);
			stringBuilder.Append(" FROM DA_XS_EduCommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
